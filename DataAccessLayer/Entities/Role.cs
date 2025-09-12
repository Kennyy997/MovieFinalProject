using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.DataAccessLayer.Entities
{
    public class Role : BaseEntity
    {
        public required string Name { get;set; }
        public List<AppUser> Users { get; set; } = new List<AppUser>();
    }
}
