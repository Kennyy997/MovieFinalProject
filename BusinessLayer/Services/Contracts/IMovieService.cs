using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieFinalProjectBusinessLogicLayer.Dto_s;

namespace MovieFinalProjectBusinessLogicLayer.Services.Contracts
{
    public interface IMovieService: ICrudService<MovieDto, MovieCreateDto, MovieUpdateDto, Movie>
    {


    }
}
