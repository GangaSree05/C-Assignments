# Set 1 -- Retail Application Deployment on Cloud

**Scenario:** Deploy a C# order-management application and SQL Server
2025 database for peak traffic of 5,000 concurrent users.

**Selected cloud:** Microsoft Azure. The design uses a containerized
.NET application on Azure Kubernetes Service (AKS) and SQL Server 2025
on an Azure Virtual Machine. Keeping SQL Server on a VM provides control
over the exact SQL Server version.

------------------------------------------------------------------------

## 1. One-page deployment architecture (Azure)

``` mermaid
flowchart TB
    U[Customers / Web and Mobile Clients]
    DNS[Azure DNS]
    WAF[Azure Application Gateway<br/>WAF + HTTPS Load Balancing]
    subgraph VNET[Azure Virtual Network]
      subgraph APP[Private Application Subnet]
        AKS[Azure Kubernetes Service]
        POD1[.NET Order API Pod]
        POD2[.NET Order API Pod]
        PODN[Additional Pods<br/>Autoscaled for peak traffic]
        AKS --- POD1
        AKS --- POD2
        AKS --- PODN
      end
      subgraph DATA[Private Data Subnet]
        SQLVM[Azure Virtual Machine<br/>SQL Server 2025]
        DB[(Retail Orders Database)]
      end
    end
    BLOB[Azure Blob Storage<br/>Invoices / Exports / Backups]
    KV[Azure Key Vault<br/>Secrets and Certificates]
    MON[Azure Monitor +<br/>Application Insights]
    BACKUP[Azure Backup]

    U --> DNS --> WAF --> AKS
    POD1 --> SQLVM
    POD2 --> SQLVM
    PODN --> SQLVM
    SQLVM --> DB
    POD1 --> BLOB
    POD2 --> BLOB
    AKS -. secrets .-> KV
    SQLVM -. credentials .-> KV
    AKS -. logs, metrics, traces .-> MON
    SQLVM -. VM and database metrics .-> MON
    DB --> BACKUP
```

### Component roles and deployment notes

-   **Azure DNS:** Resolves the application domain name.
-   **Application Gateway with Web Application Firewall (WAF):**
    Terminates HTTPS, filters common web attacks and distributes
    incoming HTTP/HTTPS requests to the application tier.
-   **AKS application tier:** Runs multiple replicas of the
    containerized C# application. Kubernetes Horizontal Pod Autoscaler
    (HPA) can increase or decrease replicas based on CPU, memory or
    custom metrics. Configure cluster autoscaling so additional nodes
    can be provisioned when required.
-   **SQL Server 2025 on an Azure VM:** Stores orders, customers,
    payments and inventory data. Keep the database in a private subnet
    and allow connections only from the application tier. Use managed
    disks, regular backups and a tested high-availability/recovery
    design.
-   **Blob Storage:** Stores files such as invoices, exports and
    archived documents. Do not store application secrets in Blob
    Storage.
-   **Key Vault:** Stores database credentials, certificates and other
    secrets. Grant access through managed identities where possible.
-   **Azure Monitor and Application Insights:** Collect infrastructure
    metrics, application logs, distributed traces, failures and alerts.
-   **Azure Backup:** Protects the VM and database according to the
    recovery-point and retention requirements.

**Capacity note:** 5,000 concurrent users is a workload target, not a
fixed pod or VM count. The final AKS node count, pod replicas, SQL VM
size, storage IOPS and connection-pool limits must be selected through
realistic load testing. Use caching, asynchronous processing and
database query/index tuning where appropriate. Do not expose SQL Server
directly to the public internet.

------------------------------------------------------------------------

## 2. AWS and Azure service comparison

  -----------------------------------------------------------------------
  Requirement / component Azure service (selected AWS equivalent
                          design)                 
  ----------------------- ----------------------- -----------------------
  DNS                     Azure DNS               Amazon Route 53

  Web application         Azure Application       Application Load
  firewall and HTTP load  Gateway + Web           Balancer + AWS WAF
  balancing               Application Firewall    

  Container orchestration Azure Kubernetes        Amazon Elastic
  / application tier      Service (AKS)           Kubernetes Service
                                                  (EKS)

  Compute nodes for       Azure Virtual Machines  Amazon EC2 Auto Scaling
  containers              / Virtual Machine Scale 
                          Sets managed with AKS   

  SQL Server 2025         SQL Server 2025 on      SQL Server 2025 on
  database host           Azure Virtual Machines  Amazon EC2

  Object/file storage     Azure Blob Storage      Amazon S3

  Secrets and             Azure Key Vault         AWS Secrets Manager +
  certificates                                    AWS Certificate Manager

  Monitoring and          Azure Monitor +         Amazon CloudWatch + AWS
  application telemetry   Application Insights    X-Ray

  VM backup               Azure Backup            AWS Backup

  Private networking      Azure Virtual Network   Amazon VPC and Security
                          (VNet) and Network      Groups
                          Security Groups         
  -----------------------------------------------------------------------

