using MovieFinalProject.DataContext.Entities;
using MovieFinalProjectBusinessLogicLayer.Dto_s;

namespace MovieFinalProjectBusinessLogicLayer.Services.Contracts
{
   public interface IActorService : ICrudService<ActorDto, ActorCreateDto, ActorUpdateDto, Actor>
    {
    }
}
