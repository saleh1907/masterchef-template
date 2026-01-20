using Microsoft.AspNetCore.Identity;

namespace MasterChefSaleh.Models;

public class AppUser:IdentityUser
{
    public string FullName { get; set; }=string.Empty;
}
