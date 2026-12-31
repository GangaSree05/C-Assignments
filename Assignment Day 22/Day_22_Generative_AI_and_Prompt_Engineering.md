# Day 22 – Generative AI and Prompt Engineering

## Set 1 – IT Service Desk Team

### 1. Classification of Activities as Suitable or Unsuitable for GenAI

| S.No | Activity | Classification | Justification |
|---|---|---|---|
| 1 | Summarising an incident ticket | Suitable | GenAI can summarise lengthy incident descriptions into key points, saving engineers' time. |
| 2 | Drafting release notes | Suitable | GenAI can convert technical changes and bug fixes into clear, structured release notes. |
| 3 | Deciding who receives a production access grant | Unsuitable | Access decisions require security policies, proper authorisation and accountability. |
| 4 | Explaining an unfamiliar error message | Suitable | GenAI can explain possible causes of errors and suggest troubleshooting steps. |
| 5 | Approving a code change without review | Unsuitable | GenAI cannot replace mandatory code reviews and testing. Incorrect approval may introduce security vulnerabilities or bugs. |
| 6 | Generating test-case ideas | Suitable | GenAI can suggest positive, negative and boundary test cases based on requirements. |
| 7 | Pasting customer data to get a faster answer | Unsuitable | Sharing confidential customer information can cause privacy violations and data leaks. |
| 8 | Drafting user documentation | Suitable | GenAI can prepare user guides and instructions in simple language, improving documentation quality. |

### 2. Three Suitable GenAI Use Cases

#### Use Case 1: Summarising an Incident Ticket

- **Benefit:** GenAI converts lengthy incident reports into short summaries containing the issue, impact and troubleshooting history. This helps engineers understand problems quickly.
- **Risk:** Important technical details may be missed or incorrectly summarised.
- **Human Check:** An engineer must compare the summary with the original ticket and verify all important information.

#### Use Case 2: Drafting Release Notes

- **Benefit:** GenAI can generate well-structured release notes describing new features, bug fixes and improvements. It reduces documentation time.
- **Risk:** GenAI may include features that were not actually implemented or provide incorrect technical details.
- **Human Check:** The development or release team must verify every change against the approved release information before publishing.

#### Use Case 3: Generating Test-Case Ideas

- **Benefit:** GenAI can generate different test scenarios, including positive, negative and boundary conditions. It helps testers improve test coverage.
- **Risk:** Some generated test cases may be irrelevant, incomplete or based on incorrect assumptions.
- **Human Check:** A tester must review the generated cases, validate them against requirements and execute them before accepting the results.

### 3. Three Unsuitable GenAI Use Cases

#### 1. Deciding Who Receives a Production Access Grant

GenAI should not independently decide who receives production access because it involves sensitive security permissions. It may misunderstand access requirements or recommend unauthorised permissions. This creates accountability and security risks. Access decisions must follow organisational security policies and be approved by authorised personnel.

#### 2. Approving a Code Change Without Review

GenAI should not approve code changes without proper human review. It may fail to identify security vulnerabilities, logical errors or performance issues in the code. Relying entirely on generated decisions can introduce defects into production systems. The responsibility for code quality and approval must remain with developers and authorised reviewers.

#### 3. Pasting Customer Data to Get a Faster Answer

Pasting confidential customer information into an unauthorised GenAI tool creates privacy and data security risks. Customer details such as names, phone numbers, email addresses and financial information may be exposed or processed without permission. This can violate company policies and data protection requirements. Engineers should use approved AI tools and remove or anonymise sensitive information before submitting prompts.

### 4. Difference Between Traditional AI and Generative AI

#### Traditional AI

Traditional AI mainly analyses existing data, identifies patterns and makes predictions or classifications based on predefined models. It is generally used to solve specific tasks.

**Example:** An email spam detection system uses traditional AI to analyse incoming emails and classify them as spam or not spam.

#### Generative AI

Generative AI is a type of artificial intelligence that learns patterns from large amounts of data and generates new content such as text, images, code and documentation based on user instructions.

**Example:** ChatGPT can generate release notes, explain programming errors and create test-case ideas based on a software requirement.

#### Key Differences

| Basis | Traditional AI | Generative AI |
|---|---|---|
| Main purpose | Prediction and classification | Creating new content |
| Output | Labels, scores and predictions | Text, images, code and other content |
| Working | Identifies patterns and makes predictions | Learns patterns and generates new outputs |
| Example | Spam detection | ChatGPT generating documentation |


