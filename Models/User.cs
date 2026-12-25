using System;
using Microsoft.AspNetCore.Identity;

namespace user_management.Models;

public class User : IdentityUser
{
  public UserStatus Status { get; set; } = UserStatus.Unverified;
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime? CreatedLogin { get; set; }

}
