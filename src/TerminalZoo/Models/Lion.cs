namespace TerminalZoo.Models;

public class Lion : Animal
{
    public Lion(string name, int age) : base(name, age) { }

    public override string Species => "Lion";
    public override string MakeSound() => "Roar!";
}