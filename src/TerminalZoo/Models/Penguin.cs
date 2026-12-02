namespace TerminalZoo.Models;

public class Penguin : Animal
{
    public Penguin(string name, int age) : base(name, age) { }

    public override string Species => "Penguin";
    public override string MakeSound() => "Squawk!";
}