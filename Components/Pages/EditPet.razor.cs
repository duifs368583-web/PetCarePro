using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using PetCarePro.Data;

namespace PetCarePro.Components.Pages;

public partial class EditPet
{
    [Inject]
    private AppDbContext Db { get; set; } = default!;

    [Inject]
    private NavigationManager Nav { get; set; } = default!;

    [Parameter]
    public int Id { get; set; }

    protected Pet? pet;
    protected List<Client> clients = [];
    
    protected override async Task OnInitializedAsync()
    {
        pet = await Db.Pets.FindAsync(Id);
        clients = await Db.Clients.ToListAsync();
    }

    protected async Task Save()
    {
        await Db.SaveChangesAsync();
        Nav.NavigateTo("/pets");
    }
}