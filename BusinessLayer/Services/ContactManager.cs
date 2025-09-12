using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Academy.BusinessLogicLayer.Services;
using AutoMapper;
using DataAccessLayer.Repositorys.Contracts;
using MovieFinalProject.BusinessLogicLayer.Dto_s;
using MovieFinalProject.BusinessLogicLayer.Services.Contracts;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.DataContext.Entities;
namespace MovieFinalProject.BusinessLogicLayer.Services;

internal class ContactManager : CrudManager<ContactDto, ContactCreateDto, ContactUpdateDto, Contact>, IContactService
{
    public ContactManager(IRepositoryasync<Contact> repository, IMapper mapper) : base(repository, mapper)
    {
    }

}

