using user_management.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace user_management.Data;

public class ApplicationDbContext : IdentityDbContext // или ваш класс пользователя
{
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
      : base(options)
  {
  }
  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);
    builder.Entity<User>()
      .HasIndex(u => u.NormalizedEmail)
      .IsUnique()
      .HasDatabaseName("UX_AspNetUsers_NormalizedEmail");
  }
}




