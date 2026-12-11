using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using MonBackgroundService.Data;
using MonBackgroundService.DTOs;
using MonBackgroundService.Models;
using MonBackgroundService.Services;

namespace MonBackgroundService.Hubs;

[Authorize]
public class EnchereHub : Hub
{
    private EnchereBackgroundService _enchereBackgroundService;
    private CrevetteBackgroundServiceContext _backgroundServiceContext;
    private UserManager<IdentityUser> _userManager;

    public EnchereHub(EnchereBackgroundService matchBackgroundService, CrevetteBackgroundServiceContext backgroundServiceContext, UserManager<IdentityUser> userManager)
    {
        _enchereBackgroundService = matchBackgroundService;
        _backgroundServiceContext = backgroundServiceContext;
        _userManager = userManager;
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();

        var compteUsager = _backgroundServiceContext.CompteUsagers.Where(c => c.UserId == Context.UserIdentifier!).Single();

        await Clients.Caller.SendAsync("CompteUsager", new CompteUsagerDTO(compteUsager));
        await Clients.Caller.SendAsync("CrevetteAVendre", _enchereBackgroundService.CrevetteAVendre);
        await Clients.Caller.SendAsync("Enchere", _enchereBackgroundService.AcheteurUserName, _enchereBackgroundService.MontantEnchere);
    }

    public async Task MonterEncheres()
    {
        var montantCourrant = _enchereBackgroundService.MontantEnchere;

        var compteUsager = _backgroundServiceContext.CompteUsagers.Where(c => c.UserId == Context.UserIdentifier!).Single();
        var user = await _userManager.GetUserAsync(Context.User!);

        if (montantCourrant >= compteUsager.Budget)
            throw new Exception("Vous n'avez pas assez d'argent pour monter les enchères !");

        if(user == null)
            throw new Exception("Utilisateur introuvable !");

        await _enchereBackgroundService.MonterEncheres(Context.UserIdentifier!, user.UserName!,Context.ConnectionId);
    }
    
}