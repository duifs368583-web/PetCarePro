using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using PetCarePro.Data;

namespace PetCarePro.Components.Pages;

public partial class AddReservation
{
    [Inject]
    public AppDbContext Db { get; set; } = default!;

    [Inject]
    public NavigationManager Nav { get; set; } = default!;

    private Reservation reservation = new()
    {
        StartDate = DateOnly.FromDateTime(DateTime.Today),
        EndDate = DateOnly.FromDateTime(DateTime.Today)
    };

    private List<Pet> pets = [];
    private List<Cage> cages = [];

    protected override async Task OnInitializedAsync()
    {
        pets = await Db.Pets.ToListAsync();
        cages = await Db.Cages.ToListAsync();
    }

    private async Task Save()
    {
        Db.Reservations.Add(reservation);
        await Db.SaveChangesAsync();

        Nav.NavigateTo("/reservations");
    }
}