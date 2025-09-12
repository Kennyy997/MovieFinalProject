using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.BusinessLogicLayer.Services.Contracts
{
    public interface IProfanityService
    {
        Task<bool> CheckProfanityAsync(AppUser user, string text);

    }
}
