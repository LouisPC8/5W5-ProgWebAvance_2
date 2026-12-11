using MonBackgroundService.Models;

namespace MonBackgroundService.Services;

public class CrevetteService
{
    private readonly Random _random = new((int)DateTime.Now.Ticks);
    
    public Crevette CreateCrevette()
    {
        var randomLetter1 = (char)_random.Next('A', 'Z' + 1);
        var randomLetter2 = (char)_random.Next('A', 'Z' + 1);
        var randomNumberBetween100And999 = _random.Next(100, 1000);
        var randomImageIndex = _random.Next(0, 4);

        var crevette = new Crevette
        {
            Nom = $"{randomLetter1}{randomLetter2}{randomNumberBetween100And999}",
            IndexImage = randomImageIndex
        };

        return crevette;
    }

}