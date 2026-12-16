# THE GRAND ATELIER
## Meeting 35. Sprint 2 close and core endpoint delivery

**Date:** Monday, 30 November 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 2 (25–30 November)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem  
**Minutes verified by:** Alizée  

### 1. Progress and discussion

Anju delivered costume and dashboard endpoints, recent rentals with names/status, and a JSON error-handling safety net. Preyashi added customer GET/POST and active-rentals functionality, with SQL spacing and parameter fixes. Sakshee completed HashTable tests covering count, add/search, duplicate and missing keys, removal, resizing and collisions. 

### 2. Decisions, follow-up and blockers

Controllers would use repositories and HashTables directly where appropriate instead of the planned separate service layer. Carry forward GetAll/FindAll, thread safety, late fees and integration tasks. 
### 3. Dated repository evidence

**Commits by person**
- **Preyashi** (3): Add GET and POST /api/customers; i havent tested it yet; Fix sql spacing and missing email parameter
- **Sakshee** (3): Add HashTable tests for resize and collisions; Add HashTable tests for missing keys, duplicates and Remove; Add HashTable tests for Count, Add and Search
- **Anju (Arunima)** (5): Add exception handler safety net returning error JSON; Return 500 with error JSON when database is down at login; Add recentRentals with names, due date and status to dashboard stats; Look up costume and customer names for recent rentals; Add CustomerRepository and fetch recent rentals in dashboard
**Pull requests merged**
- [PR #74](https://github.com/alizeedev/fancy-dress-hire-system/pull/74) `feature/customers-controller` (merged by Sakshee)
- [PR #73](https://github.com/alizeedev/fancy-dress-hire-system/pull/73) `feature/rentals.active` (merged by Anju (Arunima))
- [PR #72](https://github.com/alizeedev/fancy-dress-hire-system/pull/72) `feature/tests-hashtable-sakshee` (merged by Anju (Arunima))
- [PR #68](https://github.com/alizeedev/fancy-dress-hire-system/pull/68) `feature/rental-repository` (merged by Sakshee)
- [PR #66](https://github.com/alizeedev/fancy-dress-hire-system/pull/66) `feature/dashboard-stats` (merged by Sakshee)
- [PR #67](https://github.com/alizeedev/fancy-dress-hire-system/pull/67) `feature/error-handling` (merged by Sakshee)
- [PR #64](https://github.com/alizeedev/fancy-dress-hire-system/pull/64) `feature/costumes-endpoint` (merged by Sakshee)
- [PR #65](https://github.com/alizeedev/fancy-dress-hire-system/pull/65) `feature/dashboard-stats` (merged by Sakshee)

