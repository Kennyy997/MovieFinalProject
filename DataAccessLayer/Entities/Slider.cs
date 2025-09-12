using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.DataAccessLayer.Entities
{
    public class Slider : BaseEntity
    {
        public decimal Rating { get; set; }
        public string? Title { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public List<Genre> Genres { get; set; }=new List<Genre>();
        public string? Description { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
