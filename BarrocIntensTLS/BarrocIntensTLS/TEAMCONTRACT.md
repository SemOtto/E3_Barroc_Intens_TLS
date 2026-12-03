# Development Team Rulebook – Barroc Intens

**Version:** 1.0  
**Project:** Barroc Intens  
**Date:** 03-12-2026

**Purpose:** Keep code consistent, maintain good communication and ensure every team member contributes to the project.

---

## 1. Attendance and sickness

- If you are sick, inform the team and project leader before the working day starts.
- Use the agreed communication channel.
- If possible, explain which unfinished tasks need to be taken over.
- Inform the team when you expect to return, if known.
- If running late, notify the team as soon as possible.
- Team members are not expected to work while sick.

---

## 2. Communication

- Treat every team member with respect.
- Respond to important project messages within a reasonable time.
- Communicate problems before they affect deadlines.
- Ask for help when you are stuck.
- Discuss major changes before implementing them.
- Participate in stand-ups, sprint planning and retrospectives.

---

## 3. Coding conventions

These naming conventions are based on C# development.

| Code element | Convention | Example |
|---|---|---|
| Classes | PascalCase | PlayerMovement |
| Methods | PascalCase | CalculateDamage() |
| Properties | PascalCase | PlayerHealth |
| Local variables | camelCase | playerHealth |
| Parameters | camelCase | damageAmount |
| Private fields | _camelCase | _playerHealth |
| Interfaces | I + PascalCase | IInventory |
| Namespaces | PascalCase | Game.Inventory |
| Constants | PascalCase | MaxHealth |
| C# filenames | PascalCase | PlayerMovement.cs |

### Correct C# example

```csharp
public class PlayerHealth
{
    private int _currentHealth = 100;
    public const int MaxHealth = 100;
    public int CurrentHealth => _currentHealth;

    public void TakeDamage(int damageAmount)
    {
        _currentHealth -= damageAmount;

        if (_currentHealth < 0)
        {
            _currentHealth = 0;
        }
    }
}
```

---

## 4. Code quality

- Write all code and comments in English.
- Use clear and descriptive variable names.
- Use four spaces for indentation.
- Keep methods small and focused on one responsibility.
- Avoid duplicate code and remove unused variables.
- Write comments for complicated logic.
- Avoid hardcoded values where possible.
- Never store passwords or API keys directly in code.
- Test your code before submitting it.
- The project must build without errors before merging.

---

## 5. Git and GitHub rules

- Never push directly to main or develop.
- Create a separate branch for every issue.
- Always create new issue branches from develop.
- Assign yourself to the issue before starting.
- Set the issue status to In Progress.
- Write clear commit messages in Dutch.
- Include the issue number in every commit message.
- Commit and push at least at the end of each working session.
- Create a Pull Request when the issue is completed.
- The destination branch of a feature Pull Request is develop.
- At least one other developer must review each Pull Request.
- Another team member must approve and merge the Pull Request.
- Never approve or merge your own Pull Request.
- Resolve merge conflicts carefully.
- Do not overwrite another developer's work without permission.
- Delete completed feature branches after merging.
- Update your local develop branch after a merge.
- Main is reserved for stable versions of the application.

### Branch naming conventions

| Branch type | Example |
|---|---|
| Main | main |
| Development | develop |
| New feature | feature/10-login-logout |
| Bug fix | fix/10-login-error |
| Documentation | docs/7-teamcontract |
| Refactoring | refactor/8-database-models |

### Commit message conventions

Commit messages are written in Dutch and include the issue number.

