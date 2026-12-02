using TerminalZoo.Models;

namespace TerminalZoo.Services;

public class LionCreator : AnimalCreator
{
    public override string Species => "Lion";
    public override Animal CreateAnimal(string name, int age) => new Lion(name, age);
}