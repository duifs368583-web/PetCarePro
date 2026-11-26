using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using PetCarePro.Data;

namespace PetCarePro.Components.Pages;

public partial class AddPet
{
    [Inject]
    private AppDbContext Db { get; set; } = default!;

    [Inject]
    private NavigationManager Nav { get; set; } = default!;

    private Pet pet = new();

    private List<Client> owners = [];

    protected override async Task OnInitializedAsync()
    {
        owners = await Db.Clients.ToListAsync();
    }

    private async Task Save()
    {
        var owner = await Db.Clients.FindAsync(pet.ClientId);

        if (owner == null)
            return;

        pet.Owner = owner;

        Db.Pets.Add(pet);
        await Db.SaveChangesAsync();

        Nav.NavigateTo("/pets");
    }
}