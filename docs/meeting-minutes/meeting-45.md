# THE GRAND ATELIER
## Meeting 45. Catalogue expansion, Atelier and video planning

**Date:** Thursday, 10 December 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 4 (5–14 December; revised dates)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee   
**Minutes prepared by:** Faheem  
**Minutes verified by:** Alizée 

### 1. Progress and discussion

Alizée relayed the demo requirements, including a six-minute limit and a presentation of the system’s value. Faheem volunteered to present and needed the agreed talking points. Sakshee was preparing the full test pass and evidence; her commits also added the Atelier styling quiz, lazy images, pagination and visual reservation picker with Alizee's help. Anju expanded the catalogue with new collections and men’s costumes, updated category validation and added customer reminders and receipt fields.

### 2. Decisions, follow-up and blockers

Agree the demonstration points and complete the remaining feature integration before the full test pass. Testing should use the final Admin and Customer roles, not the obsolete Staff role mentioned in the earlier test plan.

### 3. Dated repository evidence

**Commits by person**
- **Sakshee** (3): add Atelier page: styling quiz, decorative costume showcase, catalogue-driven filters; add lazy image loading and Show more to the costume grids; polish reservations UX: visual costume picker, dropdown fix, remove topbar date
- **Anju (Arunima)** (8): Add 27 men's costumes (GA080-GA106) across collections; Mix collections in the All categories view; Replace Decades costumes with era-accurate looks (1920s-2010s); Category dropdowns for 7 collections + test for new category; Add 4 new collections: 39 costumes, storeroom racks, category validation; Add images for new costumes GA041-GA079; Add customer remind_my_return chat tool + role-based chat chips; Add dailyHirePrice, returnDate, lateFee to /api/me/rentals
**Pull requests merged**
- [PR #150](https://github.com/alizeedev/fancy-dress-hire-system/pull/150) `feature/atelier-sakshee` (merged by Anju (Arunima))
- [PR #149](https://github.com/alizeedev/fancy-dress-hire-system/pull/149) `feature/mens-costumes-anju` (merged by Sakshee)
- [PR #148](https://github.com/alizeedev/fancy-dress-hire-system/pull/148) `feature/reservations-picker-sakshee` (merged by Anju (Arunima))
- [PR #147](https://github.com/alizeedev/fancy-dress-hire-system/pull/147) `feature/collections-anju` (merged by Sakshee)
- [PR #146](https://github.com/alizeedev/fancy-dress-hire-system/pull/146) `feature/remind-my-return-anju` (merged by Sakshee)
- [PR #145](https://github.com/alizeedev/fancy-dress-hire-system/pull/145) `feature/receipts-anju` (merged by Sakshee)
- [PR #144](https://github.com/alizeedev/fancy-dress-hire-system/pull/144) `feature/styling-anju` (merged by Sakshee)

