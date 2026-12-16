# THE GRAND ATELIER
## Meeting 32. HashTable and repository development

**Date:** Friday, 27 November 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 2 (25–30 November)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem  
**Minutes verified by:** Alizée  

### 1. Progress and discussion

Preyashi delivered the asynchronous CostumeRepository and CustomerRepository and was working towards the rental repository. Anju implemented string-key HashTable and HashNode components, including hashing, insertion, searching, removal and resizing. Sakshee was preparing HashTable tests, dependent on the implementation. Alizée uploaded project management material through PR #59.

### 2. Decisions, follow-up and blockers

Keep the core inventory and rental work as the priority; password recovery remained lower priority. The rental repository was not confirmed finished on this date. Anju’s HashTable changes merged the following day (PR #61).

### 3. Dated repository evidence

**Commits by person**
- **Anju (Arunima)** (8): Add Resize to HashTable; Add Remove method to HashTable; Add Search method to HashTable; Add Add method to HashTable; Add own Hash function; Use string keys in HashTable; Add HashTable fields and constructor; Add HashNode for hash table chains
- **Preyashi** (2): Add Async CustomerRepository; Add async CostumeRepository
- **Alizée** (1): Add files via upload
**Pull requests merged**
- [PR #60](https://github.com/alizeedev/fancy-dress-hire-system/pull/60) `feature/customer-repository` (merged by Anju (Arunima))
- [PR #59](https://github.com/alizeedev/fancy-dress-hire-system/pull/59) `docs/project-management-1` (merged by Alizée)
- [PR #58](https://github.com/alizeedev/fancy-dress-hire-system/pull/58) `feature/costume-repository` (merged by Anju (Arunima))

