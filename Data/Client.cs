using System.ComponentModel.DataAnnotations;

namespace PetCarePro.Data;

public class Client
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Address { get; set; } = "";

    public string Zipcode { get; set; } = "";

    public string City { get; set; } = "";

    public List<Pet> Pets { get; set; } = [];
}