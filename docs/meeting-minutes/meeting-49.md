# THE GRAND ATELIER
## Meeting 49. Sprint 4 close, code freeze and testing evidence

**Date:** Monday, 14 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 4 (5–14 December; revised dates)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem 
**Minutes verified by:** Alizée 

### 1. Progress and discussion

Alizée checked outstanding issues and prepared the Sprint 4 review; Sakshee reported manual integration testing but needed to confirm evidence; Preyashi confirmed late fees and calendar reminders; Faheem reported updating minutes and moving to references. The dated repository evidence later that day confirms Sakshee’s direct HashTable-vs-array benchmark and role-based testing evidence, Alizée’s review of that evidence and removal of unused EF packages/service-dependency files, and Anju’s README update. The formal record describes a team integration session, but specific attendance, cosmetic defects and individual test roles are not independently confirmed by the commit log.

### 2. Decisions, follow-up and blockers

Close Sprint 4 on 14 December, with Sprint 5 reserved for report, video, viva and submission. Team testing evidence reports 65 unit tests and 69 role-based scenarios passed after verification. PR #170 confirms dependency cleanup. The original class diagram was produced during the design stage and will be retained in the final report, alongside an explanation of the design decisions that changed during implementation. The Sprint 4 review was uploaded on 15 December (PR #171).

### 3. Dated repository evidence

**Commits by person**
- **Alizée** (2): Remove unused Entity Framework packages and service dependency files; Scrum Master review in testing document
- **Anju (Arunima)** (2): Tidy-ups; Update README: setup, features, hash table, endpoints
- **Sakshee** (3): Complete role-based testing pass with evidence screenshots; Add role-based testing evidence scaffold; Add HashTable vs array scan benchmark test (Issue #99)
**Pull requests merged**
- [PR #170](https://github.com/alizeedev/fancy-dress-hire-system/pull/170) `chore/remove-unused-ef-packages` (merged by Anju (Arunima))
- [PR #169](https://github.com/alizeedev/fancy-dress-hire-system/pull/169) `alizeedev-patch-1` (merged by Sakshee)
- [PR #168](https://github.com/alizeedev/fancy-dress-hire-system/pull/168) `chore/comment-tidy-anju` (merged by Alizée)
- [PR #166](https://github.com/alizeedev/fancy-dress-hire-system/pull/166) `docs/readme-anju` (merged by Alizée)
- [PR #167](https://github.com/alizeedev/fancy-dress-hire-system/pull/167) `docs/role-based-testing-evidence-sakshee` (merged by Alizée)
- [PR #158](https://github.com/alizeedev/fancy-dress-hire-system/pull/158) `chore/hashtable-vs-array-benchmark-sakshee` (merged by Alizée)

