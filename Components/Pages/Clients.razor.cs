using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using PetCarePro.Data;

namespace PetCarePro.Components.Pages;

public partial class Clients : ComponentBase
{
    [Inject]
    private AppDbContext Db { get; set; } = default!;

    protected List<Client>? clients;

    protected override async Task OnInitializedAsync()
    {
        clients = await Db.Clients.ToListAsync();
    }
}