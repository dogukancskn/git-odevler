using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskApi.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(80)]
    public string FullName { get; set; }=string.Empty;
}
