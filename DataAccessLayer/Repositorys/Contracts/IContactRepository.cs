using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Repositorys.Contracts;
using MovieFinalProject.DataAccessLayer.Entities;

namespace MovieFinalProject.DataAccessLayer.Repositorys.Contracts
{
    public interface IContactRepository : IRepositoryasync<Contact>
    {
    }
}
