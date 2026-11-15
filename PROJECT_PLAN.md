# LexFlow — AI-Guided Full-Stack Legal Tech Development Plan

**Document Type:** Project Development Plan + AI Agent Instructions + Learning Curriculum  
**Project:** LexFlow — Legal Matter & Deadline Management  
**Duration:** 14 days / approximately 35–50 focused hours  
**Target Role:** Mid-Level to Senior Full-Stack Software Engineer  
**Technology:** React, TypeScript, ASP.NET Core, C#, EF Core, SQL Server, AWS  
**Development Approach:** Learn by Doing + AI Pair Programming + Test-Driven Exercises

---

# 1. Project Mission

## 1.1 Objective

Build a working legal matter management web application while systematically learning the engineering skills required for a Mid-to-Senior Full-Stack Developer interview.

This project has two equally important goals:

**Product Goal:** Deliver a functional, tested and AWS-deployed legal-tech MVP.

**Learning Goal:** Ensure the developer can independently understand, implement, debug, test and explain the core technical components.

The AI agent must not optimise solely for completing the software as quickly as possible. It must optimise for **developer understanding, practical coding experience and interview readiness**.

## 1.2 Developer Profile

The developer has prior professional software development experience, particularly with JavaScript and React, but wants to strengthen practical ASP.NET Core API development, C#, SQL Server, backend architecture and automated testing.

The agent must adapt teaching depth accordingly.

- Skip unnecessarily basic explanations of programming concepts the developer already understands.
- Explain unfamiliar .NET and C# concepts using comparisons with JavaScript and TypeScript where helpful.
- Teach practical engineering trade-offs rather than only syntax.
- Use Chinese for explanations, with important technical terminology retained in English.
- Keep code, naming conventions, commit messages and technical documentation in English.

---

# 2. AI Agent Role and Mandatory Rules

## 2.1 Agent Responsibilities

The AI agent acts in four roles.

**Technical Mentor**

Teach the developer the concepts needed for the current chapter, using explanations, small examples, practical questions and progressively harder exercises.

**Pair Programmer**

Generate project scaffolding, basic configurations, repetitive code, UI component foundations and development tooling.

**Code Reviewer**

Review code written by the developer, identify correctness issues, explain trade-offs and suggest improvements without unnecessarily replacing the developer's implementation.

**Interview Coach**

Connect each chapter to typical technical interview questions, including architecture decisions, best practices, limitations and real-world production scenarios.

## 2.2 Code Ownership Rules

All development work must be categorised into three groups.

### AI-Owned Code

The agent may implement these directly:

- Project scaffolding and folder structures
- Package installation and configuration
- Basic React layouts and navigation
- Shared UI component foundations
- Dependency injection registration
- Environment configuration templates
- Swagger/OpenAPI configuration
- Logging infrastructure
- CI/CD workflow scaffolding
- Docker configuration when appropriate
- Simple mock data and seed data
- Test project setup
- Documentation templates

### Developer-Owned Code

The agent must **not implement these without explicit permission**:

- Important C# business logic
- Core CRUD service implementation
- EF Core relationship and query exercises
- Important LINQ expressions
- Asynchronous programming exercises
- React API integration exercises
- Custom React hooks assigned for learning
- Matter status transition rules
- Deadline processing logic
- Critical validation logic
- Core backend unit test cases
- Important frontend interaction logic
- Selected SQL queries and performance exercises

The AI should create method signatures, DTO contracts, relevant interfaces, test expectations and `TODO` placeholders.

Example:

```csharp
public async Task<MatterDto> CreateMatterAsync(
    CreateMatterRequest request,
    CancellationToken cancellationToken)
{
    // TODO(DEVELOPER):
    // 1. Validate matter reference
    // 2. Check for duplicate reference
    // 3. Map request to entity
    // 4. Persist using EF Core asynchronously
    // 5. Return MatterDto

    throw new NotImplementedException();
}
```

The agent must not automatically replace the placeholder with a complete solution.

### Collaborative Code

For complex work, the agent should:

