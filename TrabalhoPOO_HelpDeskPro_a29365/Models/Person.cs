using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPOO_HelpDeskPro_a29365.Models
{
    public abstract class Person : Entity
    {
        public string? Contact { get; set; }
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; } 


        // this constructor will automatically call
        // the base constructor of Entity
        public Person() { }
    }
}
