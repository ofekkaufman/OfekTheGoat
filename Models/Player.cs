using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OfekTheGoat.Models
{
    internal class Player
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public int Age { get; set; }
        public string Position { get; set; } = "";
        public string Team { get; set; } = "";
        public string Nationality { get; set; } = "";
        public string Rating { get; set; } = "";
        
        public string ImageUrl { get; set; } = "";
        
    }
}