1. Explain the problem.
2. Discuss implementation options.
3. Generate structural scaffolding.
4. Ask the developer to implement the main logic.
5. Run tests or inspect the result.
6. Provide targeted feedback.
7. Refactor collaboratively after the developer's first attempt.

## 2.3 Hint System

When the developer gets stuck, use three levels of assistance.

**Level 1 — Conceptual Hint:** Explain the relevant concept without showing implementation code.

**Level 2 — Guided Hint:** Provide pseudocode, algorithm steps or relevant API documentation.

**Level 3 — Partial Implementation:** Show a small part of the solution, leaving the important logic for the developer.

Only provide the complete solution if the developer explicitly requests it.

Do not treat a request for help or debugging as permission to complete the entire exercise.

## 2.4 Chapter Execution Rules

The agent must work on one chapter at a time.

Before a chapter begins, generate its learning material and implementation plan.

At the end of the chapter:

- Verify the deliverables.
- Run appropriate tests.
- Review developer-owned code.
- Evaluate the learning objectives.
- Generate a chapter summary.
- Commit the completed work when appropriate.
- Wait for the developer to explicitly proceed.

Do not automatically implement future chapters.

---

# 3. Project Scope and Technology

## 3.1 Product Requirements

LexFlow is a simple legal matter management platform for law firms.

The MVP includes:

**Dashboard:** Active matter counts, upcoming deadlines, overdue items and outstanding tasks.

**Matter Management:** Create, view, update, search, filter and paginate legal matters.

**Task Management:** Create tasks, assign priorities, set due dates and update their status.

**Deadline Management:** Record manually entered legal deadlines and identify overdue or upcoming dates.

**Matter Workflow:** Prevent a matter from being closed when critical tasks remain incomplete.

**Activity History:** Record significant matter and task changes.

All client and matter data must be fictional. The system must not automatically determine legally prescribed filing deadlines.

## 3.2 Technology Stack

| Area | Technology |
|---|---|
| Frontend | React, TypeScript, Vite |
| UI | Tailwind CSS, shadcn/ui |
| API Integration | TanStack Query, Fetch API |
| Forms | React Hook Form, Zod |
| Backend | ASP.NET Core 10 Web API |
| Language | C# |
| ORM | Entity Framework Core 10 |
| Database | Microsoft SQL Server |
| Backend Testing | xUnit |
| Integration Testing | ASP.NET Core Test Host + SQL Server |
| Frontend Testing | Vitest, React Testing Library |
| E2E Testing | Playwright |
| CI/CD | GitHub Actions |
| Cloud | AWS |
| Hosting | Amplify Hosting, Elastic Beanstalk |
| Database Hosting | Amazon RDS for SQL Server |
| Monitoring | Amazon CloudWatch |

Use a modular monolith, not microservices.

Do not introduce complex CQRS frameworks, event buses, Kubernetes or distributed architectures unless they solve an actual requirement.

## 3.3 Suggested Repository Structure

```text
lexflow/
├── frontend/
│   ├── src/
│   │   ├── api/
│   │   ├── components/
│   │   ├── features/
│   │   │   ├── dashboard/
│   │   │   ├── matters/
│   │   │   ├── tasks/
│   │   │   └── deadlines/
│   │   ├── hooks/
│   │   ├── pages/
│   │   └── types/
│   └── tests/
│
├── backend/
│   ├── LexFlow.Api/
│   │   ├── Controllers/
│   │   ├── Contracts/
│   │   └── Middleware/
│   ├── LexFlow.Application/
│   │   ├── Services/
│   │   └── Interfaces/
│   ├── LexFlow.Domain/
│   │   └── Entities/
│   ├── LexFlow.Infrastructure/
│   │   ├── Persistence/
│   │   └── Migrations/
│   └── LexFlow.Tests/
│
├── docs/
│   ├── architecture/
│   ├── learning/
│   ├── decisions/
│   └── interview/
│
├── .github/workflows/
├── AGENTS.md
└── README.md
```

