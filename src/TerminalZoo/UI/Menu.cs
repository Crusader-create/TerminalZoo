using TerminalZoo.Models;
using TerminalZoo.Services;

namespace TerminalZoo.UI;

public class Menu
{
    private readonly IReadOnlyList<AnimalCreator> _creators;
    private readonly List<Animal> _animals = new();

    public Menu(IReadOnlyList<AnimalCreator> creators)
    {
        _creators = creators;
    }

    public void Run()
    {
        Console.WriteLine("=== Welcome to TerminalZoo ===");

        var running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1. Admit an animal");
            Console.WriteLine("2. List animals");
            Console.WriteLine("3. Listen to the zoo");
            Console.WriteLine("0. Exit");
            Console.Write("> ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": AdmitAnimal(); break;
                case "2": ListAnimals(); break;
                case "3": ListenToZoo(); break;
                case "0": running = false; break;
                default: Console.WriteLine("Please choose one of the menu options."); break;
            }
        }
    }

    private void AdmitAnimal()
    {
        Console.WriteLine("Which species?");
        for (var i = 0; i < _creators.Count; i++)
            Console.WriteLine($"  {i + 1}. {_creators[i].Species}");
        Console.Write("> ");

        if (!int.TryParse(Console.ReadLine(), out var choice) || choice < 1 || choice > _creators.Count)
        {
            Console.WriteLine("That isn't a valid species.");
            return;
        }

        Console.Write("Name: ");
        var name = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("An animal needs a name.");
            return;
        }

        Console.Write("Age: ");
        if (!int.TryParse(Console.ReadLine(), out var age) || age < 0)
        {
            Console.WriteLine("Age must be a whole number, 0 or higher.");
            return;
        }

        var animal = _creators[choice - 1].CreateAnimal(name, age);
        _animals.Add(animal);
        Console.WriteLine($"Welcome to the zoo, {animal.Name}!");
    }

    private void ListAnimals()
    {
        if (_animals.Count == 0)
        {
            Console.WriteLine("The zoo is empty.");
            return;
        }

        foreach (var animal in _animals)
            Console.WriteLine(animal);
    }

    private void ListenToZoo()
    {
        if (_animals.Count == 0)
        {
            Console.WriteLine("It's very quiet. The zoo is empty.");
            return;
        }

        foreach (var animal in _animals)
            Console.WriteLine($"{animal.Name}: {animal.MakeSound()}");
    }
}