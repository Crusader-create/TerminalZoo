namespace TerminalZoo.Models;

public class Snake : Animal
{
    public Snake(string name, int age) : base(name, age) { }

    public override string Species => "Snake";
    public override string MakeSound() => "Hisss...";
}