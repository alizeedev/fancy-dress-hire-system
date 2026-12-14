# Role-Based Functional and Integration Test Pass

| | |
|---|---|
| **Tester** | Sakshee R |
| **Date** | 14 December 2026 |
| **Build** | main @ freeze commit |
| **Linked sprint issue** | #(fill in) — Complete full role-based functional and integration test pass |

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
| 1 | Admin | Login with valid admin credentials | Redirected to dashboard.html, sidebar shows 'Atelier Admin', 4 admin stat tiles visible |  |  |  |
| 2 | Customer | Login with valid customer credentials (john / Customer123!) | Redirected to atelier.html, sidebar shows 'John Doe', customer-only sections visible |  |  |  |
| 3 | Both | Login with wrong password | Error message 'Invalid username or password' shown, no redirect |  |  |  |
| 4 | Both | Login with empty username and password | Inline validation message, no network call |  |  |  |
| 5 | Both | Register a new customer account | Account created, redirected to login.html with success note, new login works |  |  |  |
| 6 | Both | Register with password mismatch on confirm | Submit button stays disabled, 'Passwords do not match' shown |  |  |  |
| 7 | Both | Register with invalid email (no @) | Inline validation message, no network call |  |  |  |
| 8 | Both | Logout from the sidebar | Logout modal opens, confirming logs out and redirects to login.html, chat history cleared |  |  |  |
| 9 | Admin | View admin dashboard stats | Four tiles populated with real numbers from the DB |  |  |  |
| 10 | Admin | View Recent Reservations table on dashboard | Shows 5 most recent rentals across all customers with correct status badges |  |  |  |
| 11 | Admin | Click a dashboard quick-action card | Routes to the correct page |  |  |  |
| 12 | Customer | View customer dashboard stats | Three personal tiles (My On Hire, My Overdue, Returned All Time) show this customer's totals only |  |  |  |
| 13 | Customer | View My Recent Reservations on dashboard | Shows this customer's rentals only; no other customers' data leaks |  |  |  |
| 14 | Both | Load Collection page | Costume grid renders, 24 cards shown initially, Show More button visible |  |  |  |
| 15 | Both | Filter by category (Royal) | Grid updates to Royal costumes only, count reflects filter |  |  |  |
| 16 | Both | Filter by availability (Available only) | Grid updates to pieces with availableQuantity > 0 |  |  |  |
| 17 | Both | Filter by size (M) via More modal | Grid updates to size M pieces only |  |  |  |
| 18 | Both | Search 'queen' in the search box | Grid updates as you type, case-insensitive matches shown |  |  |  |
| 19 | Both | Click Show More at the foot of the grid | Loads 20 more cards, running count updates |  |  |  |
| 20 | Both | Click the pin on a costume card | Storeroom Location modal opens, Dijkstra route and metres shown |  |  |  |
| 21 | Both | Click Details on a costume card | Details modal opens with name, era, price, size, stock |  |  |  |
| 22 | Admin | Click Add Costume on Collection toolbar | Form modal opens for a new costume |  |  |  |
| 23 | Admin | Submit Add Costume form with valid data | Toast 'Costume added', modal closes, card appears in grid |  |  |  |
| 24 | Admin | Submit Add Costume form with price = 0 | Red validation message, form does not submit |  |  |  |
| 25 | Admin | Click Edit on a costume details modal | Form modal opens pre-filled, ID disabled |  |  |  |
| 26 | Admin | Edit and save a costume | Toast 'Costume updated', card updates in grid |  |  |  |
| 27 | Admin | Click Delete on a costume details modal | Delete confirmation modal opens, Delete removes card and shows toast |  |  |  |
| 28 | Customer | Confirm Add Costume button is hidden from customer | No Add Costume button visible on Collection (restricted access) |  |  |  |
| 29 | Both | Load Reservations page | Calendar renders with correct month, legend shown, cells colour-coded |  |  |  |
| 30 | Both | Click month navigation arrows | Calendar steps to prev/next month, cells repaint |  |  |  |
| 31 | Both | Pick start and due dates | Preview shading appears on the covered days with a dashed-gold outline |  |  |  |
| 32 | Admin | Create a reservation (admin picks customer + costume + dates) | Receipt modal opens with correct piece, dates, total; row appears in Active Rentals |  |  |  |
| 33 | Admin | Submit reservation form with due date before start date | Red validation message, no API call |  |  |  |
| 34 | Admin | Click Return on an Active Rentals row | Row updates to Returned state, availability increases by 1 |  |  |  |
| 35 | Admin | Add a new customer from the + New button | Customer modal opens, saves, new customer appears in the dropdown |  |  |  |
| 36 | Customer | Reservations page shows 'Booking as John Doe' chip | Customer dropdown replaced by read-only chip of the logged-in name |  |  |  |
| 37 | Customer | Open the costume picker from the Choose button | Picker modal opens with search, category filter, grid of photo cards |  |  |  |
| 38 | Customer | Pick a costume in the modal | Modal closes, Selected Costume panel shows the picked piece and its price |  |  |  |
| 39 | Customer | Confirm a reservation | Receipt modal opens, reservation visible in customer dashboard after close |  |  |  |
| 40 | Customer | Confirm Active Rentals table is hidden from customer | No all-customer table visible (restricted access) |  |  |  |
| 41 | Customer | Open The Atelier from top nav | Hero loads with full image, marquee of pieces scrolls beneath, back button hidden |  |  |  |
| 42 | Customer | Hover over the marquee | Scroll animation pauses |  |  |  |
| 43 | Customer | Click Find Your Look in the hero | Quiz section reveals, back button appears top-left, page scrolls to quiz |  |  |  |
| 44 | Customer | Submit quiz with all four answers | Results grid appears below quiz with matching pieces ordered available-first then by price |  |  |  |
| 45 | Customer | Submit quiz with no answers | Inline 'Please choose at least one detail' note appears |  |  |  |
| 46 | Customer | Submit quiz with answers that match nothing | Loosens filters and shows 'We loosened your budget and era' note |  |  |  |
| 47 | Customer | Click Reserve on a result card | Routes to rentals.html with the costume preselected |  |  |  |
| 48 | Customer | Click Details on a result card | Routes to costumes.html with the details modal open for that piece |  |  |  |
| 49 | Customer | Click Surprise Me in the hero | Spotlight reveals with one picked piece, back button appears |  |  |  |
| 50 | Customer | Click Another on the spotlight | New piece picked without full page reload, fades in |  |  |  |
| 51 | Customer | Click Back to the Atelier | Both the quiz and the spotlight hide, page scrolls back to hero |  |  |  |
| 52 | Customer | Click a Shop by Collection tile | Routes to Collection filtered by that category |  |  |  |
| 53 | Both | Open Concierge from the floating bubble | Panel opens with welcome, chips tied to the user's role |  |  |  |
| 54 | Admin | Click 'Which rentals are overdue?' chip | Concierge replies with overdue rentals as a markdown table with highlighted IDs |  |  |  |
| 55 | Admin | Ask 'What is the late fee for R007?' | Concierge returns the correct late fee |  |  |  |
| 56 | Admin | Ask 'Where is GA015 kept in the storeroom?' | Concierge returns the rack name and Dijkstra route |  |  |  |
| 57 | Admin | Confirm a proposed return (follow-up 'yes') | Inline receipt card rendered in the chat with return details |  |  |  |
| 58 | Customer | Click 'When is my costume due?' chip | Concierge replies with the customer's own due dates only |  |  |  |
| 59 | Customer | Ask 'remind me to return my costume' | Concierge returns the reminder and offers to send an .ics file |  |  |  |
| 60 | Customer | Resize the chat panel from the top-left handle | Panel resizes, still readable at the new size |  |  |  |
| 61 | Both | Maximise the chat panel | Chat covers viewport, restore button swaps in |  |  |  |
| 62 | Customer | Confirm no admin-only buttons flash on page load | No Add Costume / Edit / Delete appear at any point (restricted access) |  |  |  |
| 63 | Admin | Confirm no customer-only panels visible on admin pages | No Booking As chip on Reservations, no personal stat tiles on Dashboard |  |  |  |
| 64 | Customer | Hit GET /api/costumes while logged in as customer | 200 OK — read access is allowed |  |  |  |
| 65 | Customer | Hit POST /api/costumes while logged in as customer | 401 or 403 — admin-only endpoint blocked server-side (restricted access) |  |  |  |
| 66 | Both | Page renders with top navigation bar on every logged-in page | Bar is identical across Dashboard, Collection, Atelier, Reservations |  |  |  |
| 67 | Both | Current page highlighted in top nav | Gold underline on the current page link |  |  |  |
| 68 | Both | Enable prefers-reduced-motion in the OS | Marquee and reveal animations stop, content still accessible |  |  |  |
| 69 | Both | Tab through a form | Focus ring visible, logical tab order |  |  |  |

## 4. Summary of outcome

- **Total scenarios:** 69
- **Passed:** _____
- **Failed:** _____
- **Blocked:** _____

_(Fill in once the pass is complete.)_

## 5. Screenshots

Supporting screenshots are stored alongside this file in the `screenshots/` folder. Each screenshot is named for the scenario number it evidences (for example `02_customer_login.png`, `28_restricted_add_costume_hidden.png`, `65_restricted_post_blocked.png`).

Key restricted-access screenshots to capture:
- Collection page as customer: no Add Costume button
- Costume details modal as customer: no Edit or Delete buttons
- Reservations page as customer: no Active Rentals table, read-only Booking As chip
- Network tab showing `POST /api/costumes` returning 401/403 while logged in as customer

## 6. Bugs discovered

| Scenario # | Severity | Issue # | Status |
|-----------|----------|---------|--------|
| _(none yet)_ | | | |

## 7. Sign-off

- **Tester:** Sakshee R &nbsp;·&nbsp; _Date: _____________________________________________________________________
- **Scrum Master review:** Alizée &nbsp;·&nbsp; _Date: _____________________________________________________________
