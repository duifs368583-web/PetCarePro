using Microsoft.AspNetCore.Components;
using PetCarePro.Data;

namespace PetCarePro.Components.Pages;

public partial class EditClient
{
    [Inject]
    private AppDbContext Db { get; set; } = default!;

    [Inject]
    private NavigationManager Nav { get; set; } = default!;

    [Parameter]
    public int Id { get; set; }

    protected Client? client;

    protected override async Task OnInitializedAsync()
    {
        client = Id == 0
            ? new Client()
            : await Db.Clients.FindAsync(Id);
    }

    protected async Task Save()
    {
        if (Id == 0)
        {
            Db.Clients.Add(client!);
        }

        await Db.SaveChangesAsync();
        Nav.NavigateTo("/clients");
    }
}