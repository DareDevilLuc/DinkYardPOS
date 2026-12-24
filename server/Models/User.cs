using Microsoft.AspNetCore.Identity;
namespace server.Models;

public class User : IdentityUser<int> {
  public required string Name { get; set; }

}

