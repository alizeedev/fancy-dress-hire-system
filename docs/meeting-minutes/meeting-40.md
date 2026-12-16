# THE GRAND ATELIER
## Meeting 40. Sprint 4 planning and final feature integration

**Date:** Saturday, 5 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 4 (5–14 December; revised dates)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem  
**Minutes verified by:** Alizée 
### 1. Progress and discussion

Anju delivered StoreroomGraph and Dijkstra tests for shortest distances, path reconstruction and unreachable locations, and began a process_return confirmation flow. Preyashi added storage models/repository, costume POST/PUT/DELETE endpoints with HashTable synchronisation and CalendarService work. Sakshee improved registration and login and added a provisional password-recovery modal. Alizée was updating the Sprint 4 board.

### 2. Decisions, follow-up and blockers

Sprint 4 focus: AI tools, route endpoint, customer authentication, final testing and code freeze. The recovery modal was only a placeholder, not a functioning reset service. Later scope decision on 11 December removed it. Sprint 4 ran 5–14 December after the subsequent deadline adjustment.

### 3. Dated repository evidence

**Commits by person**
- **Preyashi** (3): Add CalendarService with unit tests; Add costume POST, PUT and DELETE endpoints with HashTable sync; Add StorageRepository, storage models and RentalRepository.GetAllAsync
- **Anju (Arunima)** (13): Chat returns confirm when process_return prepares a return; Add process_return tool: prepares return, saves nothing; Add test: unreachable place gets empty route; GetRoute returns empty route when place can't be reached; Rename test file to match class name; Add GetRoute test: path goes through corridor; Add GetRoute: rebuild path from previous array; Add Dijkstra test: picks shorter route in metres; Dijkstra: update neighbours with shorter routes; Dijkstra: pick closest unvisited place each round; Add Dijkstra setup: dist, visited, previous; Add AddEdge filling both directions …
- **Alizee and Sakshee** (3): Add forgot-password modal (3-step flow with placeholder reset); Register page: confirm password with live match, SVG eye toggles, viewport-constrained panel; Update login page for customer access: add register and forgot-password links, update subtitle and footer
**Pull requests merged**
- [PR #112](https://github.com/alizeedev/fancy-dress-hire-system/pull/112) `feature/frontend-auth-pages-sakshee` (merged by Anju (Arunima))
- [PR #111](https://github.com/alizeedev/fancy-dress-hire-system/pull/111) `feature/costume-crud-(create,read,update,delete)` (merged by Anju (Arunima))
- [PR #110](https://github.com/alizeedev/fancy-dress-hire-system/pull/110) `feature/storeroom-graph` (merged by Preyashi)
- [PR #109](https://github.com/alizeedev/fancy-dress-hire-system/pull/109) `feature/storeroom` (merged by Anju (Alizee))
- [PR #107](https://github.com/alizeedev/fancy-dress-hire-system/pull/107) `feature/agent-tools` (merged by Preyashi)
- [PR #108](https://github.com/alizeedev/fancy-dress-hire-system/pull/108) `fix/return-not-started` (merged by Anju (Arunima))