**Database-version note:** The design deliberately uses SQL Server 2025
installed on a cloud VM so the requested database version is explicit
and under the customer's control. A managed database service may reduce
administration, but its supported SQL Server versions and feature
compatibility must be checked before choosing it.

------------------------------------------------------------------------

## 3. Service model (IaaS, PaaS or SaaS) and justification

  -----------------------------------------------------------------------
  Component               Service model           Justification
  ----------------------- ----------------------- -----------------------
  Azure DNS               PaaS                    Azure operates the DNS
                                                  infrastructure; the
                                                  retailer manages DNS
                                                  records.

  Azure Application       PaaS                    The cloud provider
  Gateway + WAF                                   operates the gateway
                                                  service; the retailer
                                                  configures listeners,
                                                  routing and WAF
                                                  policies.

  Azure Kubernetes        PaaS / managed          Azure manages the
  Service (AKS)           container platform      Kubernetes control
                                                  plane. The retailer
                                                  manages application
                                                  containers,
                                                  deployments, scaling
                                                  policies and (depending
                                                  on configuration)
                                                  worker nodes.

  AKS worker nodes /      IaaS                    The retailer selects VM
  Virtual Machines                                sizes and manages
                                                  node-level capacity and
                                                  configuration, while
                                                  AKS automates much of
                                                  the orchestration.

  SQL Server 2025 on      IaaS                    The retailer controls
  Azure VM                                        the VM and SQL Server
                                                  installation, patching,
                                                  configuration, backups
                                                  and database
                                                  administration.

  Azure Blob Storage      PaaS                    Azure manages the
                                                  storage infrastructure;
                                                  the retailer manages
                                                  containers, access
                                                  policies and stored
                                                  objects.

  Azure Key Vault         PaaS                    Azure operates the
                                                  secure vault; the
                                                  retailer manages
                                                  secrets, keys, access
                                                  policies and rotation.

  Azure Monitor +         PaaS                    Azure provides the
  Application Insights                            monitoring platform;
                                                  the retailer configures
                                                  telemetry, dashboards
                                                  and alerts.

  Azure Backup            PaaS                    Azure provides the
                                                  backup service; the
                                                  retailer defines backup
                                                  policies and retention.
  -----------------------------------------------------------------------

**Why this mix?** Managed services are used for ingress, orchestration,
storage, secrets and monitoring to reduce infrastructure administration.
SQL Server is placed on IaaS because the scenario specifically requires
SQL Server 2025 and a VM gives direct control over its version and
configuration. The trade-off is that the retailer remains responsible
for more database and operating-system maintenance.

------------------------------------------------------------------------

## 4. Dockerfile -- C# application (multi-stage build and non-root user)


``` dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["RetailOrderApi.csproj", "./"]
RUN dotnet restore "RetailOrderApi.csproj"

COPY . .
RUN dotnet publish "RetailOrderApi.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# ASP.NET Core container images provide the non-root "app" user.
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER app
ENTRYPOINT ["dotnet", "RetailOrderApi.dll"]
```


``` text
bin/
obj/
.vs/
.git/
.gitignore
.vscode/
*.user
*.suo
.env
```

------------------------------------------------------------------------

## 5. Docker Compose -- application and SQL Server 2025 locally


### `compose.yaml`

``` yaml
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2025-latest
    container_name: retail-sqlserver
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_PID: "Developer"
      MSSQL_SA_PASSWORD: "${SA_PASSWORD}"
    ports:
      - "1433:1433"
    volumes:
      - sql_data:/var/opt/mssql
    healthcheck:
      test:
        [
          "CMD-SHELL",
          "/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"$$MSSQL_SA_PASSWORD\" -C -Q \"SELECT 1\""
        ]
      interval: 10s
      timeout: 5s
      retries: 15
      start_period: 30s

  retail-api:
    build:
      context: .
      dockerfile: Dockerfile
    container_name: retail-order-api
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ASPNETCORE_HTTP_PORTS: "8080"
      ConnectionStrings__DefaultConnection: "Server=sqlserver,1433;Database=RetailDb;User Id=sa;Password=${SA_PASSWORD};Encrypt=True;TrustServerCertificate=True;"
    ports:
      - "8080:8080"
    depends_on:
      sqlserver:
        condition: service_healthy

volumes:
  sql_data:
```