| Prefix | Example |
|---|---|
| feat: | feat: Inlogfunctionaliteit toegevoegd (#10) |
| fix: | fix: Databaseverbinding hersteld (#8) |
| docs: | docs: Teamcontract bijgewerkt (#7) |
| refactor: | refactor: DatabaseSeeder vereenvoudigd (#9) |
| style: | style: Codeopmaak verbeterd (#10) |
| test: | test: Inlogfunctionaliteit getest (#10) |
| chore: | chore: NuGet-packages bijgewerkt (#8) |

### Git workflow

1. Assign an issue to yourself.
2. Update your local develop branch.
3. Create a new branch from develop.
4. Implement the functionality.
5. Test the functionality.
6. Commit and push the changes.
7. Create a Pull Request to develop.
8. Assign another team member as reviewer.
9. Set the issue status to In Review.
10. Resolve any requested changes.
11. The reviewer approves the Pull Request.
12. Another team member merges the Pull Request.
13. Delete the completed feature branch.
14. Set the issue status to Done.
15. All team members update their local develop branch.

### Workflow example

```mermaid
flowchart TD
    A[Develop] --> B[Create issue branch]
    B --> C[Implement functionality]
    C --> D[Test functionality]
    D --> E[Commit and push]
    E --> F[Create Pull Request]
    F --> G[Review by team member]
    G --> H{Approved?}
    H -->|No| I[Resolve feedback]
    I --> D
    H -->|Yes| J[Merge into develop]
    J --> K[Delete feature branch]
    K --> L[Set issue to Done]
    L --> M[Update local develop]
```

### Gitignore and security

The following files and directories must not be committed:

- .vs/
- bin/
- obj/
- Local configuration files containing secrets.
- Environment files containing passwords.
- API keys and access tokens.
- Personal database credentials.

Passwords must be stored securely and must never be
committed to the repository.

---

## 6. Task management

- Use GitHub Projects as the project board.
- Register every task as a GitHub Issue.
- Assign an owner to every issue.
- Update task statuses regularly.
- Do not start another developer's task without discussing it.
- Report delays as early as possible.
- Discuss unfinished tasks at the end of each sprint.
- Every issue must contain clear acceptance criteria.
- An issue may only be completed after testing, approval and merging.

### Task workflow

Backlog → To Do → In Progress → In Review → Done

---

## 7. Definition of Done

A task may only be marked as completed when all applicable
requirements are met.

- [ ] Functionality has been implemented.
- [ ] All acceptance criteria have been met.
- [ ] Code follows the coding conventions.
- [ ] Code has been tested.
- [ ] The project builds without errors.
- [ ] No known unresolved errors related to the task.
- [ ] No passwords or sensitive information have been committed.
- [ ] Code has been reviewed by another developer.
- [ ] The Pull Request has been approved.
- [ ] Code has been merged into the agreed branch.
- [ ] Relevant documentation has been updated.
- [ ] The project board has been updated.

---

## 8. Meetings and Scrum

| Meeting | Frequency | Purpose |
|---|---|---|
| Daily stand-up | Every working day | Progress and blockers |
| Sprint planning | Start of sprint | Assign and estimate tasks |
| Sprint review | End of sprint | Demonstrate completed work |
| Sprint retrospective | End of sprint | Discuss improvements |

### Daily stand-up questions

1. What did I complete yesterday?
2. What will I work on today?
3. Is anything blocking my progress?

---

## 9. Use of AI

- AI tools may be used subject to school or company rules.
- Developers must understand the code they submit.
- AI-generated code must be reviewed and tested.
- Do not share confidential information or passwords with AI tools.
- Developers remain responsible for their submitted work.

---

## 10. Team responsibilities

- Everyone contributes fairly and takes responsibility for assigned tasks.
- Team members help each other when necessary.
- Disagreements are resolved professionally.
- Repeated failure to follow agreements is discussed with the team.
- If necessary, problems are discussed with the project supervisor.
- Changes to this rulebook must be discussed and agreed upon by the team.

---

## 11. Team agreement

By agreeing to this rulebook, every team member accepts
responsibility for following the established rules and
contributing to a professional and productive working
environment.

All team members confirm their agreement through GitHub.

### Signatures

| Team member | Signature | Date |
|---|---|---|
| Lucas Koolen | LUCAS | 03-12-2026 |
| Thomas Schoonen | TS | 03-12-2026 |
| Sem Otto | Sem | 03-12-2026 |

### GitHub approval

The team contract must be submitted through a Pull Request.

The other team members must review and approve the
Pull Request before it is merged into develop.

The author confirms their agreement in the Pull Request
description or comments.

---

**Barroc Intens – Development Team Rulebook | Version 1.0**