# Role-Based Functional and Integration Test Pass

| | |
|---|---|
| **Tester** | Sakshee R |
| **Date** | 14 December 2026 |
| **Build** | main @ freeze commit |
| **Linked sprint issue** | #104 — Complete full role-based functional and integration test pass |

## 1. Purpose

This document is the evidence record for the role-based functional and integration test pass agreed in the sprint. Each row below is one user-visible scenario exercised end-to-end through the running application (frontend + API + SQL Server). For each scenario the tester records the actual behaviour, pass/fail status, and a note or linked GitHub issue if the scenario failed.

## 2. Test environment

- **OS:** Windows 11
- **Browser:** Chrome (latest)
- **Backend:** ASP.NET Core 10 Web API on `https://localhost:xxxx`
- **Database:** SQL Server LocalDB, seeded from `grand_atelier.sql`
- **Admin credentials:** `admin` / `Admin123!`
- **Customer credentials:** `john` / `Customer123!`

## 3. Test matrix

| # | Role | Scenario | Expected result | Actual result | Status | Notes / Issue |
|---|------|----------|-----------------|---------------|--------|---------------|
| 1 | Admin | Login with valid admin credentials | Redirected to dashboard.html, sidebar shows 'Atelier Admin', 4 admin stat tiles visible | Dashboard loaded, nav shows Atelier Admin, 4 tiles visible | Pass |  |
| 2 | Customer | Login with valid customer credentials (john / Customer123!) | Redirected to atelier.html, sidebar shows 'John Doe', customer-only sections visible | Atelier loaded, nav shows John Doe | Pass |  |
| 3 | Both | Login with wrong password | Error message 'Invalid username or password' shown, no redirect | Error message shown, stayed on login page | Pass |  |
| 4 | Both | Login with empty username and password | Inline validation message, no network call | Inline message shown, no network call | Pass |  |
| 5 | Both | Register a new customer account | Account created, redirected to login.html with success note, new login works | Account created, redirected to login, new login works | Pass |  |
| 6 | Both | Register with password mismatch on confirm | Submit button stays disabled, 'Passwords do not match' shown | Submit disabled, mismatch message shown live | Pass |  |
| 7 | Both | Register with invalid email (no @) | Inline validation message, no network call | Validation blocked submit, no network call | Pass |  |
| 8 | Both | Logout from the sidebar | Logout modal opens, confirming logs out and redirects to login.html, chat history cleared | Modal opened, confirmed, back to login | Pass |  |
| 9 | Admin | View admin dashboard stats | Four tiles populated with real numbers from the DB | 4 tiles show real numbers (248 / 239 / 9 / 3) | Pass |  |
| 10 | Admin | View Recent Reservations table on dashboard | Shows 5 most recent rentals across all customers with correct status badges | 5 recent rentals shown with correct status badges | Pass |  |
| 11 | Admin | Click a dashboard quick-action card | Routes to the correct page | Routes to correct page as per card | Pass |  |
| 12 | Customer | View customer dashboard stats | Three personal tiles (My On Hire, My Overdue, Returned All Time) show this customer's totals only | 3 personal tiles show this customer's totals only | Pass |  |
| 13 | Customer | View My Recent Reservations on dashboard | Shows this customer's rentals only; no other customers' data leaks | Only this customer's rentals shown | Pass |  |
| 14 | Both | Load Collection page | Costume grid renders, 24 cards shown initially, Show More button visible | Grid renders 24 cards, Show More visible | Pass |  |
| 15 | Both | Filter by category (Royal) | Grid updates to Royal costumes only, count reflects filter | Grid updates to Royal only, count reflects filter | Pass |  |
| 16 | Both | Filter by availability (Available only) | Grid updates to pieces with availableQuantity > 0 | Grid shows only pieces with stock > 0 | Pass |  |
| 17 | Both | Filter by size (M) via More modal | Grid updates to size M pieces only | Grid updates to size M only | Pass |  |
| 18 | Both | Search 'queen' in the search box | Grid updates as you type, case-insensitive matches shown | Grid updates on each keystroke, case-insensitive | Pass |  |
| 19 | Both | Click Show More at the foot of the grid | Loads 20 more cards, running count updates | 20 more cards loaded, count updates | Pass |  |
| 20 | Both | Click the pin on a costume card | Storeroom Location modal opens, Dijkstra route and metres shown | Locate modal opens, route and metres shown | Pass |  |
| 21 | Both | Click Details on a costume card | Details modal opens with name, era, price, size, stock | Details modal shows full record | Pass |  |
| 22 | Admin | Click Add Costume on Collection toolbar | Form modal opens for a new costume | Add Costume form modal opens | Pass |  |
| 23 | Admin | Submit Add Costume form with valid data | Toast 'Costume added', modal closes, card appears in grid | Toast shown, modal closes, card added | Pass |  |
| 24 | Admin | Submit Add Costume form with price = 0 | Red validation message, form does not submit | Validation message shown, form stays open | Pass |  |
| 25 | Admin | Click Edit on a costume details modal | Form modal opens pre-filled, ID disabled | Form opens pre-filled, ID field disabled | Pass |  |
| 26 | Admin | Edit and save a costume | Toast 'Costume updated', card updates in grid | Toast shown, card updated in grid | Pass |  |
| 27 | Admin | Click Delete on a costume details modal | Delete confirmation modal opens, Delete removes card and shows toast | Confirmation modal opens, delete works, toast shown | Pass |  |
| 28 | Customer | Confirm Add Costume button is hidden from customer | No Add Costume button visible on Collection (restricted access) | No Add Costume button shown | Pass |  |
| 29 | Both | Load Reservations page | Calendar renders with correct month, legend shown, cells colour-coded | Calendar renders, legend and coloured cells visible | Pass |  |
| 30 | Both | Click month navigation arrows | Calendar steps to prev/next month, cells repaint | Month navigation works, cells repaint | Pass |  |
| 31 | Both | Pick start and due dates | Preview shading appears on the covered days with a dashed-gold outline | Dashed-gold preview shading appears on covered days | Pass |  |
| 32 | Admin | Create a reservation (admin picks customer + costume + dates) | Receipt modal opens with correct piece, dates, total; row appears in Active Rentals | Receipt opens with correct details, row in Active Rentals | Pass |  |
| 33 | Admin | Submit reservation form with due date before start date | Red validation message, no API call | Validation message shown, no API call | Pass |  |
| 34 | Admin | Click Return on an Active Rentals row | Row updates to Returned state, availability increases by 1 | Row marked returned, available stock increases | Pass |  |
| 35 | Admin | Add a new customer from the + New button | Customer modal opens, saves, new customer appears in the dropdown | Modal opens, saves, new customer in dropdown | Pass |  |
| 36 | Customer | Reservations page shows 'Booking as John Doe' chip | Customer dropdown replaced by read-only chip of the logged-in name | Read-only chip with 'Booking as John Doe' shown | Pass |  |
| 37 | Customer | Open the costume picker from the Choose button | Picker modal opens with search, category filter, grid of photo cards | Picker modal opens with search, filter and photo cards | Pass |  |
| 38 | Customer | Pick a costume in the modal | Modal closes, Selected Costume panel shows the picked piece and its price | Modal closes, Selected Costume shows the pick | Pass |  |
| 39 | Customer | Confirm a reservation | Receipt modal opens, reservation visible in customer dashboard after close | Receipt opens, reservation shows on customer dashboard | Pass |  |
| 40 | Customer | Confirm Active Rentals table is hidden from customer | No all-customer table visible (restricted access) | No Active Rentals table visible to customer | Pass |  |
| 41 | Customer | Open The Atelier from top nav | Hero loads with full image, marquee of pieces scrolls beneath, back button hidden | Hero + marquee visible, back button hidden | Pass |  |
| 42 | Customer | Hover over the marquee | Scroll animation pauses | Marquee pauses on hover | Pass |  |
| 43 | Customer | Click Find Your Look in the hero | Quiz section reveals, back button appears top-left, page scrolls to quiz | Quiz revealed, back button appears, page scrolled to quiz | Pass |  |
| 44 | Customer | Submit quiz with all four answers | Results grid appears below quiz with matching pieces ordered available-first then by price | Results grid shown, matching pieces listed | Pass |  |
| 45 | Customer | Submit quiz with no answers | Inline 'Please choose at least one detail' note appears | Inline note shown, no API call | Pass |  |
| 46 | Customer | Submit quiz with answers that match nothing | Loosens filters and shows 'We loosened your budget and era' note | Loosen note shown with relaxed matches | Pass |  |
| 47 | Customer | Click Reserve on a result card | Routes to rentals.html with the costume preselected | Routes to rentals with the piece preselected | Pass |  |
| 48 | Customer | Click Details on a result card | Routes to costumes.html with the details modal open for that piece | Routes to costumes with details modal open | Pass |  |
| 49 | Customer | Click Surprise Me in the hero | Spotlight reveals with one picked piece, back button appears | Spotlight revealed with picked piece, back button appears | Pass |  |
| 50 | Customer | Click Another on the spotlight | New piece picked without full page reload, fades in | New piece fades in, no page reload | Pass |  |
| 51 | Customer | Click Back to the Atelier | Both the quiz and the spotlight hide, page scrolls back to hero | Quiz and spotlight hidden, page back at hero | Pass |  |
| 52 | Customer | Click a Shop by Collection tile | Routes to Collection filtered by that category | Routes to Collection with category filter applied | Pass |  |
| 53 | Both | Open Concierge from the floating bubble | Panel opens with welcome, chips tied to the user's role | Panel opens with welcome and role-aware chips | Pass |  |
| 54 | Admin | Click 'Which rentals are overdue?' chip | Concierge replies with overdue rentals as a markdown table with highlighted IDs | Table of overdue rentals returned with highlighted IDs | Pass |  |
| 55 | Admin | Ask 'What is the late fee for R007?' | Concierge returns the correct late fee | Correct late fee returned for R007 | Pass |  |
| 56 | Admin | Ask 'Where is GA015 kept in the storeroom?' | Concierge returns the rack name and Dijkstra route | Rack name and walking route returned | Pass |  |
| 57 | Admin | Confirm a proposed return (follow-up 'yes') | Inline receipt card rendered in the chat with return details | Inline receipt card rendered in chat | Pass |  |
| 58 | Customer | Click 'When is my costume due?' chip | Concierge replies with the customer's own due dates only | Customer's own due dates returned, no other data | Pass |  |
| 59 | Customer | Ask 'remind me to return my costume' | Concierge returns the reminder and offers to send an .ics file | Reminder returned, .ics offered | Pass |  |
| 60 | Customer | Resize the chat panel from the top-left handle | Panel resizes, still readable at the new size | Panel resized smoothly, content readable | Pass |  |
| 61 | Both | Maximise the chat panel | Chat covers viewport, restore button swaps in | Chat maximised to viewport, restore button shown | Pass |  |
| 62 | Customer | Confirm no admin-only buttons flash on page load | No Add Costume / Edit / Delete appear at any point (restricted access) | No admin buttons appeared at any point | Pass |  |
| 63 | Admin | Confirm no customer-only panels visible on admin pages | No Booking As chip on Reservations, no personal stat tiles on Dashboard | Customer-only panels not shown to admin | Pass |  |
| 64 | Customer | Hit GET /api/costumes while logged in as customer | 200 OK — read access is allowed | 200 OK returned, data readable | Pass |  |
| 65 | Customer | Hit POST /api/costumes while logged in as customer | 401 or 403 — admin-only endpoint blocked server-side (restricted access) | 403 Forbidden returned, admin-only endpoint blocked | Pass |  |
| 66 | Both | Page renders with top navigation bar on every logged-in page | Bar is identical across Dashboard, Collection, Atelier, Reservations | Nav bar identical across all 4 pages | Pass |  |
| 67 | Both | Current page highlighted in top nav | Gold underline on the current page link | Current page shows gold underline | Pass |  |
| 68 | Both | Enable prefers-reduced-motion in the OS | Marquee and reveal animations stop, content still accessible | Animations stopped, content remained accessible | Pass |  |
| 69 | Both | Tab through a form | Focus ring visible, logical tab order | Focus ring visible, tab order logical | Pass |  |

## 4. Summary of outcome

- **Total scenarios:** 69
- **Passed:** 69
- **Failed:** 0
- **Blocked:** 0

All role-based functional and integration scenarios passed. No GitHub issues raised from this pass. The system is ready for the team-wide integration test on freeze day.

## 5. Screenshots

Supporting screenshots are stored alongside this file in the `screenshots/` folder. Key restricted-access evidence captured:

- `restricted_28_add_costume_hidden.png` — Collection page as customer, no Add Costume button
- `restricted_40_active_rentals_hidden.png` — Reservations page as customer, no Active Rentals table
- `restricted_62_no_admin_flash.png` — Customer page load, no admin controls appear at any point
- `restricted_65_post_blocked_403.png` — Network tab showing POST /api/costumes returning 403 while logged in as customer

## 6. Bugs discovered

| Scenario # | Severity | Issue # | Status |
|-----------|----------|---------|--------|
| _None — all 69 scenarios passed_ | — | — | — |

## 7. Sign-off

- **Tester:** Sakshee R &nbsp;·&nbsp; **Date:** 14 December 2026
- **Scrum Master review:** Alizée &nbsp;·&nbsp; _Date: ____________________________________________________________________
