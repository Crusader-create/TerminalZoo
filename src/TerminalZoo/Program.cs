using TerminalZoo.Services;
using TerminalZoo.UI;

var creators = new List<AnimalCreator>
{
    new LionCreator(),
    new PenguinCreator(),
    new SnakeCreator()
};

new Menu(creators).Run();