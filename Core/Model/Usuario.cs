using System;
using Microsoft.AspNetCore.Identity;

namespace Core.Model
{
    public class Usuario : IdentityUser
    {
        public string Nombre { get; set; } = string.Empty;
    }
}