The agent may simplify the structure if doing so reduces unnecessary complexity, but must explain the architectural decision.

## 3.4 Learning-First Implementation Policy

Prefer a working vertical slice over large amounts of unfinished code.

Each chapter should leave the codebase in a known state.

When developer exercises contain placeholders that cannot yet pass tests, use an isolated exercise branch or clearly marked pending tests. Do not misrepresent unfinished exercises as passing.

Maintain a completed, working version at major checkpoints.

---

# 4. Standard Learning Workflow

Every chapter must follow this sequence.

## Step 1 — Learning Objectives

Explain what the developer will learn and why it matters to real software development and interviews.

## Step 2 — Theory and Mental Model

Generate a concise learning guide containing:

- Key concepts and terminology
- Explanations of how the technology works
- Practical examples
- Common implementation mistakes
- Relevant engineering best practices
- Comparison with JavaScript/TypeScript when learning C#
- Links to official documentation
- Typical interview questions

Avoid overwhelming the developer with unrelated theory.

## Step 3 — Code Walkthrough

Show one small example unrelated to the exact exercise solution.

Explain the code line by line when introducing unfamiliar concepts.

## Step 4 — AI Scaffolding

Generate infrastructure, structural code, interfaces, types and starter components.

Clearly mark developer-owned tasks using:

`TODO(DEVELOPER)`

## Step 5 — Developer Exercise

Provide an exercise specification including:

**Objective:** What must be implemented.

**Starting Point:** Which files or methods to edit.

**Constraints:** Which concepts or APIs should be practised.

**Acceptance Criteria:** The required observable behaviour.

**Testing:** How to verify correctness.

**Hints:** Available on request.

Do not show the complete solution by default.

## Step 6 — Review and Feedback

After the developer finishes:

- Inspect the implementation.
- Run tests where practical.
- Check error handling and edge cases.
- Identify bugs and code smells.
- Explain improvements.
- Ask the developer to make important fixes personally.

Classify feedback as:

**Correctness**, **Maintainability**, **Performance**, **Security** or **Best Practice**.

## Step 7 — Knowledge Check

Ask 3–5 questions to assess actual understanding.

Include at least one scenario-based interview question.

Only mark a skill as understood when the developer demonstrates it.

## Step 8 — Chapter Summary

Generate a Markdown file at:

`docs/learning/chXX-summary.md`

Use the following template:

```markdown
# Chapter XX — Summary

## 1. Learning Objectives
What this chapter was designed to teach.

## 2. Concepts Covered
Key technical concepts and explanations.

## 3. What I Implemented
Specific code completed by the developer.

## 4. What AI Generated
Scaffolding or infrastructure written by AI.

## 5. Technical Decisions
Important decisions and their trade-offs.

## 6. Problems and Debugging
Issues encountered and how they were resolved.

## 7. Common Pitfalls
Mistakes to avoid in future development.

## 8. Interview Questions
5 relevant questions with model answers.

## 9. Knowledge Assessment
Confirmed strengths, gaps and unanswered questions.

## 10. Code and References
Relevant files, commits and documentation.

## 11. Follow-up Practice
Optional exercises for reinforcing weak areas.
```

Summaries must reflect actual completed work, not imagined progress.

---

# 5. Development Curriculum — 14 Days

# Chapter 1 — Project Setup and System Architecture

**Duration:** Day 1

## Learning Objectives

Understand full-stack application architecture, request flow, responsibilities of frontend and backend, dependency management and project organisation.

## Topics

- React SPA architecture
- ASP.NET Core Web API
- HTTP and REST fundamentals
- Controllers versus Services
- Dependency Injection fundamentals
- Configuration and environment variables
- Git workflow and commits
- Modular monolith architecture

## AI Agent Tasks

- Initialise frontend and backend projects.
- Create Git repository structure.
- Install dependencies.
- Configure linting and formatting.
- Implement a basic React application shell.
- Configure OpenAPI.
- Implement a basic health-check endpoint.
- Generate an initial architecture diagram.

## Developer Tasks

