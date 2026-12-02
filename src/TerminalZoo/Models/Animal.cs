namespace TerminalZoo.Models;

public abstract class Animal
{
    public string Name { get; }
    public int Age { get; }
    public abstract string Species { get; }

    protected Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public abstract string MakeSound();

    public override string ToString() => $"{Name} the {Species} (age {Age})";
}