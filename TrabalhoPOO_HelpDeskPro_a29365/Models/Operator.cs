using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPOO_HelpDeskPro_a29365.Models
{
    public class Operator : Person
    {
        public string? Specialty { get; set; }
        public bool Available { get; set; }
        public bool IsAdmin { get; set; } = false;
        public List<Assistance> AssignedAssistances { get; set; } = new List<Assistance>();

        public Operator()
        {
            Available = true; // Default value
        }

        public void AssignAssistance(Assistance assistance)
        {
            AssignedAssistances.Add(assistance);
            assistance.OperatorId = Id;
        }

        public void ViewAssistances()
        {
            foreach (var a in AssignedAssistances)
            {
                Console.WriteLine($"Assistance ID: {a.Id}, Status: {a.Status}");
            }
        }
        public void ViewInfo()
        {
            Console.WriteLine($"Operator ID: {Id}, Name: {Name}, Specialty: {Specialty}, Available: {Available}");
        }
    }
}