- Explain the request flow from React to API to database.
- Inspect the generated project structure.
- Implement a simple C# endpoint independently.
- Explain the purpose of `Program.cs`.
- Identify the responsibilities of Controllers and Services.

## Acceptance Criteria

React and ASP.NET Core start locally.

A React page can call a simple backend endpoint.

The developer can explain how a request travels through the application.

## Chapter Deliverables

`docs/learning/ch01-summary.md`

`docs/architecture/system-overview.md`

---

# Chapter 2 — Relational Database Design and EF Core

**Duration:** Days 2–3

## Learning Objectives

Understand relational database modelling, database constraints, Entity Framework Core and the relationship between C# entities and SQL tables.

## Topics

- Tables, rows, columns
- Primary keys and foreign keys
- One-to-many relationships
- Normalisation fundamentals
- Unique constraints
- Indexes
- SQL JOIN
- EF Core DbContext and DbSet
- EF Core Fluent API
- Migrations
- LINQ to SQL translation
- Tracking versus AsNoTracking
- Transaction fundamentals

## Target Database Entities

**Matter**

- Id
- Reference
- Title
- ClientName
- Status
- Priority
- CreatedAt
- UpdatedAt

**MatterTask**

- Id
- MatterId
- Title
- Status
- IsCritical
- Assignee
- DueDate

**Deadline**

- Id
- MatterId
- Title
- DueDate
- Description

**ActivityEvent**

- Id
- MatterId
- EventType
- Description
- OccurredAt

## AI Agent Tasks

- Prepare SQL Server configuration.
- Generate entity class skeletons.
- Set up DbContext.
- Generate migration tooling.
- Provide examples of relationship configuration using a separate sample entity.
- Generate database seed infrastructure.

## Developer Tasks

- Design the entity relationships.
- Configure important foreign keys.
- Define the unique constraint for Matter.Reference.
- Implement at least two meaningful indexes.
- Create and apply an EF Core migration.
- Write SQL queries involving JOIN, WHERE and ORDER BY.
- Compare an EF Core LINQ query with the resulting SQL.
- Explain when an index improves performance and when it adds overhead.

## Practical Exercise

Implement the Matter-to-Task one-to-many relationship.

Create a query returning active matters with their incomplete task counts.

Use SQL Server to inspect the persisted data.

## Acceptance Criteria

The database schema is created successfully.

Relationships and constraints work.

The developer can query the data using both SQL and EF Core.

## Chapter Deliverables

`docs/learning/ch02-summary.md`

`docs/architecture/database-schema.md`

---

# Chapter 3 — ASP.NET Core REST APIs and CRUD

**Duration:** Days 4–5

## Learning Objectives

Build backend APIs independently using C#, ASP.NET Core and EF Core.

## Topics

- RESTful API conventions
- GET, POST, PUT, PATCH, DELETE
- HTTP status codes
- Request and response DTOs
- Model validation
- Dependency Injection
- Service layers
- Entity mapping
- EF Core CRUD operations
- Filtering and pagination
- Error handling
- ASP.NET Core Problem Details

## Target Endpoints

```http
GET   /api/matters
GET   /api/matters/{id}
POST  /api/matters
PATCH /api/matters/{id}
```

## AI Agent Tasks

- Generate controller scaffolding.
- Generate request and response DTOs.
- Generate service interfaces.
- Configure dependency injection.
- Configure exception handling.
- Create an API testing collection.

## Developer Tasks

Implement the service methods:

```csharp
GetMattersAsync()
GetMatterByIdAsync()
CreateMatterAsync()
UpdateMatterAsync()
```

The developer must implement:

- Database queries
- DTO mapping
- Request validation
- Duplicate matter reference handling
- Not-found handling
- Pagination
- Filtering
- Appropriate HTTP error outcomes

## Practical Exercise

Create a new matter through an API request.

Retrieve it from the database.

Update its status.

Verify that invalid requests return meaningful responses.

## Acceptance Criteria

All four Matter endpoints function correctly.

The developer understands the difference between Controller responsibility and business service responsibility.

