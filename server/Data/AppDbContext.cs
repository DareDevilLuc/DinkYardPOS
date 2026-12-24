using server.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace server.Data;

public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int> {
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}


}
