# TerminalZoo

A simple terminal-based zoo management application written in C#. Manage
animals, enclosures, and keepers through a text menu in the console.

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
│       ├── UI/
│       └── Data/
└── tests/
```

| Folder | Purpose |
|---|---|
| `src/TerminalZoo/Models` | Data classes (Animal, Enclosure, Keeper) |
| `src/TerminalZoo/Services` | Zoo logic (ZooManager). Plays the "Controller" role |
| `src/TerminalZoo/UI` | Menus and console input/output. Plays the "View" role |
| `src/TerminalZoo/Data` | Saving and loading zoo data |
| `tests/` | Reserved for unit tests (to be added) |

## Running the Project
```
dotnet run --project src/TerminalZoo
```
