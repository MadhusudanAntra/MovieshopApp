using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationCore.Models.Request
{
    public class GenreRequest
    {
        [Required(ErrorMessage ="Genre Name is required")]
        public string Name { get; set; }
    }
}
