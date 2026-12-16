# THE GRAND ATELIER
## Meeting 42. Customer access, chat memory and timing tests

**Date:** Monday, 7 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 4 (5–14 December; revised dates)  
**Participants recorded:** Anju, Sakshee, team / Preyashi and Alizée, Faheem   
**Minutes prepared by:** Faheem  
**Minutes verified by:** Alizée 

### 1. Progress and discussion

The standup initially described scheduled work on chat memory, route integration, timing tests and a team test pass. Same-day GitHub history records Anju implementing per-user eight-message ChatMemory and role-aware tools. Preyashi added registration, customer claims, own rentals/stats and protected admin endpoints; Sakshee integrated customer booking, receipts, route modal and timing tests. Alizée uploaded the Sprint 2 review. Faheem asked about the submission date and reminded members to start the report.

### 2. Decisions, follow-up and blockers

Submission date 18 December confirmed in the existing note. Keep customer data scoped to the signed-in CustomerId. Full integration testing was still to be completed. The direct array-scan benchmark was not yet merged; that came on 14 December (PR #158).

### 3. Dated repository evidence

**Commits by person**
- **Preyashi** (10): Add GET /api/me/stats for the customer dashboard; Make admin-only endpoints require the Admin role; Customers can only get .ics reminders for their own rentals; Customers always book under their own CustomerId from the cookie; Add GET /api/me/rentals (customer's own rentals from the cookie); Add CustomerId claim at login; /login and /me return customerId and fullName; Add CustomerId to User and read it in UserRepository; Move grand_atelier.sql back to database/; Add POST /api/auth/register; userrepository updates for customer logn
- **Anju (Arunima)** (9): Role-aware chat: customers only get available costumes; Late fee: returned date, no follow-ups for returned rentals; Prompt: late fee example + richer calculate_late_fee; calculate_late_fee: full sentence + already-returned check; hat memory: replay last 8 messages per user, save after each reply; Register HashTable<ChatMemory> singleton; Add ChatMemory class (last 8 messages, own arrays); Slim get_available_costumes to id, name, available, price; Active rentals: add startDate and totalCost
- **Alizée** (1): Add Sprint 2 review and retrospective
- **Sakshee** (4): Add customer self-book, printable receipt modal, calendar live preview; Add Stopwatch timing test at 100/1k/10k/100k items; Role-based conditionals + calendar real data (Task Cal) + rentals UX polish; Add chat bubble to all pages, Locate modal with Dijkstra route, fix form + button alignment
**Pull requests merged**
- [PR #136](https://github.com/alizeedev/fancy-dress-hire-system/pull/136) `feature/customer-own-booking` (merged by Anju (Arunima))
- [PR #135](https://github.com/alizeedev/fancy-dress-hire-system/pull/135) `feature/role-aware-chat` (merged by Preyashi)
- [PR #134](https://github.com/alizeedev/fancy-dress-hire-system/pull/134) `feature/richer-late-fee` (merged by Preyashi)
- [PR #133](https://github.com/alizeedev/fancy-dress-hire-system/pull/133) `feature/customer-login` (merged by Anju (Arunima))
- [PR #132](https://github.com/alizeedev/fancy-dress-hire-system/pull/132) `feature/chat-memory` (merged by Anju (Arunima))
- [PR #131](https://github.com/alizeedev/fancy-dress-hire-system/pull/131) `docs/sprint-2-review` (merged by Alizée)
- [PR #130](https://github.com/alizeedev/fancy-dress-hire-system/pull/130) `feature/slim-available-costumes` (merged by Preyashi)
- [PR #129](https://github.com/alizeedev/fancy-dress-hire-system/pull/129) `fix/move-sql-back` (merged by Anju (Arunima))
- [PR #128](https://github.com/alizeedev/fancy-dress-hire-system/pull/128) `feature/active-rental-fields` (merged by Preyashi)
- [PR #127](https://github.com/alizeedev/fancy-dress-hire-system/pull/127) `feature/customer-roles` (merged by Anju (Arunima))
- [PR #126](https://github.com/alizeedev/fancy-dress-hire-system/pull/126) `feature/self-book-and-receipt-sakshee` (merged by Anju (Arunima))
- [PR #125](https://github.com/alizeedev/fancy-dress-hire-system/pull/125) `feature/hashtable-timing-tests-sakshee` (merged by Anju (Arunima))
- [PR #124](https://github.com/alizeedev/fancy-dress-hire-system/pull/124) `feature/locate-and-roles-sakshee` (merged by Anju (Arunima))

