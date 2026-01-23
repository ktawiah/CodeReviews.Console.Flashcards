# Flashcards Console Application

A console-based flashcard application for studying and memorizing information using the spaced repetition technique.

## Features

### Main Menu
- View all stacks with flashcard counts
- Create new stacks
- Delete existing stacks
- Study all stacks at once
- Navigate to individual stack management

### Stack Management
- View all flashcards in a stack (with DisplayId starting at 1, no gaps)
- Add new flashcards to the stack
- Edit existing flashcards
- Delete flashcards
- Study the current stack

### Study Mode
- Present flashcard front
- Reveal back on user action
- Rate difficulty: Again (1), Hard (2), Good (3), Easy (4)
- Update flashcard familiarity and review count
- Record study session with statistics
- Calculate and display performance score

### Data Persistence
- SQL Server LocalDB support for production
- In-memory database option for testing
- Entity Framework Core with migrations
- Cascade delete for related entities

## Technologies

- .NET 10.0
- Entity Framework Core 10.0.2
- SQL Server / In-Memory Database
- Console UI

## Project Structure

```
KelvinTawiah.FlashCards/
├── Entities/
│   ├── Stack.cs
│   ├── Flashcard.cs
│   └── StudySession.cs
├── DTOs/
│   ├── StackDto.cs
│   ├── FlashcardDto.cs
│   └── StudySessionDto.cs
├── Data/
│   ├── FlashcardsDbContext.cs
│   └── FlashcardsDbContextFactory.cs
├── Services/
│   └── MappingService.cs
├── UI/
│   ├── MainMenu.cs
│   ├── StackMenu.cs
│   └── StudySessionManager.cs
├── Migrations/
└── Program.cs
```

## Database Schema

### Stack
- Id (int, primary key)
- Name (string, required)
- CreatedAt (DateTime)
- UpdatedAt (DateTime)

### Flashcard
- Id (int, primary key)
- StackId (int, foreign key)
- Front (string, required)
- Back (string, required)
- Tag (string, optional)
- Familiarity (int, default 0)
- CreatedAt (DateTime)
- UpdatedAt (DateTime)
- ReviewedAt (DateTime, nullable)
- ReviewCount (int, default 0)

### StudySession
- Id (int, primary key)
- StackId (int, foreign key)
- StudiedAt (DateTime)
- Total (int)
- AgainCount (int)
- HardCount (int)
- GoodCount (int)
- EasyCount (int)
- Score (double)

## Setup and Running

### Prerequisites
- .NET 10.0 SDK
- SQL Server LocalDB (for production) or use in-memory mode for testing

### Database Setup

1. Install dotnet-ef tool (if not already installed):
```bash
dotnet tool install --global dotnet-ef
```

2. Update the database:
```bash
cd KelvinTawiah.FlashCards
dotnet ef database update
```

### Running the Application

```bash
cd KelvinTawiah.FlashCards
dotnet run
```

### Testing with In-Memory Database

To run with an in-memory database (useful for testing without SQL Server):

1. Update `appsettings.json`:
```json
{
  "UseInMemoryDatabase": true
}
```

2. Run the application:
```bash
dotnet run
```

## Usage

### Creating a Stack
1. From the main menu, select `C` to create a new stack
2. Enter the stack name
3. Press any key to return to the main menu

### Adding Flashcards
1. From the main menu, select the stack number
2. Select `A` to add a flashcard
3. Enter the front text (question)
4. Enter the back text (answer)
5. Optionally enter a tag for categorization

### Studying
1. From the main menu, select a stack number or `S` for all stacks
2. Select `S` to study
3. Read the front of each card
4. Press any key to reveal the back
5. Rate your knowledge:
   - `1` - Again (didn't know)
   - `2` - Hard (struggled)
   - `3` - Good (knew it)
   - `4` - Easy (very easy)
6. Review your session statistics at the end

### Viewing Flashcard Details
1. Navigate to a stack menu
2. Select `V` to view flashcard details
3. Enter the flashcard DisplayId (numbered 1, 2, 3, etc.)

### Editing Flashcards
1. Navigate to a stack menu
2. Select `E` to edit
3. Enter the flashcard DisplayId
4. Update the fields (press Enter to keep existing value)

### Deleting Flashcards
1. Navigate to a stack menu
2. Select `D` to delete
3. Enter the flashcard DisplayId
4. Confirm deletion

## Key Features

### DisplayId Mapping
Flashcards are displayed using a `FlashcardDto` with a `DisplayId` that:
- Starts at 1
- Has no gaps (even if underlying database IDs have gaps)
- Is recalculated each time the stack is viewed

### Study Session Recording
After each study session, a `StudySession` record is created with:
- Total cards studied
- Count for each difficulty rating
- Calculated score (0-100%)
  - Easy: 100% weight
  - Good: 75% weight
  - Hard: 40% weight
  - Again: 0% weight

### Familiarity Tracking
Each flashcard tracks its familiarity level:
- Decreases by 1 for "Again" responses
- Stays same for "Hard" responses
- Increases by 1 for "Good" responses
- Increases by 2 for "Easy" responses

### No Study Session Editing
Study sessions are **read-only** through the UI. They serve as a historical record and cannot be edited or deleted via the application interface.

## Configuration

Edit `appsettings.json` to configure:
- Connection string for SQL Server
- In-memory database mode (true/false)

Example:
```json
{
  "ConnectionStrings": {
    "FlashcardsDb": "Server=(localdb)\\mssqllocaldb;Database=FlashcardsDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "UseInMemoryDatabase": false
}
```

## License

This is a code review project for learning purposes.
