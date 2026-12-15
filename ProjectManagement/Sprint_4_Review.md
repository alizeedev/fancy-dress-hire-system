# The Grand Atelier — Sprint 4 Review and Retrospective

**Module:** CST2550 — Group Coursework  
**Project:** The Grand Atelier  
**Sprint:** 4 — Final Integration, Testing and Code Freeze  
**Sprint period:** 5–14 December 2026  
**Team:** Alizée (Scrum Master), Faheem (Secretary), Anju (Developer 1), Preyashi (Developer 2), Sakshee (Tester)  
**Prepared by:** Alizée, Scrum Master  
**Date:** 14 December 2026

## 1. Sprint goal

The main goal of Sprint 4 was to finish the remaining features, connect the frontend and backend properly, and test the application before the code freeze. We focused on completing the customer experience, improving the website, extending the AI Concierge and making sure that the system worked with real database records. We also needed to verify the data structures, user permissions and rental process before moving on to the final report and demonstration.

## 2. Work completed during Sprint 4

| Area | What was completed                                                                                                                                                                                                                                                                                                                       | Evidence |
|---|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|---|
| Database and rental functionality | Preyashi completed costume management endpoints, customer registration, customer-specific rental access and calendar reminders. The team also completed reservation and stock updates and improved consistency between SQL Server and the HashTables.                                                                                    | [PR #111](https://github.com/alizeedev/fancy-dress-hire-system/pull/111), [PR #114](https://github.com/alizeedev/fancy-dress-hire-system/pull/114), [PR #115](https://github.com/alizeedev/fancy-dress-hire-system/pull/115), [PR #127](https://github.com/alizeedev/fancy-dress-hire-system/pull/127), [PR #133](https://github.com/alizeedev/fancy-dress-hire-system/pull/133), [PR #136](https://github.com/alizeedev/fancy-dress-hire-system/pull/136), [Issue #92](https://github.com/alizeedev/fancy-dress-hire-system/issues/92) |
| User roles and customer portal | The system was updated to use Admin and Customer roles. Customers can register, book costumes for themselves and view their own rental information. Administrator functions are protected on the server, not only hidden in the interface.                                                                                               | [PR #121](https://github.com/alizeedev/fancy-dress-hire-system/pull/121), [PR #122](https://github.com/alizeedev/fancy-dress-hire-system/pull/122), [PR #136](https://github.com/alizeedev/fancy-dress-hire-system/pull/136), [PR #139](https://github.com/alizeedev/fancy-dress-hire-system/pull/139) |
| Storeroom navigation | Anju and Preyashi implemented the storeroom graph and shortest-path functionality using Dijkstra's algorithm. Sakshee connected the Locate button to the route endpoint so users can see a costume's storage location and walking distance.                                                                                              | [PR #109](https://github.com/alizeedev/fancy-dress-hire-system/pull/109), [PR #110](https://github.com/alizeedev/fancy-dress-hire-system/pull/110), [PR #120](https://github.com/alizeedev/fancy-dress-hire-system/pull/120), [PR #124](https://github.com/alizeedev/fancy-dress-hire-system/pull/124) |
| Website redesign | Alizee and Sakshee improved the navigation, page layouts, costume cards and styling following lecturer feedback. A parchment background, emerald navigation and gold details gave the website a more consistent appearance.                                                                                                                | [PR #143](https://github.com/alizeedev/fancy-dress-hire-system/pull/143), [PR #144](https://github.com/alizeedev/fancy-dress-hire-system/pull/144), [Issue #160](https://github.com/alizeedev/fancy-dress-hire-system/issues/160) |
| The Atelier | Sakshee and Anju developed a customer-facing page with a personalised styling quiz, costume recommendations, a Surprise Me feature and links to the different collections.                                                                                                                                                               | [PR #150](https://github.com/alizeedev/fancy-dress-hire-system/pull/150), [PR #153](https://github.com/alizeedev/fancy-dress-hire-system/pull/153), [PR #154](https://github.com/alizeedev/fancy-dress-hire-system/pull/154), [Issue #159](https://github.com/alizeedev/fancy-dress-hire-system/issues/159) |
| Catalogue and costume images | The catalogue was expanded from 40 to 106 costumes with new collections, photographs and storage locations. Visual costume selection, search, pagination and image uploads were also added.                                                                                                                                              | [PR #141](https://github.com/alizeedev/fancy-dress-hire-system/pull/141), [PR #147](https://github.com/alizeedev/fancy-dress-hire-system/pull/147), [PR #148](https://github.com/alizeedev/fancy-dress-hire-system/pull/148), [PR #149](https://github.com/alizeedev/fancy-dress-hire-system/pull/149), [PR #156](https://github.com/alizeedev/fancy-dress-hire-system/pull/156) |
| Reservations and receipts | The reservation process was improved with a visual costume picker, availability calendar, printable receipts and a receipt history. Customers can only access their own reservation information, while administrators can access all receipts.                                                                                           | [PR #126](https://github.com/alizeedev/fancy-dress-hire-system/pull/126), [PR #140](https://github.com/alizeedev/fancy-dress-hire-system/pull/140), [PR #145](https://github.com/alizeedev/fancy-dress-hire-system/pull/145), [PR #155](https://github.com/alizeedev/fancy-dress-hire-system/pull/155) |
| AI Concierge | Anju expanded the assistant with rental and late-fee tools, return confirmation, calendar reminders, storeroom routes, role-specific tools and chat memory. Sakshee developed the chat panel and its user controls.                                                                                                                      | [PR #107](https://github.com/alizeedev/fancy-dress-hire-system/pull/107), [PR #113](https://github.com/alizeedev/fancy-dress-hire-system/pull/113), [PR #116](https://github.com/alizeedev/fancy-dress-hire-system/pull/116), [PR #132](https://github.com/alizeedev/fancy-dress-hire-system/pull/132), [PR #146](https://github.com/alizeedev/fancy-dress-hire-system/pull/146), [PR #155](https://github.com/alizeedev/fancy-dress-hire-system/pull/155) |
| Testing and performance | Sakshee completed the HashTable performance comparison and recorded 69 role-based functional and integration test scenarios. Alizée reviewed the testing evidence and added the Scrum Master sign-off.                                                                                                                                   | [PR #158](https://github.com/alizeedev/fancy-dress-hire-system/pull/158), [PR #167](https://github.com/alizeedev/fancy-dress-hire-system/pull/167), [PR #169](https://github.com/alizeedev/fancy-dress-hire-system/pull/169), [Issue #101](https://github.com/alizeedev/fancy-dress-hire-system/issues/101) |
| Final code cleanup and documentation | Unused packages were removed to comply with coursework restrictions. Alizée removed the remaining Entity Framework references and two service dependency files, while keeping Semantic Kernel. The team verified the changes before merging. Anju also updated the README with setup instructions and a description of the final system. | [PR #157](https://github.com/alizeedev/fancy-dress-hire-system/pull/157), [PR #166](https://github.com/alizeedev/fancy-dress-hire-system/pull/166), [PR #170](https://github.com/alizeedev/fancy-dress-hire-system/pull/170) |

## 3. Sprint review

Sprint 4 brought together the work completed during the previous sprints. The application developed from a basic inventory and rental system into a website with separate experiences for administrators and customers. The main costume hire process was completed, including browsing the catalogue, making reservations, processing returns, calculating late fees and viewing receipts.

The custom HashTable remained an important part of the application, and the storeroom route feature gave us another opportunity to apply the algorithms covered in the module. The Concierge also became more useful because it could access real rental information and help users perform specific actions according to their role.

Several additional features were introduced during the sprint, particularly the Atelier styling page, expanded collections, improved costume selection and image uploads. The related work was recorded in seven additional GitHub issues (#159 to #165), all of which were closed by the end of the sprint. These issues document completed work and link back to the development history.

### Testing and quality assurance

| Testing activity | Result at sprint close                                                                                                                                                   | Evidence |
|---|--------------------------------------------------------------------------------------------------------------------------------------------------------------------------|---|
| Automated unit tests | 65 tests passed following verification by Alizee.                                                                                                                        | [PR #158](https://github.com/alizeedev/fancy-dress-hire-system/pull/158), [PR #170](https://github.com/alizeedev/fancy-dress-hire-system/pull/170) and team confirmation on 14 December |
| HashTable performance comparison | The benchmark reported faster HashTable searches than linear array searches at all four tested data sizes.                                                               | [PR #158](https://github.com/alizeedev/fancy-dress-hire-system/pull/158), [Issue #99](https://github.com/alizeedev/fancy-dress-hire-system/issues/99) |
| Role-based functional and integration testing | 69 scenarios passed, with no failed or blocked scenarios recorded. Testing covered the Admin and Customer roles, including restricted access to administrator endpoints. | [Role-based testing evidence](../FancyDressHireSystem/docs/testing/Role_Based_Testing.md), [PR #167](https://github.com/alizeedev/fancy-dress-hire-system/pull/167), [Issue #101](https://github.com/alizeedev/fancy-dress-hire-system/issues/101) |
| Team-wide integration testing | The integration testing and bug triage issue was closed. The team also verified the application following the final dependency cleanup.                                  | [Issue #100](https://github.com/alizeedev/fancy-dress-hire-system/issues/100), [PR #170](https://github.com/alizeedev/fancy-dress-hire-system/pull/170) and team confirmation |

The performance benchmark exceeded its 60-second timeout when Alizée ran it on her Intel MacBook Air. The other 64 tests passed on her computer. The team then verified the remaining test and application functionality on another setup before the cleanup PR was merged. This highlighted the effect that differences between development environments can have on performance tests.

## 4. Work carried forward to Sprint 5

The main development objectives of Sprint 4 were met, and the code freeze issue (#28) was closed. The remaining work concerns the final delivery and supporting evidence.

| Task | Status at the end of Sprint 4 | Evidence |
|---|---|---|
| Finalise the coursework report | In progress. Remaining sections, design evidence, references and page count need to be checked before exporting the PDF. | [Issue #29](https://github.com/alizeedev/fancy-dress-hire-system/issues/29) |
| Complete data structure and performance evidence | The benchmark is complete, but the final report evidence still needs to be reviewed and the issue remains open. | [Issue #103](https://github.com/alizeedev/fancy-dress-hire-system/issues/103) |
| Verify the final README | An updated README has been merged. The installation instructions and database setup still need final verification before closing the issue. | [Issue #55](https://github.com/alizeedev/fancy-dress-hire-system/issues/55), [PR #166](https://github.com/alizeedev/fancy-dress-hire-system/pull/166) |
| Record the MP4 demonstration | To be completed during Sprint 5. | [Issue #30](https://github.com/alizeedev/fancy-dress-hire-system/issues/30) |
| Prepare for the viva and final submission | Final documentation, repository checks and implementation explanations remain to be completed. | [Issue #31](https://github.com/alizeedev/fancy-dress-hire-system/issues/31), [Issue #105](https://github.com/alizeedev/fancy-dress-hire-system/issues/105) |

## 5. Sprint retrospective

### What went well

- We completed the main functionality and managed to integrate the frontend, API, database and custom data structures into a working application.
- The team responded to lecturer feedback and improved the interface while maintaining the original Grand Atelier theme.
- The customer portal and role-based access made the application more complete and gave users a clearer experience depending on their role.
- Testing was more thorough during this sprint. We recorded both automated test results and functional testing evidence, including examples of restricted access.
- Team members helped each other with integration problems and final checks. 
- GitHub pull requests and issues helped us keep track of the work and identify contributions across the team.

### What we could improve

- We introduced several additional features quite late in development. Although they improved the application, this left less time for final documentation and testing. In future projects, we should agree on the essential scope earlier and leave a clearer buffer for additional features.
- Differences between the Windows and macOS development environments caused difficulties with database access and performance testing. We should agree on a shared testing setup earlier. 
- Some development dependencies and configuration files needed to be removed again near the code freeze. Checking package requirements and reviewing project files earlier would reduce unnecessary cleanup towards the deadline.


## 6. Actions for Sprint 5

| Action | Responsible member(s) |
|---|---|
| Finalise the introduction, conclusion, sprint documentation and project management records. | Alizée |
| Complete the data structure analysis, pseudocode, original class diagram evidence and performance results for the report. | Anju, with Preyashi supporting the original design evidence |
| Review the database, authentication and setup documentation against the final implementation. | Preyashi and Anju |
| Review the testing section and ensure the report reflects the latest 65 unit tests and 69 role-based scenarios. | Sakshee |
| Compile the report, check Harvard references, formatting and the seven-page limit, and export the final PDF. | Alizée and Faheem, with contributions from the team |
| Prepare and record the MP4 demonstration within the six-minute limit, explaining the main features and how they were implemented. | Entire team |
| Verify the README, repository contents and submission requirements, and reconcile remaining GitHub issues. | Alizée with the entire team |
| Prepare individual implementation explanations for the viva and complete the final submission by 18 December. | Entire team |

## 7. Conclusion

Overall, Sprint 4 achieved its main goal of completing and integrating the application before the final delivery stage. The team improved the original costume hire system by adding a customer experience, storeroom navigation, a personalised styling page and an AI Concierge with role-specific functionality. Testing evidence also showed that the core classes, algorithms and user workflows were working as expected in the tested environments.

Although there were challenges with the development environments, late additions to the scope and final package cleanup, the team worked together to resolve the main issues before closing the sprint. The priority now is to preserve the completed implementation, finalise the report and supporting documentation, prepare the demonstration and complete the submission.

**Sprint outcome:** Sprint goal achieved

**Next sprint:** Sprint 5 : Final Delivery, 15–18 December 2026.

## 8. Supporting evidence

- [GitHub repository](https://github.com/alizeedev/fancy-dress-hire-system)
- [GitHub Issues](https://github.com/alizeedev/fancy-dress-hire-system/issues)
- [Merged Pull Requests](https://github.com/alizeedev/fancy-dress-hire-system/pulls?q=is%3Apr+is%3Amerged)
- [Code freeze issue #28](https://github.com/alizeedev/fancy-dress-hire-system/issues/28)
- [Role-based testing document](../FancyDressHireSystem/docs/testing/Role_Based_Testing.md)
- [Performance benchmark PR #158](https://github.com/alizeedev/fancy-dress-hire-system/pull/158)
- [README](../README.md)
- [Meeting minutes](../docs/meeting-minutes/)
