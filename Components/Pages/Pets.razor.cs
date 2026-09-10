using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using PetCarePro.Data;

namespace PetCarePro.Components.Pages;

public partial class Pets : ComponentBase
{
    [Inject]
    private AppDbContext Db { get; set; } = default!;

    protected List<Pet>? pets;

    protected override async Task OnInitializedAsync()
    {
        pets = await Db.Pets
            .Include(p => p.Owner)
            .ToListAsync();
    }
    private async Task Delete(Pet pet)
    {
        Db.Pets.Remove(pet);
        await Db.SaveChangesAsync();
        pets!.Remove(pet);
    }
}