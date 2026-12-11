using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public class AppUser:IdentityUser
    {
        public int Budget { get; set; } 
        public virtual List<Article> Articles { get; set; }
    }
}
