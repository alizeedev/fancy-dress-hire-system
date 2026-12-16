# THE GRAND ATELIER
## Meeting 38. HashTable integration and transactional returns

**Date:** Thursday, 3 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 3 (1–4 December)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem  
**Minutes verified by:** Alizée 

### 1. Progress and discussion

Anju added GetAll and FindAll, locking, startup-loaded HashTables and the Semantic Kernel/Groq chat endpoint in development. Preyashi fixed the date format, delivered LateFeeCalculator with tests and a SQL transaction for returns. Sakshee changed the frontend to real API data (USE_FAKE = false) and handled data.error messages while image work continued. The dated team plan and decision message record Admin and Customer roles, PUT/DELETE for costume edits, and the chat/route contracts.

### 2. Decisions, follow-up and blockers

Use GetAll/FindAll instead of separate name/category methods, with filtering through the collection interface. Continue AI tools and storeroom integration. The role decision was a plan on this date; its implementation was merged later. Costume images remained outstanding.

### 3. Dated repository evidence

**Commits by person**
- **Anju (Arunima)** (5): Add Semantic Kernel with Groq and POST /api/chat; Register HashTable singletons and load costumes + customers at startup; Add lock to HashTable for thread safety; Add FindAll with match function to HashTable; Add GetAll to HashTable
- **Preyashi** (5): Add return endpoint with SqlTransaction and late fee; removed using system.linq.expressions; Add RentalRepository.GetByIdAsync; Late fee calculator with unit tests; fixed date format
- **Sakshee** (2): Frontend reads data.error from API responses; Switch frontend to real data (USE_FAKE = false)
**Pull requests merged**
- [PR #79](https://github.com/alizeedev/fancy-dress-hire-system/pull/79) `feature/rental-return` (merged by Anju (Arunima))
- [PR #78](https://github.com/alizeedev/fancy-dress-hire-system/pull/78) `feature/hashtable-startup` (merged by Anju (Arunima))
- [PR #76](https://github.com/alizeedev/fancy-dress-hire-system/pull/76) `feature/late-fee-calculator` (merged by Anju (Arunima))
- [PR #75](https://github.com/alizeedev/fancy-dress-hire-system/pull/75) `fix/date-format-using` (merged by Anju (Arunima))

