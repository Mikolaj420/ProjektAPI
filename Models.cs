using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

public class User : IdentityUser { }

public class Projekt {
    public int Id { get; set; }
    public string Nazwa { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public User? User { get; set; }
    public ICollection<Zadanie> Zadania { get; set; } = new List<Zadanie>();
}

public class Zadanie {
    public int Id { get; set; }
    public string Tytul { get; set; } = string.Empty;
    public int ProjektId { get; set; }
    public Projekt? Projekt { get; set; }
    public string? PrzypisanyUserId { get; set; }
    public User? PrzypisanyUser { get; set; }
}