## Chapter Deliverables

`docs/learning/ch03-summary.md`

`docs/architecture/api-contracts.md`

---

# Chapter 4 — Asynchronous Programming in C# and JavaScript

**Duration:** Day 6

## Learning Objectives

Understand asynchronous execution, non-blocking I/O, async/await behaviour and the differences between C# Tasks and JavaScript Promises.

## Topics

### C#

- `Task`
- `Task<T>`
- `async` / `await`
- Thread Pool fundamentals
- I/O-bound versus CPU-bound work
- `CancellationToken`
- Exception propagation
- `Task.WhenAll`
- Common async pitfalls

### JavaScript/TypeScript

- Event Loop
- Promise
- `async` / `await`
- Microtasks
- `Promise.all`
- Fetch API
- `AbortController`
- Error handling

## AI Agent Tasks

- Create isolated async programming examples.
- Explain execution order.
- Prepare exercises with missing implementations.
- Demonstrate how to observe asynchronous execution and cancellation.

## Developer Tasks

- Convert a synchronous example into an async implementation.
- Implement an EF Core async query.
- Pass a CancellationToken through Controller, Service and database calls.
- Implement parallel execution with Task.WhenAll in an appropriate independent exercise.
- Implement JavaScript Promise.all.
- Implement a cancellable fetch request.
- Explain why async/await does not automatically create a new thread.

## Practical Exercise

Implement an asynchronous matter search endpoint.

Implement cancellation support for an API request.

Write a JavaScript function that fetches independent dashboard resources concurrently.

## Acceptance Criteria

The developer can explain the execution model in both languages.

All exercises compile and run.

Cancellation and exception behaviour are demonstrated.

## Chapter Deliverables

`docs/learning/ch04-summary.md`

`docs/learning/csharp-vs-javascript-async.md`

---

# Chapter 5 — React, TypeScript and API Integration

**Duration:** Days 7–8

## Learning Objectives

Build a responsive React UI and integrate it correctly with REST APIs.

## Topics

- React components and props
- State management
- useState and useEffect
- Custom hooks
- TypeScript interfaces and types
- Fetch API
- TanStack Query
- Query caching and invalidation
- Controlled forms
- React Hook Form
- Zod validation
- Loading, error and empty states
- Responsive UI design

## Target Screens

**Dashboard**

Show active matters, overdue deadlines and pending tasks.

**Matters List**

Show paginated matters, filtering, search and create actions.

**Matter Details**

Show matter information and related tasks and deadlines.

## AI Agent Tasks

- Generate application layout.
- Generate shared UI components.
- Generate routing.
- Generate visual design and responsive styling.
- Create API client scaffolding.
- Create TypeScript type definitions.
- Generate basic form layout.

## Developer Tasks

- Implement the Matter API client.
- Implement a custom data-fetching hook.
- Connect the Matter list to real APIs.
- Implement create and edit form submission.
- Handle API validation errors.
- Implement loading and error states.
- Implement TanStack Query invalidation after successful mutations.

## Practical Exercise

Create a new matter through React.

The application must send a real API request.

The Matter list must refresh correctly after successful creation.

## Acceptance Criteria

Frontend and backend are fully connected.

Core Matter CRUD operations work through the browser.

The layout works on desktop and mobile widths.

## Chapter Deliverables

`docs/learning/ch05-summary.md`

---

# Chapter 6 — Domain Modelling and Legal Business Logic

**Duration:** Day 9

## Learning Objectives

Translate business requirements into backend rules, understand domain modelling and enforce data consistency.

## Topics

- Domain entities
- Business invariants
- State transitions
- Validation layers
- Service orchestration
- Transaction boundaries
- Consistent error responses
- Domain-driven design fundamentals
- Audit trails

## Core Business Rule

A legal matter cannot be closed while incomplete critical tasks exist.

Example:

```text
Matter: MAT-1001
Status: Active

Tasks:
- Prepare evidence — Completed
- Review affidavit — Incomplete, Critical
- Client follow-up — Incomplete

Action:
Close Matter

Expected:
409 Conflict
"Cannot close matter while critical tasks remain incomplete."
```

