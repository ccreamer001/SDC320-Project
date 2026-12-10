# SDC320-Project
# Project Name: StopPoint

## Project Description
StopPoint is an object-oriented C# console application designed to help RV travelers and tow-rig drivers plan trips, calculate fuel estimates, validate bridge and canopy height clearances, and manage itineraries locally using SQLite (`stoppoint.db`). Users interact through a terminal menu to create trips, add and update waypoints, inspect clearance warnings, and delete trips with cascading waypoint cleanup.

## Walkthrough Video
- **Demo & Code Walkthrough (~5 min):** [Watch StopPoint Walkthrough on YouTube](https://www.youtube.com/watch?v=YOUR_VIDEO_ID)

## Requirements Mapping (Design -> Implementation)
- **Terminal I/O (`SDC320.P.03`):** Interactive console menus, prompts, tabular/formatted trip and waypoint displays, clearance alerts, and CRUD confirmation messages in `Program.cs`.
- **OOP Class Hierarchy & Types (`SDC320.P.04`):**
  - **Interface:** `IRouteCalculable` (`CalculateFuelNeeded`, `ValidateClearance`).
  - **Abstract Base Class:** `Vehicle` implementing `IRouteCalculable` with constructors, virtual/abstract members (`GetSummary()`), and `ToString()`.
  - **Polymorphism & Inheritance:** `Motorhome` and `TowRig` inherit from `Vehicle` and override `GetSummary()` and `ToString()`.
  - **Composition:** `Trip` encapsulates an assigned `Vehicle` (`has-a`) and a collection of `Waypoint` objects (`List<Waypoint>`).
- **Access Specifiers (`SDC320.P.05`):** Uses `public`, `private`, `protected`, and `internal` across classes, fields (such as `_connectionString` in `DatabaseHelper`), and properties.
- **SQLite CRUD (`SDC320.P.06`):** `DatabaseHelper` initializes `Vehicles`, `Trips`, and `Waypoints` tables with foreign keys (`ON DELETE CASCADE`) and executes Create, Read, Update, and Delete queries.

## Project Tasks
- **Task 1: Define project scope and proposal**
  - Scope RV trip planning, fuel estimation, and height clearance validation
  - Outline terminal outputs and local SQLite data storage
- **Task 2: Design OOP classes and database schema**
  - Model `IRouteCalculable`, `Vehicle`, `Motorhome`, `TowRig`, `Waypoint`, `Trip`, and `DatabaseHelper`
  - Define relational SQLite tables (`Vehicles`, `Trips`, `Waypoints`) and relationships
- **Task 3: Implement core C# classes (`Phase #1`)**
  - Build abstract/concrete classes, interface contract, composition, and overrides
  - Implement console menu workflows and verify compilation
- **Task 4: Implement SQLite persistence (`Phase #2`)**
  - Add `Microsoft.Data.Sqlite` and implement `DatabaseHelper` CRUD methods
  - Wire `Program.cs` to persist and reload vehicles, trips, and waypoints in `stoppoint.db`
- **Task 5: Finalize documentation, video, and release (`Phase #3`)**
  - Record a ~5-minute code and feature walkthrough on YouTube
  - Complete `README.md` with the Project Summary and tag the final release in GitHub

## Project Skills Learned
- Object-oriented programming in C# (interfaces, abstract classes, inheritance, polymorphism, composition, constructors, and access specifiers)
- Relational database design and CRUD operations with SQLite and `Microsoft.Data.Sqlite`
- Terminal-based application design and input handling
- Git branching, tagging (`Phase #1`, `Phase #2`, `Phase #3`), and GitHub repository organization
- Technical documentation and live software demonstration

## Language Used
- **C# (.NET Console Application):** Core domain modeling, route/clearance logic, console UI, and SQLite data access
- **SQL (SQLite):** Relational table definitions, foreign key constraints, and parameterized CRUD statements

## Development Process Used
- **Iterative Milestone Development:** Built across five structured weekly phases—proposal, design, class implementation (`Phase #1`), database integration (`Phase #2`), and final release/summary (`Phase #3`).

## Project Summary
StopPoint solves a practical routing problem for RV and tow-rig travel by combining route distance and fuel estimation with height-clearance checks and persistent SQLite storage in a clean C# console app. Structuring the domain around `IRouteCalculable`, `Vehicle`, `Motorhome`, `TowRig`, `Waypoint`, and `Trip` kept business logic modular while `DatabaseHelper` isolated SQLite queries and foreign-key cascades. Moving from in-memory console testing to SQLite persistence reinforced clean separation of concerns, parameterized SQL safety, and clear technical communication through code comments, documentation, and a 5-minute walkthrough.

## Link to Project
[StopPoint Repository]((https://github.com/ccreamer001/SDC320-Project)# Project Name: StopPoint

## Project Description
StopPoint is an object-oriented C# console application designed to help RV travelers and tow-rig drivers plan trips, calculate fuel estimates, validate bridge and canopy height clearances, and manage itineraries locally using SQLite (`stoppoint.db`). Users interact through a terminal menu to create trips, add and update waypoints, inspect clearance warnings, and delete trips with cascading waypoint cleanup.

## Walkthrough Video
- **Demo & Code Walkthrough (~5 min):** [Watch StopPoint Walkthrough on YouTube](https://www.youtube.com/watch?v=YOUR_VIDEO_ID)

## Requirements Mapping (Design -> Implementation)
- **Terminal I/O (`SDC320.P.03`):** Interactive console menus, prompts, tabular/formatted trip and waypoint displays, clearance alerts, and CRUD confirmation messages in `Program.cs`.
- **OOP Class Hierarchy & Types (`SDC320.P.04`):**
  - **Interface:** `IRouteCalculable` (`CalculateFuelNeeded`, `ValidateClearance`).
  - **Abstract Base Class:** `Vehicle` implementing `IRouteCalculable` with constructors, virtual/abstract members (`GetSummary()`), and `ToString()`.
  - **Polymorphism & Inheritance:** `Motorhome` and `TowRig` inherit from `Vehicle` and override `GetSummary()` and `ToString()`.
  - **Composition:** `Trip` encapsulates an assigned `Vehicle` (`has-a`) and a collection of `Waypoint` objects (`List<Waypoint>`).
- **Access Specifiers (`SDC320.P.05`):** Uses `public`, `private`, `protected`, and `internal` across classes, fields (such as `_connectionString` in `DatabaseHelper`), and properties.
- **SQLite CRUD (`SDC320.P.06`):** `DatabaseHelper` initializes `Vehicles`, `Trips`, and `Waypoints` tables with foreign keys (`ON DELETE CASCADE`) and executes Create, Read, Update, and Delete queries.

## Project Tasks
- **Task 1: Define project scope and proposal**
  - Scope RV trip planning, fuel estimation, and height clearance validation
  - Outline terminal outputs and local SQLite data storage
- **Task 2: Design OOP classes and database schema**
  - Model `IRouteCalculable`, `Vehicle`, `Motorhome`, `TowRig`, `Waypoint`, `Trip`, and `DatabaseHelper`
  - Define relational SQLite tables (`Vehicles`, `Trips`, `Waypoints`) and relationships
- **Task 3: Implement core C# classes (`Phase #1`)**
  - Build abstract/concrete classes, interface contract, composition, and overrides
  - Implement console menu workflows and verify compilation
- **Task 4: Implement SQLite persistence (`Phase #2`)**
  - Add `Microsoft.Data.Sqlite` and implement `DatabaseHelper` CRUD methods
  - Wire `Program.cs` to persist and reload vehicles, trips, and waypoints in `stoppoint.db`
- **Task 5: Finalize documentation, video, and release (`Phase #3`)**
  - Record a ~5-minute code and feature walkthrough on YouTube
  - Complete `README.md` with the Project Summary and tag the final release in GitHub

## Project Skills Learned
- Object-oriented programming in C# (interfaces, abstract classes, inheritance, polymorphism, composition, constructors, and access specifiers)
- Relational database design and CRUD operations with SQLite and `Microsoft.Data.Sqlite`
- Terminal-based application design and input handling
- Git branching, tagging (`Phase #1`, `Phase #2`, `Phase #3`), and GitHub repository organization
- Technical documentation and live software demonstration

## Language Used
- **C# (.NET Console Application):** Core domain modeling, route/clearance logic, console UI, and SQLite data access
- **SQL (SQLite):** Relational table definitions, foreign key constraints, and parameterized CRUD statements

## Development Process Used
- **Iterative Milestone Development:** Built across five structured weekly phases—proposal, design, class implementation (`Phase #1`), database integration (`Phase #2`), and final release/summary (`Phase #3`).

## Project Summary
StopPoint solves a practical routing problem for RV and tow-rig travel by combining route distance and fuel estimation with height-clearance checks and persistent SQLite storage in a clean C# console app. Structuring the domain around `IRouteCalculable`, `Vehicle`, `Motorhome`, `TowRig`, `Waypoint`, and `Trip` kept business logic modular while `DatabaseHelper` isolated SQLite queries and foreign-key cascades. Moving from in-memory console testing to SQLite persistence reinforced clean separation of concerns, parameterized SQL safety, and clear technical communication through code comments, documentation, and a 5-minute walkthrough.

## Link to Project
[StopPoint Repository](https://github.com/ccreamer001/SDC320-Project)
