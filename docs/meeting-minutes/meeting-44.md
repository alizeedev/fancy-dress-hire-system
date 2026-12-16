# THE GRAND ATELIER
## Meeting 44. Frontend redesign and final feature planning

**Date:** Wednesday, 9 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 4 (5–14 December; revised dates)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem   
**Minutes verified by:** Alizée 

### 1. Progress and discussion
 
Preyashi worked on final SQL and account-related work, Sakshee’s calendar/notification and test tasks, and Anju’s dependency cleanup and frontend tasks as scheduled items. The GitHub evidence shows Sakshee reworking navigation and costume cards, and Anju adding the admin receipts endpoint, image upload validation and the parchment/gold styling. 

### 2. Decisions, follow-up and blockers

Continue the final Sprint 4 work; prioritise UI, image upload, receipts, tests and dependency cleanup. The formal record notes a proposed multi-size redesign was deferred because of late schema-change risk. Do not describe scheduled password-reset work or package cleanup as finished on 9 December.

### 3. Dated repository evidence

**Commits by person**
- **Anju (Arunima)** (5): Restyle site: parchment theme, framed cards/panels/tables, gold button shine; Add GET /api/rentals/receipts for admin; Save uploaded costume image as <id>.png; Add image upload endpoint checks; Give CostumesController IWebHostEnvironment for image saving
- **Sakshee** (2): Rework navbar, layout, costume cards, and styles
**Pull requests merged**
- [PR #143](https://github.com/alizeedev/fancy-dress-hire-system/pull/143) `feature/nav-hero-sakshee` (merged by Anju (Arunima))
- [PR #142](https://github.com/alizeedev/fancy-dress-hire-system/pull/142) `feature/nav-hero-sakshee` (merged by Anju (Arunima))
- [PR #141](https://github.com/alizeedev/fancy-dress-hire-system/pull/141) `feature/costume-image-upload-anju` (merged by Sakshee)