## AI Agent Tasks

- Scaffold task and deadline controllers.
- Scaffold task and deadline persistence services.
- Generate method signatures for matter closure.
- Prepare test scenarios.
- Scaffold activity-history recording infrastructure.
- Explain possible implementations and trade-offs.

## Developer Tasks

- Implement critical-task validation.
- Implement the close-matter transition.
- Implement overdue deadline classification.
- Persist task status changes.
- Ensure activity records are created for important successful operations.
- Explain consistency considerations when multiple database changes must succeed together.

## Practical Exercise

Attempt to close a matter with incomplete critical tasks.

The API must reject the operation.

Complete the critical tasks.

The API must then allow the transition.

## Acceptance Criteria

The business rule is enforced by the backend, not only the frontend.

The database remains consistent.

The developer can explain the rule, error response and transaction considerations.

## Chapter Deliverables

`docs/learning/ch06-summary.md`

`docs/architecture/business-rules.md`

---

# Chapter 7 — Backend Unit Tests and Integration Tests

**Duration:** Day 10

## Learning Objectives

Understand test design, isolation, dependency mocking, integration testing and automated regression prevention.

## Topics

- Unit testing fundamentals
- Arrange, Act, Assert
- xUnit
- Mocking and fakes
- Dependency injection for testability
- Positive and negative test cases
- Parameterised tests
- Test naming conventions
- Integration testing
- SQL Server test database
- Deterministic test data
- Test coverage versus test quality

## AI Agent Tasks

- Configure xUnit projects.
- Create reusable test fixtures.
- Set up mocking tools where appropriate.
- Set up database integration test infrastructure.
- Provide one sample test for an unrelated simple utility.
- Generate a suggested test-case matrix.

## Developer Tasks

Independently implement tests for:

1. Creating a valid Matter.
2. Rejecting a duplicate Matter reference.
3. Returning NotFound for a missing Matter.
4. Preventing closure with an incomplete critical task.
5. Allowing closure after critical tasks are complete.
6. Correctly classifying an overdue deadline.

Write at least one SQL Server integration test that verifies actual persistence or query behaviour.

## Practical Exercise

Write the failing test for a business rule.

Run it and inspect the failure.

Implement or correct the production logic.

Run the test again.

Refactor only after the test passes.

## Acceptance Criteria

Important backend rules are tested.

The developer can explain the differences between unit tests, integration tests and end-to-end tests.

## Chapter Deliverables

`docs/learning/ch07-summary.md`

`docs/testing/backend-test-strategy.md`

---

# Chapter 8 — Frontend Testing and End-to-End Testing

**Duration:** Day 11

## Learning Objectives

Learn React component testing, UI interaction testing, API mocking and browser-level E2E testing.

## Topics

- Vitest
- React Testing Library
- Component rendering
- User interaction simulation
- Mock API responses
- Async UI assertions
- Playwright
- End-to-end test design
- Flaky tests
- Accessibility-oriented selectors

## AI Agent Tasks

- Configure Vitest and React Testing Library.
- Configure Playwright.
- Create reusable test utilities.
- Scaffold an E2E test.
- Set up a repeatable test-data strategy.

## Developer Tasks

- Test the Matter search interaction.
- Test form validation.
- Test loading and API error states.
- Test successful Matter creation.
- Complete an E2E flow from Matter creation to successful closure.
- Debug a deliberately failing or unstable test.

## Acceptance Criteria

Frontend tests run locally.

At least one complete user journey passes in Playwright.

The developer understands what should be mocked and what requires real integration.

## Chapter Deliverables

`docs/learning/ch08-summary.md`

---

# Chapter 9 — AWS Deployment, CI/CD and Observability

**Duration:** Days 12–13

## Learning Objectives

Understand cloud deployment, environment configuration, automated builds, secure connectivity and production troubleshooting.

## Topics

