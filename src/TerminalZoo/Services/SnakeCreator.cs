using TerminalZoo.Models;

namespace TerminalZoo.Services;

public class SnakeCreator : AnimalCreator
{
    public override string Species => "Snake";
    public override Animal CreateAnimal(string name, int age) => new Snake(name, age);
}