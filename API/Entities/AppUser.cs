
using Microsoft.AspNetCore.Identity;

namespace API.Entities;


public class AppUser : IdentityUser<int>
{
  public required string UserType { get; set; }
  public DateOnly DateOfBirth { get; set; }
  public required string KnownAs { get; set; }
  public DateTime Created { get; set; } = DateTime.UtcNow;
  public DateTime LastActive { get; set; } = DateTime.UtcNow;
  public required string Gender { get; set; }
  public string? Introduction { get; set; }
  public required string City { get; set; }
  public required string Country { get; set; }
  public List<Photo> Photos { get; set; } = [];
  public List<Message> MessagesSent { get; set; } = [];
  public List<Message> MessagesReceived { get; set; } = [];
    public ICollection<AppUserRole> UserRoles { get; set; } = [];
  public string? BusinessName { get; set; }
  public string? BusinessDescription { get; set; }
  public string? Website { get; set; }
  public List<FavoriteCosmeticProduct> FavoriteCosmeticProducts { get; set; } = [];
    public List<FavoriteIngredient> FavoriteIngredients { get; set; } = [];

}
