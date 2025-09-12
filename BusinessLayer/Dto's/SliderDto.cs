using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.BusinessLogicLayer.Dto_s
{
    public class SliderDto
    {
        public required string ImageUrl { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required decimal Rating { get; set; }
        public required int MovieId { get; set; }
        
    }
    public class SliderCreateDto
    {
        public required string ImageUrl { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required decimal Rating { get; set; }

        public required int MovieId { get; set; }

    }
    public class SliderUpdateDto
    {
        public required string ImageUrl { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required decimal Rating { get; set; }

        public required int MovieId { get; set; }
    }
}
