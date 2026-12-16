# THE GRAND ATELIER
## Meeting 39. Sprint 3 close and integration backlog

**Date:** Friday, 4 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 3 (1–4 December)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem  
**Minutes verified by:** Alizée  

### 1. Progress and discussion

Anju delivered AI chat integration, HashTable lookup and database fallback work, and began tool-backed rental/late-fee answers. Preyashi completed the transactional hire endpoint, added storeroom schema/location work and fixed return-date validation in development. Sakshee expanded HashTable tests for GetAll, FindAll and concurrency and added a negative-price late-fee test. Alizée reviewed issues and revised the board schedule; Faheem reported that minutes would be updated. The tracker noted remaining integration work.

### 2. Decisions, follow-up and blockers

Move unfinished integration and bug-fixing work into Sprint 4. The 4 December Preyashi plan records Counter as the storeroom start node, whole-metre distances and an alternative route. Availability representation was still to be settled. SQL defects #69–#71 had been identified and fixed in the repository history; closing issues was a separate administrative step.

### 3. Dated repository evidence

**Commits by person**
- **Preyashi** (5): Block returns before start date, fix typo; Add storeroom tables, map and costume locations,; Remove unused using; Add hire endpoint with SqlTransaction and keep HashTable in sync; Add GetNextIdAsync and HireRentalAsync
- **Anju (Arunima)** (14): Fix double full stop in system message; Fill in not-found instruction in system message; Show prices in Mauritian rupees (Rs); Tell assistant to use tools, never invent data, handle not found; Add calculate_late_fee agent tool using HashTable lookup; Add get_rental agent tool; Let the assistant call tools automatically; Register RentalTools as a kernel plugin; Add RentalTools with get_overdue_rentals agent tool; Serve customers from HashTable when database is down; Serve costumes from HashTable when database is down; Use HashTable GetAll and Search in DashboardController …
- **Sakshee** (2): Add 8 HashTable tests for GetAll, FindAll and threading safety; Add LateFeeCalculator test for negative price
**Pull requests merged**
- [PR #106](https://github.com/alizeedev/fancy-dress-hire-system/pull/106) `feature/rental-hire` (merged by Anju (Alizee))
- [PR #83](https://github.com/alizeedev/fancy-dress-hire-system/pull/83) `feature/frontend-plumbing-sakshee` (merged by Anju (Arunima))
- [PR #82](https://github.com/alizeedev/fancy-dress-hire-system/pull/82) `feature/db-fallback` (merged by Sakshee)
- [PR #81](https://github.com/alizeedev/fancy-dress-hire-system/pull/81) `feature/hashtable-lookups` (merged by Sakshee)
- [PR #80](https://github.com/alizeedev/fancy-dress-hire-system/pull/80) `feature/ai-chat` (merged by Anju (Arunima))