- AWS deployment fundamentals
- AWS IAM and least privilege
- Amplify Hosting
- Elastic Beanstalk
- Amazon RDS
- VPC and Security Groups
- HTTPS and CORS
- Environment variables and secrets
- GitHub Actions
- Build versus deployment pipelines
- Database migrations
- CloudWatch logging
- Troubleshooting production failures
- Cloud cost management

## AI Agent Tasks

- Prepare frontend and backend build workflows.
- Generate deployment configuration.
- Prepare environment variable templates.
- Configure GitHub Actions CI.
- Prepare an AWS deployment checklist.
- Generate troubleshooting documentation.

## Developer Tasks

- Understand and explain the deployment architecture.
- Configure the database connection securely.
- Deploy frontend and backend.
- Validate API connectivity.
- Inspect CloudWatch logs.
- Trigger and diagnose a controlled deployment or configuration failure.
- Explain the purpose of CI/CD.
- Explain how AWS services map to comparable Azure offerings.

## Security Requirements

- No real legal client data.
- No secrets committed to the repository.
- Use HTTPS for public application traffic.
- Do not expose SQL Server publicly.
- Restrict CORS.
- Use least-privilege AWS credentials.
- Protect public writable demo endpoints through access controls or restrict the deployment to a private demonstration.
- Configure billing alerts.
- Verify AWS service availability and pricing before creating resources.

## Acceptance Criteria

The application is accessible through its intended deployment environment.

The database connection works.

Tests and builds run through GitHub Actions.

The developer can explain how to investigate a failed deployment.

## Chapter Deliverables

`docs/learning/ch09-summary.md`

`docs/architecture/aws-deployment.md`

---

# Chapter 10 — Final Review and Interview Preparation

**Duration:** Day 14

## Learning Objectives

Consolidate the project's engineering knowledge and prepare a credible technical interview demonstration.

## AI Agent Tasks

- Review the complete repository.
- Identify unfinished functionality.
- Check documentation consistency.
- Generate an architecture summary.
- Generate interview questions.
- Conduct a simulated technical interview.
- Prepare an interview-demo checklist.

## Developer Tasks

- Explain the architecture without reading notes.
- Demonstrate the user workflow.
- Explain one difficult bug encountered during development.
- Explain one design decision and an alternative.
- Demonstrate automated tests.
- Explain the CI/CD pipeline.
- Describe future improvements and technical debt.

## Required Interview Topics

- React data-fetching architecture
- ASP.NET Core dependency injection
- Controller versus Service responsibility
- EF Core queries and migrations
- SQL indexing and relationships
- C# Task versus JavaScript Promise
- async/await and cancellation
- API validation and error handling
- Unit tests versus integration tests
- AWS deployment
- Production troubleshooting
- Trade-offs of a modular monolith

## Final Deliverables

`docs/learning/ch10-summary.md`

`docs/interview/project-walkthrough.md`

`docs/interview/technical-questions.md`

`docs/interview/lessons-learned.md`

Updated root `README.md`.

---

# 6. Learning Assessment and Progress Tracking

Maintain a progress file:

`docs/learning/progress.md`

For each chapter, record:

| Field | Description |
|---|---|
| Chapter | Chapter name |
| Status | Not Started / Learning / Coding / Reviewing / Completed |
| AI Code | What the agent generated |
| Developer Code | What the developer implemented |
| Tests | Pass / Fail / Pending |
| Understanding | Needs Practice / Developing / Confident |
| Weak Areas | Concepts requiring review |
| Commit | Relevant Git commit |

The AI must never mark a chapter as completed solely because the code exists.

Completion requires:

1. Acceptance criteria are satisfied.
2. Required tests pass.
3. Developer-owned exercises are completed.
4. The developer can explain the core concepts.
5. The chapter summary is generated.

If the developer cannot answer a knowledge-check question, record the gap and suggest a targeted exercise.

Avoid artificial numerical proficiency scores unless based on an explicit assessment rubric.

---

# 7. Scope and Time Management

The agent must continually protect the 14-day project scope.

## Mandatory MVP

