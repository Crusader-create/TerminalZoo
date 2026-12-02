using TerminalZoo.Models;

namespace TerminalZoo.Services;

public class PenguinCreator : AnimalCreator
{
    public override string Species => "Penguin";
    public override Animal CreateAnimal(string name, int age) => new Penguin(name, age);
}