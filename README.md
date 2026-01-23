# Flashcards Application - Study Sessions Feature

## Overview

This project implements a flashcards application with study session tracking capabilities using Entity Framework Core and SQL Server.

## Features

### Entity Models

#### Stack
Represents a collection of flashcards:
- `Id`: Primary key
- `Name`: Name of the stack (required)
- `CreatedAt`: Timestamp when the stack was created (UTC)
- `StudySessions`: Navigation property to associated study sessions

#### StudySession
Records study session statistics:
- `Id`: Primary key
- `StackId`: Foreign key to Stack (cascade delete enabled)
- `StudiedAt`: Timestamp when the session occurred (UTC)
- `Total`: Total number of cards studied
- `AgainCount`: Number of cards marked as "again" (need more practice)
- `HardCount`: Number of cards marked as "hard"
- `GoodCount`: Number of cards marked as "good"
- `EasyCount`: Number of cards marked as "easy"
- `Score`: Overall session score (0-100)

## Database Configuration

### Cascade Delete
When a `Stack` is deleted, all associated `StudySession` records are automatically deleted (cascade delete).

### UTC Timestamps
All timestamps (`StudiedAt`, `CreatedAt`) are stored and retrieved in UTC.

## Usage

### Recording a Study Session

```csharp
using var context = new FlashcardsDbContext(options);
var studySessionService = new StudySessionService(context);

var session = await studySessionService.RecordStudySessionAsync(
    stackId: 1,
    total: 20,
    againCount: 3,
    hardCount: 5,
    goodCount: 8,
    easyCount: 4,
    score: 78.5m
);
```

### Input Validation

The `RecordStudySessionAsync` method validates all inputs:
- `stackId` must be greater than zero
- All counts must be non-negative
- Sum of counts (again + hard + good + easy) cannot exceed total
- Score must be between 0 and 100

### Insert-Only Design

Study sessions are **insert-only**. The `StudySessionService` provides no methods to update or delete study sessions, ensuring data integrity and preserving historical records.

## Database Setup

### 1. Configure Connection String

Update the connection string in `FlashcardsDbContextFactory.cs` or use dependency injection with configuration:

```csharp
optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=FlashcardsDb;Trusted_Connection=True;");
```

### 2. Apply Migrations

```bash
# From the KelvinTawiah.FlashCards directory
dotnet ef database update
```

This creates the database with:
- `Stacks` table
- `StudySessions` table
- Foreign key relationship with cascade delete

## Testing

### Running Tests

```bash
cd KelvinTawiah.FlashCards.Tests
dotnet test
```

### Test Coverage

The test suite includes:
- ✅ Insert behavior for study sessions
- ✅ Cascade delete when stack is deleted
- ✅ UTC timestamp handling
- ✅ Multiple sessions per stack
- ✅ Input validation (negative values, sum exceeds total, invalid score)
- ✅ Insert-only verification (no update/delete methods)

All 9 tests pass successfully.

## Project Structure

```
KelvinTawiah.FlashCards/
├── Models/
│   ├── Stack.cs
│   └── StudySession.cs
├── Data/
│   ├── FlashcardsDbContext.cs
│   └── FlashcardsDbContextFactory.cs
├── Services/
│   └── StudySessionService.cs
├── Migrations/
│   └── [timestamp]_InitialCreate.cs
└── Program.cs

KelvinTawiah.FlashCards.Tests/
└── StudySessionTests.cs
```

## Security

- ✅ No security vulnerabilities detected (CodeQL analysis)
- ✅ Input validation prevents invalid data
- ✅ Parameterized queries via EF Core prevent SQL injection
- ✅ UTC timestamps prevent timezone-related issues

## Requirements Met

- ✅ `StudySession` entity with all required fields
- ✅ Cascade delete from `Stacks` to `StudySessions`
- ✅ Insert-only recording of study sessions
- ✅ Unit tests verifying behavior
- ✅ EF Core migrations for database schema
