# THE GRAND ATELIER
## Meeting 28. End-to-end login integration

**Date:** Monday, 23 November 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 1 (17–24 November)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee 
**Minutes prepared by:** Faheem  
**Minutes verified by:** Alizée  

### 1. Progress and discussion

Anju completed the login, logout and me endpoints and was aligning userName/userRole fields with the frontend. Sakshee merged frontend refinements and PasswordHasher tests. Preyashi’s database layer supported the login flow. 

### 2. Decisions, follow-up and blockers

Prepare the login demonstration and resolve the response-field mismatch. Record Faheem’s reported contribution as such; PR authorship alone does not prove it. The field-name fix merged on 24 November (PR #47).

### 3. Dated repository evidence

**Commits by person**
- **Anju (Arunima)** (1): Rename login and me fields to userName and userRole to match the frontend
- **Sakshee** (4): frontend: sidebar re-skin, real backend data, styled dropdowns; Edits on the frontend buttons and design; Add costume modals, add-customer, polish details image; Add unit tests for PasswordHasher service
**Pull requests merged**
- [PR #45](https://github.com/alizeedev/fancy-dress-hire-system/pull/45) `feature/frontend-fixes-sakshee` (merged by Anju (Arunima))
- [PR #46](https://github.com/alizeedev/fancy-dress-hire-system/pull/46) `feature/tests-passwordhasher-sakshee` (merged by Anju (Arunima))
- [PR #44](https://github.com/alizeedev/fancy-dress-hire-system/pull/44) `feature/auth-controller` (merged by Alizee)

