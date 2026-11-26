using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using PetCarePro.Data;

namespace PetCarePro.Components.Pages;

public partial class OverviewReservation
{
    [Inject]
    public AppDbContext Db { get; set; } = default!;

    protected List<Reservation> Reservations { get; set; } = [];

    protected override async Task OnInitializedAsync()
    {
        Reservations = await Db.Reservations
            .Include(r => r.Pet)
            .Include(r => r.Cage)
            .ToListAsync();
    }
}