using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Repositorys;
using DataAccessLayer.Repositorys.Contracts;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataAccessLayer.Repositorys.Contracts;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.DataAccessLayer.Repositorys
{
    public class ContactRepository : EfCoreRepository<Contact>, IContactRepository
    {
        public ContactRepository(AppDbContext dbContext) : base(dbContext)
        {

        }
    }

} 

