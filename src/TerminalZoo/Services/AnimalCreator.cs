using TerminalZoo.Models;

namespace TerminalZoo.Services;

public abstract class AnimalCreator
{
    public abstract string Species { get; }
    public abstract Animal CreateAnimal(string name, int age);
}