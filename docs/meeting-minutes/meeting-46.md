# THE GRAND ATELIER
## Meeting 46. Code freeze change and scope control

**Date:** Friday, 11 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 4 (5–14 December; revised dates)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem 
**Minutes verified by:** Alizée 

### 1. Progress and discussion

Anju reported 106 costumes across seven categories and ongoing frontend improvements following lecturer feedback. Alizée asked about extending the freeze and recorded the new date. Sakshee needed the final code for integration testing. Preyashi was working on final SQL fixes and reported that the proposed password-recovery approach would not provide a functional email flow. Anju’s commits updated the customer landing experience and removed the recovery option.

### 2. Decisions, follow-up and blockers

Code freeze moved from Friday 11 December to Monday 14 December. Sprint 4: 5–14 December; Sprint 5: 15–18 December. Testing could continue after freeze but new functionality was to stop. Password recovery was dropped from final scope. Reduced testing time was the main risk.

### 3. Dated repository evidence

**Commits by person**
- **Anju (Arunima)** (3): customers land on the Atelier after login; Atelier: scroll story, collections, surprise me, find your look, how it works, closing + CSS cleanup; Remove forgot password, fix register (missing api.js), sidebar highlight, gender hints
- **Preyashi** (1): fix some errors
**Pull requests merged**
- [PR #151](https://github.com/alizeedev/fancy-dress-hire-system/pull/151) `fix/db--down-message` (merged by Anju (Arunima))

