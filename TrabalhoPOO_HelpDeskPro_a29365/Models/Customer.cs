using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPOO_HelpDeskPro_a29365.Models
{
    public class Customer : Person
    {
        public List<Assistance> AssistanceHistory { get; set; } = new List<Assistance>();

        // Construtor vazio essencial para o JSON e para criar novas instâncias
        public Customer()
        {
            // Inicializar a lista para não teres "NullReferenceException" ao adicionar coisas
            AssistanceHistory = new List<Assistance>();
        }

        public void ViewAssistances()
        {
            foreach (var a in AssistanceHistory)
            {
                Console.WriteLine($"Assistance ID: {a.Id}, Status: {a.Status}");
            }
        }
    }
}
