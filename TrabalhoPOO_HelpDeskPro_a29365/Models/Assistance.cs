using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Enums;

namespace TrabalhoPOO_HelpDeskPro_a29365.Models
{
    public class Assistance : Entity
    {
        public Guid CustomerId { get; set; }
        public string? Solution { get; set; }
        public Guid? OperatorId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; } 
        public Status Status { get; set; }
        public DateTime RequestDate { get; set; }
        public EvaluationRating? Evaluation { get; set; } // Nullable

        // Empty constructor for the JSON 
        public Assistance()
        {
            RequestDate = DateTime.Now; 
            Status = Status.Pending;       
        }

        public void UpdateStatus(Status newStatus)
        {
            Status = newStatus;
        }

        public void RegisterEvaluation(EvaluationRating rating)
        {
            Evaluation = rating;
        }
    }
}
