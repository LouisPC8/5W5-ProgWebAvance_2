using MonBackgroundService.Models;

namespace MonBackgroundService.DTOs;

public class CompteUsagerDTO
{
    public CompteUsagerDTO(CompteUsager compteUsager)
    {
        Budget = compteUsager.Budget;
        Crevettes = compteUsager.Crevettes;
    }

    public int Budget { get; set; }
    public List<Crevette> Crevettes { get; set; }
}