using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieFinalProject.DataContext.Entities;
using MovieFinalProjectBusinessLogicLayer.Dto_s;

namespace MovieFinalProjectBusinessLogicLayer.Services.Contracts
{
    public interface IQualityService : ICrudService<QualityDto, QualityCreateDto, QualityUpdateDto, Quality>
    {


    }
}
