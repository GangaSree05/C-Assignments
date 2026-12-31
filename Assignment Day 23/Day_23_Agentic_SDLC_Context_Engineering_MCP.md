# Day 23 – Agentic SDLC, Context Engineering, MCP and Responsible AI

## Set 1 – Add a Discount Rule to Checkout

### 1. Agentic SDLC Flow

The Agentic SDLC flow describes how an AI agent helps implement the new **Buy Two, Get 10% Off** discount rule in an existing C# checkout service.

```mermaid
flowchart TD
    A["Requirement Understanding"] --> B["Context Gathering"]
    B --> C["Analyse Existing C# Repository"]
    C --> D["Prepare Implementation Plan"]
    D --> E["Human Approval of Plan"]
    E --> F["Generate and Modify Code"]
    F --> G["Run Unit Tests"]
    G --> H{"Tests Passed?"}
    H -->|No| I["Analyse Errors and Fix Code"]
    I --> G
    H -->|Yes| J["Code Review"]
    J --> K{"Reviewer Approval?"}
    K -->|No| I
    K -->|Yes| L["Merge Approved Changes"]
    L --> M["Update Documentation"]
    M --> N["Complete Change"]
```

**Explanation of the flow:**

1. **Requirement Understanding:** The agent understands the requirement that customers buying two eligible products should receive a 10% discount.
2. **Context Gathering:** It collects relevant business rules, project structure and existing checkout logic.
3. **Repository Analysis:** It examines existing C# classes, methods and discount-related functionality.
4. **Implementation Planning:** It prepares a plan identifying which files and methods need modification.
5. **Human Approval:** A developer or team lead reviews and approves the implementation plan.
6. **Code Generation:** The agent generates or modifies the required C# code.
7. **Testing:** It runs unit tests to verify the discount calculation and existing checkout functionality.
8. **Validation:** If tests fail, the agent analyses errors and suggests corrections.
9. **Code Review:** A developer reviews the generated changes for correctness, security and maintainability.
10. **Documentation:** After approval, the agent updates technical documentation and explains the implemented discount rule.

### 2. Tools the Agent May Call

| Tool | Purpose | Read-only Actions | Actions Requiring Approval |
|---|---|---|---|
| Repository (GitHub/GitLab) | Access existing source code | View files, read code and inspect branches | Create branches, modify files, commit and merge changes |
| Test Runner (NUnit) | Validate the implementation | Read test results and test reports | Execute tests and modify test files |
| Issue Tracker (Jira) | Track development tasks | View requirements, issues and task details | Create or update issues and change task status |
| Documentation Tool | Maintain project documentation | Read existing documentation | Create or update documentation |

### 3. Human-in-the-Loop Checkpoints

Human-in-the-loop means involving people at important stages to verify AI-generated work and prevent incorrect decisions.

| Checkpoint | Human Responsible | Approval Required |
|---|---|---|
| Requirement validation | Product Owner | Confirm the discount rule and business conditions |
| Implementation plan | Technical Lead | Approve the proposed changes |
| Code review | Senior Developer | Verify code quality and correctness |
| Test validation | QA Engineer | Confirm test coverage and expected results |
| Final merge | Repository Maintainer | Approve merging changes into the main branch |
| Documentation review | Technical Writer or Team Lead | Verify documentation accuracy |

### 4. Three Guardrails

#### Guardrail 1: No Direct Commits to Main Branch

The AI agent must not directly commit or merge code into the main branch. It should work on a separate feature branch and submit changes for human review. This prevents unverified code from entering the main application.

#### Guardrail 2: No Access to Production Data

The agent must not access real customer information, payment details or production databases. It should use synthetic or anonymised test data during development and testing. This protects customer privacy and sensitive business information.

#### Guardrail 3: Mandatory Test Execution

The agent must run the required unit tests before submitting the implementation for review. Tests must cover normal purchases, purchases below two eligible items and purchases that qualify for the 10% discount. Changes must not be considered ready if mandatory tests fail.

### 5. Difference Between an Agentic AI and a Simple Chatbot

An Agentic AI system can perform multiple development activities by understanding requirements, analysing repositories, planning tasks, generating code, running tests and correcting errors. It can interact with external tools such as GitHub, NUnit and Jira to complete a development workflow. It also seeks human approval at important checkpoints before performing sensitive actions.

A simple chatbot mainly responds to user questions and generates suggestions or code snippets based on prompts. It does not independently execute the complete development workflow or interact with project tools unless additional integrations and agent capabilities are provided.

**Example:**

- **Simple Chatbot:** Provides a C# code snippet for implementing a 10% discount when a customer buys two products.
- **Agentic AI:** Examines the existing checkout service, identifies the correct file, implements the discount rule, runs NUnit tests, analyses failures and prepares the changes for developer review.


