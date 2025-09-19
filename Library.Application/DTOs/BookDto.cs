using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Library.Application.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }  
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }

        public List<int> CategoryIds { get; set; } = new List<int>(); 
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>(); 
    }
}
