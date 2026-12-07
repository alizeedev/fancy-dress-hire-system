# The Grand Atelier — Sprint 2 Review and Retrospective

**Module:** CST2550 — Group Coursework  
**Project:** The Grand Atelier  
**Sprint:** 2 — Core Development  
**Sprint Period:** 25–30 November 2026  
**Team Members:** Alizée, Faheem, Anju, Preyashi and Sakshee  
**Prepared by:** Alizée, Scrum Master

## 1. Sprint Goal

The main goal of Sprint 2 was to build the core functionality that the rest of the application depends on. We focused on implementing our own HashTable, connecting the project to SQL Server through repositories, adding useful API endpoints and expanding the unit tests. We also wanted to keep the work organised on GitHub so that the different parts could be combined without too many conflicts.

## 2. Work Completed During Sprint 2

| Area | Progress |
|---|---|
| Custom HashTable | Anju implemented HashNode and the main HashTable methods, including Add, Search, Remove and Resize. |
| Database repositories | Preyashi developed asynchronous repositories for costumes, customers and rentals, allowing the application to communicate with SQL Server. |
| Costume and dashboard APIs | Anju added endpoints for retrieving costumes and displaying dashboard information, including recent rentals. |
| Rental and customer APIs | The team added an endpoint for viewing active rentals and endpoints for retrieving and creating customers. |
| Unit testing | Sakshee added HashTable tests covering basic operations, missing keys, duplicate keys, resizing and collisions. |
| Error handling | Additional error handling was implemented to return clearer responses when API or database operations fail. |
| Project management | The project management folder was added to GitHub, and the sprint organisation was updated following the lecturer's recommendation to use five sprints. |

## 3. Sprint Review

Overall, Sprint 2 made a big difference because we moved beyond the initial setup and started putting the main parts of the system together.

The HashTable was particularly important because it is one of the main coursework requirements. Other features depend on being able to store and search records correctly.

The database repositories also gave us a way to work with real data, while the new API endpoints allowed the frontend and backend to be connected gradually.

Sakshee's HashTable tests helped us check situations such as collisions and resizing, not just whether adding and searching worked in simple cases.

Although good progress was made, the complete application was not fully integrated by the end of Sprint 2. Some functions still needed additional development and testing, so they were carried into the following sprints.

## 4. Outstanding Tasks

| Task | Follow-up |
|---|---|
| Additional HashTable search operations | Anju to complete the remaining search functions and API integration. |
| Rental creation and returns | Preyashi to complete the full rental workflow and stock updates. |
| Frontend integration | Sakshee to connect the remaining frontend features to the live API. |
| Integration testing | The team to test how the frontend, backend and database work together. |
| Scrum documentation | Alizée and Faheem to continue updating the GitHub board and meeting records. |

## 5. Sprint Retrospective

### What Went Well

- We made good progress with the main technical parts of the project.
- GitHub branches and Pull Requests helped us combine work from different team members.
- Unit testing improved with the addition of HashTable tests.
- The team adapted its project planning after the lecturer suggested using five sprints.

### What Could Be Improved

- Some GitHub Issues contained several features, which made it difficult to track exactly what had been completed.
- More integration testing is needed before features are considered fully finished.
- We need to record blockers and testing results more consistently.
- With the deadline approaching, we need to prioritise the main requirements before adding extra functionality.

## 6. Actions for Sprint 3

| Action | Responsible Member |
|---|---|
| Complete remaining HashTable search functions and API integration | Anju |
| Continue rental and database integration | Preyashi |
| Test the real API and connect the remaining frontend functions | Sakshee |
| Add the Forgot Password option to the login page | Alizée |
| Keep sprint tasks, meeting minutes and project management records updated | Alizée and Faheem |
| Report blockers early and review Pull Requests before merging | Entire team |

## 7. Conclusion

Sprint 2 was productive because we completed most of the technical foundation needed for the next stage. Our custom HashTable, SQL repositories, new API endpoints and additional unit tests were important steps towards developing a working costume hire system.

There is still integration and rental functionality to complete, so these tasks will continue in the following sprints. Our main focus going forward is to connect the different parts of the application, test them properly and make sure the system works with real database data.

**Next Sprint:** Sprint 3 — 1–4 December 2026.