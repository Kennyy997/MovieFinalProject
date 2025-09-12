using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieFinalProject.BusinessLogicLayer.Dto_s;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProjectBusinessLogicLayer.Dto_s;
using MovieFinalProjectBusinessLogicLayer.Services.Contracts;

namespace MovieFinalProject.BusinessLogicLayer.Services.Contracts
{
    public interface IContactService: ICrudService<ContactDto, ContactCreateDto, ContactUpdateDto, Contact>
    {
    }
}
