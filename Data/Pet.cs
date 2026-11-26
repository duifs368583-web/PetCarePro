using System.ComponentModel.DataAnnotations;
namespace PetCarePro.Data;

public class Pet
{
    // Voor Entity Framework
    public Pet()
    {
    }

    // Constructor voor eigen gebruik
    public Pet(string name, Client owner)
    {
        Name = name;
        Owner = owner;
        ClientId = owner.Id;
    }
    
    public Pet(bool empty)
    {
    }
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = "";

    // Foreign key
    public int ClientId { get; set; }

    // Navigation property
    public Client Owner { get; set; } = null!;
}