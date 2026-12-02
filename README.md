# TerminalZoo

A simple terminal-based zoo management application written in C#. Manage
animals, enclosures, and keepers through a text menu in the console.

## Current Features
- Admit animals (Lion, Penguin, Snake)
- List all animals in the zoo
- Feed all animals
- Listen to the zoo (each animal makes its sound)

## Planned Features
- Add, view, edit, and remove animals
- Create enclosures and assign animals to them
- Track basic info (species, age, diet, health status)
- Feed animals and log daily care
- Save and load zoo data (JSON)

## Project Structure
```
TerminalZoo/
├── TerminalZoo.slnx
├── README.md
├── .gitignore
├── src/
│   └── TerminalZoo/
│       ├── TerminalZoo.csproj
│       ├── Program.cs
│       ├── Models/
│       ├── Services/
│       │   └── Creators/
│       ├── UI/
│       └── Data/
└── tests/
```

| Folder | Purpose |
|---|---|
| `src/TerminalZoo/Models` | Data classes (Animal, Lion, Penguin, Snake) |
| `src/TerminalZoo/Services` | Zoo logic (ZooManager) |
| `src/TerminalZoo/Services/Creators` | Animal creators (Factory Method) |
| `src/TerminalZoo/UI` | Menus and console input/output |
| `src/TerminalZoo/Data` | Saving and loading zoo data (planned) |
| `tests/` | Reserved for unit tests (to be added) |

This is a console app, so `UI` stands in for Views and `Services` stands in
for Controllers. Keeping menu code separate from zoo logic keeps the project
organized and easier to test.

## Design Pattern: Factory Method

TerminalZoo uses the Factory Method pattern to create animals. Each species has
its own creator class (`LionCreator`, `PenguinCreator`, `SnakeCreator`) that
extends the abstract `AnimalCreator` and builds its own type of `Animal`.
`ZooManager` picks the right creator for the species the user chooses, so the
rest of the app never creates a specific animal directly.

This keeps species-specific creation in one place and makes the zoo easy to
extend. Adding a new species only needs a new animal class and a new creator.

Pattern files:
- `Models/Animal.cs` (product)
- `Services/Creators/AnimalCreator.cs` (creator)
- `Services/Creators/*Creator.cs` (concrete creators)
- `Services/ZooManager.cs` (client)

## Running the Project
```
dotnet run --project src/TerminalZoo
```
