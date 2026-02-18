# DB Schema Diagram Notes

## Relationship Summary
- User (1) -> (N) Goals via `Goals.UserId`
- Goal (1) -> (N) GoalEntries via `GoalEntries.GoalId`
- User (1) -> (N) GoalEntries via `GoalEntries.UserId`
- User (1) -> (N) Notes via `Notes.UserId`
- Recommendations are global (no FK)

## Key Constraints
- `Users.Email` is unique.
- `Goals.Importance` is tinyint enum (1 Low, 2 Medium, 3 High).
- `Goals.IsDeleted` supports soft-delete.
- `Notes.ImagePath` stores relative web path (`/uploads/...`).

## SSMS Diagram Screenshot Steps
1. Open SSMS and connect to your SQL Server.
2. Expand database `DenTrackingDb`.
3. Expand `Database Diagrams` and create a new diagram.
4. Add tables: `Users`, `Goals`, `GoalEntries`, `Notes`, `Recommendations`.
5. Arrange tables so FK lines are visible.
6. Take screenshot and include it in your report.

## Exportable SQL Script
- File: `scripts/DenTracking.Schema.sql`
- Run it in SSMS to recreate tables + recommendation seed.

