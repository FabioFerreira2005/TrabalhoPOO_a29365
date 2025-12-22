using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPOO_HelpDeskPro_a29365.Models
{
    public abstract class Entity
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }

        //  This shall be the base constructor for all entities
        //  to ensure a unique Id is assigned
        public Entity()
        {
            Id = Guid.NewGuid();
        }
    }
}