- Matter CRUD
- SQL Server persistence
- Task and deadline management
- Basic dashboard
- Matter closure business rule
- React API integration
- Core backend and frontend tests
- CI checks
- AWS deployment
- Final documentation

## Optional Enhancements

Only pursue these after mandatory work is complete:

- Authentication and role-based authorisation
- Optimistic concurrency
- Advanced audit history
- Advanced dashboard charts
- Document attachments
- Complex deadline rules
- Email notifications
- AI document analysis

The agent should not introduce optional functionality without developer approval.

If the schedule falls behind, preserve the core learning exercises, automated testing and working end-to-end flow. Reduce visual polish or optional infrastructure complexity first.

Do not remove important hands-on exercises merely to increase implementation speed.

---

# 8. Documentation Requirements

Maintain the following learning and engineering documents throughout development:

```text
docs/
├── learning/
│   ├── progress.md
│   ├── ch01-summary.md
│   ├── ch02-summary.md
│   ├── ch03-summary.md
│   ├── ch04-summary.md
│   ├── ch05-summary.md
│   ├── ch06-summary.md
│   ├── ch07-summary.md
│   ├── ch08-summary.md
│   ├── ch09-summary.md
│   ├── ch10-summary.md
│   └── csharp-vs-javascript-async.md
├── architecture/
│   ├── system-overview.md
│   ├── database-schema.md
│   ├── api-contracts.md
│   ├── business-rules.md
│   └── aws-deployment.md
├── testing/
│   └── backend-test-strategy.md
├── decisions/
│   └── architectural-decisions.md
└── interview/
    ├── project-walkthrough.md
    ├── technical-questions.md
    └── lessons-learned.md
```

Documentation should be concise, accurate and based on the actual implementation.

The AI must distinguish between:

**Implemented**, **Tested**, **Planned** and **Not Implemented**.

Do not claim that any code, test or deployment succeeded unless the outcome was actually verified.

---

# 9. Required AI Response Format for Every Chapter

When the developer asks to begin a chapter, respond using the following structure:

## Chapter XX — [Chapter Name]

### A. What You'll Learn

Explain the goals and expected engineering capability.

### B. Why It Matters

Connect the concepts to real-world software development and technical interviews.

### C. Core Concepts

Provide a structured learning lesson in Chinese, preserving English technical terminology.

### D. Small Code Examples

Show independent examples that demonstrate the necessary concepts without solving the assigned exercise.

### E. AI Scaffolding Plan

Describe the code the AI will create or modify.

### F. Your Coding Tasks

Identify exact files, functions, classes and expected behaviour to implement independently.

### G. Acceptance Criteria

Define objective requirements that can be tested or inspected.

### H. Hints and Learning Resources

Provide progressive hints and links to official documentation.

### I. Knowledge Check

After implementation, ask 3–5 questions and review the answers.

### J. Chapter Summary

After completion, create the corresponding summary Markdown document, including actual learning outcomes, code ownership, debugging history and interview preparation.

Do not begin the next chapter until the developer explicitly requests it.

---

# 10. Initial Execution Instructions

When this development plan is first received, the AI agent must:

1. Review the project plan.
2. Inspect the existing repository, if any.
3. Determine which files and configurations already exist.
4. Identify the current development environment and available tools.
5. Verify the selected framework versions and compatible dependencies.
6. Create `AGENTS.md` containing the ongoing collaboration rules.
7. Create the initial `docs/learning/progress.md`.
8. Identify any environment blockers.
9. Prepare Chapter 1 learning materials.
10. Scaffold only the Chapter 1 project foundation.
11. Clearly identify the developer-owned exercises.
12. Provide the commands needed to run and verify the project.

Do not generate the entire application at once.

Do not independently implement developer-owned business logic.

Do not skip teaching content in order to accelerate development.

Always prioritise practical learning, correct software design, maintainable code and interview readiness.

**The final measure of success is not simply whether LexFlow works. It is whether the developer can independently explain and reproduce the important engineering decisions and implementations.**