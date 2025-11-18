using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrabalhoPOO_HelpDeskPro_a29365.Models
    {
        // 1. SUPERCLASSES
        public abstract class Person
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Contact { get; set; }
            public string Email { get; set; }

            public abstract void ShowDetails();

            public virtual void UpdateData(string name, string contact, string email)
            {
                Name = name;
                Contact = contact;
                Email = email;
            }
        }

        public abstract class Entity
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public abstract void ViewInfo();
        }

        // 2. SUBCLASSES
        public class Customer : Person
        {
            public List<Assistance> AssistanceHistory 
            { 
                get; set; 
            } = new List<Assistance>();

            public override void ShowDetails()
            {
                Console.WriteLine($"Customer: {Name}, Contact: {Contact}, Email: {Email}");
            }

            public void ViewAssistances()
            {
                foreach (var a in AssistanceHistory)
                {
                    Console.WriteLine($"Assistance ID: {a.Id}, Status: {a.Status}");
                }
            }
        }

        public class Operator : Person
        {
            public string Specialty 
            { 
                get; set; 
            }
            public bool Available 
            { 
                get; set;
            }
            public List<Assistance> AssignedAssistances 
            { 
                get; set; 
            } = new List<Assistance>();

            public override void ShowDetails()
            {
                Console.WriteLine($"Operator: {Name}, Specialty: {Specialty}, Available: {Available}");
            }

            public void AssignAssistance(Assistance assistance)
            {
                AssignedAssistances.Add(assistance);
                assistance.Operator = this;
            }

            public void ViewAssistances()
            {
                foreach (var a in AssignedAssistances)
                {
                    Console.WriteLine($"Assistance ID: {a.Id}, Status: {a.Status}");
                }
            }
        }

        public class Product : Entity
        {
            public string Category
            { 
                get; set; 
            }

            public override void ViewInfo()
            {
                Console.WriteLine($"Product: {Name}, Category: {Category}");
            }
        }

        public class KnownIssue : Entity
        {
            public string Solution 
            { 
                get; set; 
            }

            public override void ViewInfo()
            {
                Console.WriteLine($"Known Issue: {Name}, Solution: {Solution}");
            }

            public void ViewSolution()
            {
                Console.WriteLine($"Solution for {Name}: {Solution}");
            }
        }

        // 3. ENUM
        public enum Status
        {
            Pending,
            InProgress,
            Resolved
        }
        public enum EvaluationRating
        {
            VeryPoor = 1,
            Poor = 2,
            Average = 3,
            Good = 4,
            Excellent = 5
        }

        public class Assistance
        {
            public int Id 
            { 
                get; set; 
            }
            public Customer Customer 
            {
                get; set; 
            }
            public Operator Operator 
            { 
                get; set; 
            }
            public Product Product { get; set; }
            public string Type { get; set; }
            public Status Status { get; set; }
            public DateTime Date { get; set; }
            public EvaluationRating? Evaluation { get; set; } // Nullable caso ainda não tenha avaliação

            public void UpdateStatus(Status newStatus)
            {
                Status = newStatus;
            }

            public void RegisterEvaluation(EvaluationRating rating)
            {
                Evaluation = rating;
            }
        }
        public class Helpdesk
        {
            private static Helpdesk _instance;

            private Helpdesk()
            {
                CustomersList = new List<Customer>();
                OperatorsList = new List<Operator>();
                AssistancesList = new List<Assistance>();
                KnownIssuesList = new List<KnownIssue>();
            }

            // Propriedade estática pública para aceder à única instância
            public static Helpdesk Instance
            {
                get
                {
                    if (_instance == null)
                        _instance = new Helpdesk();

                    return _instance;
                }
            }

            // --- Dados do sistema ---
            public List<Customer> CustomersList { get; set; }
            public List<Operator> OperatorsList { get; set; }
            public List<Assistance> AssistancesList { get; set; }
            public List<KnownIssue> KnownIssuesList { get; set; }

            // --- Métodos ---
            public void AddCustomer(Customer customer)
            {
                CustomersList.Add(customer);
            }

            public void AddOperator(Operator operatorObj)
            {
                OperatorsList.Add(operatorObj);
            }

            public void CreateAssistance(Assistance assistance)
            {
                AssistancesList.Add(assistance);

                assistance.Customer.AssistanceHistory.Add(assistance);

                if (assistance.Operator != null)
                    assistance.Operator.AssignedAssistances.Add(assistance);
            }

            public void ViewAssistances()
            {
                foreach (var a in AssistancesList)
                {
                    Console.WriteLine($"ID: {a.Id}, Customer: {a.Customer.Name}, Operator: {a.Operator?.Name}, Status: {a.Status}");
                }
            }

            public void ViewKnownIssues()
            {
                foreach (var k in KnownIssuesList)
                {
                    Console.WriteLine($"Issue: {k.Name}, Solution: {k.Solution}");
                }
            }
        }
    }
