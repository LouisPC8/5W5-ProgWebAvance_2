using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MonBackgroundService.Data;
using MonBackgroundService.Hubs;
using MonBackgroundService.Models;

namespace MonBackgroundService.Services;

public class EnchereBackgroundService : BackgroundService
{
    public const int DELAY = 20 * 1000;

    private IHubContext<EnchereHub> _hubContext;
    private IServiceScopeFactory _scopeFactory;

    public Crevette? CrevetteAVendre { get; internal set; }

    public int MontantEnchere { get; internal set; }
    public string? AcheteurUserId { get; internal set; } = null;
    public string? AcheteurUserName { get; internal set; } = null;
    public string? AcheteurConnectionId { get; internal set; } = null;

    private CrevetteService _crevetteService;

    public EnchereBackgroundService(IHubContext<EnchereHub> mathQuestionHub, CrevetteService crevetteService, IServiceScopeFactory factory)
    {
        _hubContext = mathQuestionHub;
        _crevetteService = crevetteService;
        _scopeFactory = factory;
    }

    public async Task MonterEncheres(string userId, string userName,string connectionId)
    {
        if (CrevetteAVendre == null)
            return;

        MontantEnchere++;
        AcheteurUserId = userId;
        AcheteurUserName = userName;
        AcheteurConnectionId = connectionId;

        // TODO: Notifier les clients qu'un user a fait monter les enchères avec le montant et le userName du user qui a fait monter les enchères

        await _hubContext.Clients.All.SendAsync("Enchere", AcheteurUserName, MontantEnchere);
    }

    private async Task TerminerEnchere()
    {
        if(AcheteurUserId == null || CrevetteAVendre == null)
            throw new Exception("On a un gros problème!");

        // TODO: Faire payer l'acheteur et lui ajouter la crevette achetée
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CrevetteBackgroundServiceContext>();
        CompteUsager? user = await context.CompteUsagers.Where(c => c.UserId == AcheteurUserId).FirstOrDefaultAsync();
        user?.Budget -= MontantEnchere;
        user?.Crevettes.Add(CrevetteAVendre);
        await context.SaveChangesAsync();

        // TODO: Mettre à jour les crevettes et le budget de l'acheteur sur le client ("CompteUsager")
        await _hubContext.Clients.Client(AcheteurConnectionId).SendAsync("CompteUsager", user);
        // TODO: Notifier les clients que l'enchère est terminée (Les clients écoutent déjà le message "EnchereTerminee")
        await _hubContext.Clients.All.SendAsync("EnchereTerminee", CrevetteAVendre, AcheteurUserName, MontantEnchere);
        AcheteurUserName = null;
        MontantEnchere = 0;
    }

    private async Task Update(CancellationToken stoppingToken)
    {
        if (MontantEnchere > 0)
        {
            await TerminerEnchere();
        }

        await NewCrevetteAVendre();
    }

    private async Task NewCrevetteAVendre()
    {
        CrevetteAVendre = _crevetteService.CreateCrevette();
        MontantEnchere = 0;

        await _hubContext.Clients.All.SendAsync("CrevetteAVendre", CrevetteAVendre);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Update(stoppingToken);
            await Task.Delay(DELAY, stoppingToken);
        }
    }
}