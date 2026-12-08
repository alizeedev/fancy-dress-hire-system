# The Grand Atelier — Sprint 3 Review and Retrospective

**Module:** CST2550 — Group Coursework  
**Project:** The Grand Atelier  
**Sprint:** 3 — Core Integration  
**Sprint period:** 1–4 December 2026  
**Team:** Alizée (Scrum Master), Faheem (Secretary), Anju (Developer 1), Preyashi (Developer 2), Sakshee (Tester)  
**Prepared by:** Alizée, Scrum Master

## 1. Sprint goal

The main goal of Sprint 3 was to connect more of the work from the first two sprints and get the core parts of the application working together. We focused on improving HashTable searches, connecting the frontend to real API data, handling rental returns and late fees, and introducing the first version of our AI assistant. We also needed to deal with a few technical problems that appeared during development.

## 2. Work completed during Sprint 3

| Area | What was completed | Evidence |
|---|---|---|
| HashTable improvements | Anju added `GetAll`, `FindAll` and locking for thread safety. Costumes and customers were loaded into shared HashTables when the application started. | [PR #77](https://github.com/alizeedev/fancy-dress-hire-system/pull/77), [PR #78](https://github.com/alizeedev/fancy-dress-hire-system/pull/78) |
| HashTable integration | The team updated the dashboard and rental lookups to use the HashTables. Costume and customer endpoints were also given a fallback to cached data if SQL Server could not be reached. | [PR #81](https://github.com/alizeedev/fancy-dress-hire-system/pull/81), [PR #82](https://github.com/alizeedev/fancy-dress-hire-system/pull/82) |
| Rental returns and late fees | Preyashi added a `LateFeeCalculator` with unit tests and implemented the rental return endpoint using a SQL transaction to update the rental and costume stock together. | [PR #76](https://github.com/alizeedev/fancy-dress-hire-system/pull/76), [PR #79](https://github.com/alizeedev/fancy-dress-hire-system/pull/79) |
| AI assistant foundation | Anju introduced Semantic Kernel, connected the chat service through Groq, and added `POST /api/chat` for basic questions. More tools and the visible chat panel followed after the sprint. | [PR #80](https://github.com/alizeedev/fancy-dress-hire-system/pull/80) |
| Frontend and testing | Sakshee connected more of the frontend to real API responses, improved error messages and added further HashTable tests, including tests for thread safety. | [PR #83](https://github.com/alizeedev/fancy-dress-hire-system/pull/83) |
| Smaller fixes and decisions | The date format was corrected, an unused import was removed, and the team agreed on a more consistent API error format and methods for costume editing and deletion. | [PR #75](https://github.com/alizeedev/fancy-dress-hire-system/pull/75) |

One change to the original design was that we used `GetAll` and `FindAll` instead of separate `SearchByName` and `SearchByCategory` methods. The controllers also work directly with repositories and HashTables, so we did not create a separate service layer for every feature.

## 3. Sprint review

Sprint 3 was an important step because the application started to feel more connected. We were no longer only building individual models and repositories. The HashTable was being used in the API, the frontend could work with more real data, and staff could process rental returns with late fees.

The first AI chat endpoint was also added, which gave us a starting point for the extra assistant features planned for Sprint 4. The team made progress with error handling, so problems could be reported more clearly instead of leaving users with confusing responses.

## 4. Work finished after the sprint ended

| Task | When it was merged | Notes |
|---|---|---|
| AI read-only rental and late-fee tools | 5 December | The agent could begin working with real rental information. [PR #107](https://github.com/alizeedev/fancy-dress-hire-system/pull/107) |
| Storeroom database tables and storage repository | 5 December | This prepared the database for the shortest-path feature in Sprint 4. [PR #109](https://github.com/alizeedev/fancy-dress-hire-system/pull/109) |
| Forgot Password popup | 5 December | The frontend popup was implemented by Sakshee. The backend reset process still needed to be developed. [PR #112](https://github.com/alizeedev/fancy-dress-hire-system/pull/112) |
| AI chat panel | 6 December | The assistant gained a visible interface for users. [PR #116](https://github.com/alizeedev/fancy-dress-hire-system/pull/116) |
| Costume images and fallback | 6 December | Costume images and a fallback were added, although image file sizes still needed attention. [PR #119](https://github.com/alizeedev/fancy-dress-hire-system/pull/119) |


## 5. Sprint retrospective

### What went well

- We made good progress with integration. The HashTable, API and database repositories were now being used together in more parts of the system.
- We improved the rental process by adding late-fee calculations and a transaction for returns.
- Sakshee and Alizee continued improving the frontend and tests while Anju and Preyashi worked on the backend.
- Using GitHub branches and Pull Requests made it easier to see what everyone had worked on and when the changes were merged.
- The team was flexible when the original search methods and service design changed.

### What we could improve

- Some tasks took longer than planned and were only merged after Sprint 3 had ended. 
- Features that depend on other team members' work should be discussed earlier so nobody is left waiting for an endpoint.
- With the 11 December code freeze getting closer, we need to focus on finishing and testing the essential functionality before adding more features.

## 6. Actions for Sprint 4

| Action | Responsible member(s) |
|---|---|
| Complete the storeroom shortest-path feature and the remaining AI agent tools. | Anju |
| Complete costume management, rental creation, calendar support and customer login. | Preyashi |
| Connect the remaining frontend features, test customer access and carry out integration and performance testing. | Sakshee |
| Confirm the progress of the Forgot Password task  | Alizée with Sakshee |
| Update the meeting records, blockers and sprint documentation. | Alizée and Faheem |
| Review Pull Requests promptly and prepare for the code freeze on 11 December. | Entire team |

## 7. Conclusion

Overall, Sprint 3 went well because we connected more of the main system components and added several important features, especially HashTable integration, rental returns, late fees and the first AI chat endpoint. Although some tasks were completed a day or two late, most of the work planned for the sprint was delivered by 6 December.

The next priority is to complete the customer and storeroom features, test the application properly and make sure everything is stable before the code freeze. We also need to keep our project management records as up to date as the code.

**Next sprint:** Sprint 4 — 5–11 December 2026.

## 8. Supporting evidence

- [GitHub repository](https://github.com/alizeedev/fancy-dress-hire-system)
- [GitHub Issues](https://github.com/alizeedev/fancy-dress-hire-system/issues)
- [Merged Pull Requests](https://github.com/alizeedev/fancy-dress-hire-system/pulls?q=is%3Apr+is%3Amerged)
- [Meeting minutes](../docs/meeting-minutes/)
