# The Grand Atelier
### A Fancy Dress Hire System (CST2550 group coursework)

A costume hire system for staff and customers: browse the collection, reserve costumes, process returns with late fees, and ask the **Atelier Concierge** (an AI assistant) for help.

- **Backend:** ASP.NET Core Web API, C#, .NET 10
- **Frontend:** plain HTML, CSS and JavaScript in `wwwroot` (no frameworks)
- **Database:** Microsoft SQL Server, parameterised SQL only
- **Data structure:** our own `HashTable<TValue>` (no built-in collections for storage)
- **AI:** Semantic Kernel (the only third-party library the brief allows) with Groq through the OpenAI connector
- **Tests:** MSTest

## Team

| Member | Role |
|---|---|
| Alizée Mwiza Ndaruhutse | Scrum Master |
| Faheem Abbas Merchant | Secretary |
| Arunima Teemul | Developer |
| Preyashi Ramful | Developer |
| Sakshee Rughoobur | Tester |

## Project structure

```
FancyDressHireSystem/
  FancyDressHireSystem.Api/     controllers, AI agent tools (Agent/), wwwroot front end
  FancyDressHireSystem.Core/    models, repositories (Data/), HashTable (DataStructures/), services
  FancyDressHireSystem.Tests/   MSTest unit tests
database/grand_atelier.sql      creates the tables and loads the sample data (106 costumes)
docs/                           meeting minutes
ProjectManagement/              Scrum artefacts
```

## Running it locally

**1. Database.** Run `database/grand_atelier.sql` against a SQL Server database called `FancyDressHireSystem`. The default connection string in `appsettings.json` uses LocalDB. To use another server (e.g. Docker), override it with user-secrets:

```bash
cd FancyDressHireSystem/FancyDressHireSystem.Api
dotnet user-secrets set "ConnectionStrings:GrandAtelier" "Server=localhost;Database=FancyDressHireSystem;User Id=sa;Password=<your password>;TrustServerCertificate=True"
```

**2. AI key.** The Concierge needs a free Groq API key. It is kept in user-secrets, never in the repository:

```bash
dotnet user-secrets set "Groq:ApiKey" "<your Groq key>"
```

Without a key the site still works; only the chat replies with an error.

**3. Run.**

```bash
dotnet run --project FancyDressHireSystem/FancyDressHireSystem.Api
```

Open **http://localhost:5022**.

**Demo logins** (sample data only):

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `Admin123!` |
| Customer | `john` | `Customer123!` |

Admins land on the Dashboard, customers on the Atelier. New customers can sign up on the Register page.

**4. Tests.**

```bash
dotnet test FancyDressHireSystem/FancyDressHireSystem.Tests
```

## Features

**Admin**
- Dashboard with collection statistics and recent reservations
- Collection: search and filter 106 costumes; add, edit and delete costumes; upload a PNG photo
- Storeroom route: the shortest walking path from the counter to a costume's rack (Dijkstra)
- Reservations: availability calendar, hire form for any customer, active rentals, process returns with a late fee of 1.5x the daily rate per day late
- All Receipts: every rental, with a printable receipt
- Add to calendar: an `.ics` return reminder

**Customer**
- The Atelier: a landing page with the collections, a "Surprise me" suggestion and a "Find your look" quiz
- Book a costume for themselves, see My Reservations and print their receipts

**Atelier Concierge (AI)**
- Admin tools: overdue rentals, late fees, prepare a return (confirmed by the user before anything is saved), return reminders, storeroom routes, receipts
- Customer tools: available costumes, their own due dates, their own receipts
- Tools are chosen on the server by role, and the customer ID comes from the login cookie, never from the AI
- Remembers the last 8 messages per user (`ChatMemory`)

## Hash table

`Core/DataStructures/HashTable.cs`: a generic `HashTable<TValue>` with string keys, written by us because the brief does not allow `List` or `Dictionary` for storage.

Tables keyed by ID: costumes (`GA001`), customers (`C001`), rentals (`R001`), plus each user's chat memory keyed by username. SQL Server is the master copy; the repositories load each table once at startup, and the hash table is also used as a fallback if the database is unavailable.

**Methods**
- `Add(key, value)`: adds an item; throws if the key already exists
- `Search(key)`: returns the item, or `null`
- `Remove(key)`: `true` if something was removed, otherwise `false`
- `GetAll()`: every item as an array (empty, never `null`)
- `FindAll(match)`: every item that matches a condition, e.g. a category or a name search
- `Count`: number of items

**Implementation.** Separate chaining with our own `HashNode` objects (no `LinkedList`). It starts with 16 buckets and doubles when the load factor goes over 0.75. A lock around every operation makes it thread-safe.

| Operation | Average | Worst |
|---|---|---|
| Add, Search, Remove | O(1) | O(n) |
| Resize | O(n) | O(n) |
| GetAll, FindAll | O(n) | O(n) |

## API endpoints

All endpoints except login and register need the login cookie. Without it they return **401** (no redirect). Admin-only endpoints return **403** for customers.

| Method | Endpoint | Who | What |
|---|---|---|---|
| POST | `/api/auth/login` | anyone | Log in, sets the cookie |
| POST | `/api/auth/register` | anyone | Create a customer account |
| POST | `/api/auth/logout` | logged in | Clear the cookie |
| GET | `/api/auth/me` | logged in | Current user and role |
| GET | `/api/costumes` | logged in | All costumes |
| POST / PUT / DELETE | `/api/costumes`, `/api/costumes/{id}` | admin | Add, edit, delete a costume |
| POST | `/api/costumes/{id}/image` | admin | Upload a PNG photo (max 2 MB) |
| GET | `/api/costumes/{id}/route` | logged in | Shortest storeroom route (Dijkstra) |
| GET / POST | `/api/customers` | admin | List or add customers |
| GET | `/api/dashboard/stats` | admin | Dashboard numbers |
| GET | `/api/rentals/active` | admin | Rentals not yet returned |
| GET | `/api/rentals/receipts` | admin | Every rental with receipt details |
| POST | `/api/rentals` | logged in | New reservation (customers book for themselves) |
| POST | `/api/rentals/{id}/return` | admin | Process a return and late fee |
| GET | `/api/rentals/{id}/calendar` | logged in | `.ics` return reminder |
| GET | `/api/me/rentals` | customer | The customer's own rentals and receipts |
| GET | `/api/me/stats` | customer | The customer's own dashboard numbers |
| POST | `/api/chat` | logged in | Send a message to the Concierge |

**Login example**

```json
POST /api/auth/login
{ "username": "admin", "password": "Admin123!" }
```

A wrong username or password returns 401 with the same message for both, so it doesn't reveal which usernames exist. Roles are `Admin` or `Customer`. Passwords are stored as PBKDF2-SHA256 hashes (100,000 iterations, 16-byte salt) and the hash and salt are never sent back.