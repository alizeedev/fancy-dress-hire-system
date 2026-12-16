# THE GRAND ATELIER
## Meeting 41. Storeroom, role changes and tracker review

**Date:** Sunday, 6 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 4 (5–14 December; revised dates)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee 
**Minutes prepared by:** Faheem   
**Minutes verified by:** Alizée 

### 1. Progress and discussion

Anju integrated the route service and endpoint, AI route tools, rental HashTable and confirmed-return flow; the prompt was adjusted to use full tool names. Preyashi updated SQL role constraints and CustomerId and delivered calendar .ics functionality. Sakshee connected edit/delete to PUT/DELETE, added images with fallback, the reminder button and resizable Concierge panel. Alizée reviewed Sprint 3 status against the tracker.

### 2. Decisions, follow-up and blockers

The dated team message confirms AvailableQuantity stored and IsAvailable calculated. Use Admin and Customer roles; customer-specific endpoints and route integration remained follow-up work. Image size and outstanding documentation were concerns. The tracker’s reported 10/26 Sprint 4 status reflects the existing note, not an independently verified count.

### 3. Dated repository evidence

**Commits by person**
- **Anju (Arunima)** (21): Prompt: full tool names so the model calls the right plugin; Prompt: find_costume_route rule + route example; Add find_costume_route AI tool (uses RouteFinder); Controller uses RouteFinder; register RouteFinder; Add RouteFinder service and RouteResult; Roles: Admin + Customer (Staff removed), tests updated; Add RouteResult model; Add GET /api/costumes/{id}/route (Dijkstra from the counter); Add StoreroomController with FindIndex helper; Add GetCostumeLocationAsync (parameterised); Prompt: no reservations, only offer tool-backed follow-ups, ask when unclear; get_overdue_rentals returns costume and customer names …
- **Preyashi** (2): Fix CHECK quotes, add QUOTED_IDENTIFIER and GO after drops; Switch roles to Admin + Customer, add CustomerId on Users, test customer login
- **Sakshee** (4): Add costume images folder with onerror monogram fallback and card polish; Add reminder button for .ics calendar downloads; Switch costumes edit/delete to PUT/DELETE; Add Atelier Concierge chat panel with markdown rendering and resize
**Pull requests merged**
- [PR #123](https://github.com/alizeedev/fancy-dress-hire-system/pull/123) `fix/tool-names` (merged by Preyashi)
- [PR #120](https://github.com/alizeedev/fancy-dress-hire-system/pull/120) `feature/costume-route` (merged by Preyashi)
- [PR #121](https://github.com/alizeedev/fancy-dress-hire-system/pull/121) `feature/user-roles` (merged by Preyashi)
- [PR #122](https://github.com/alizeedev/fancy-dress-hire-system/pull/122) `feature/customer-roles` (merged by Anju (Arunima))
- [PR #119](https://github.com/alizeedev/fancy-dress-hire-system/pull/119) `feature/dashboard-polish-sakshee` (merged by Anju (Arunima))
- [PR #118](https://github.com/alizeedev/fancy-dress-hire-system/pull/118) `feature/return-reminder` (merged by Sakshee)
- [PR #117](https://github.com/alizeedev/fancy-dress-hire-system/pull/117) `feature/costumes-crud-sakshee` (merged by Anju (Arunima))
- [PR #116](https://github.com/alizeedev/fancy-dress-hire-system/pull/116) `feature/chat-panel-sakshee` (merged by Anju (Arunima))
- [PR #115](https://github.com/alizeedev/fancy-dress-hire-system/pull/115) `feature/rental-hashtable` (merged by Preyashi)
- [PR #113](https://github.com/alizeedev/fancy-dress-hire-system/pull/113) `feature/process-return` (merged by Sakshee)
- [PR #114](https://github.com/alizeedev/fancy-dress-hire-system/pull/114) `feature/calender-ics` (merged by Anju (Arunima))

