using HelpDeskPro.Utils;
using System.IO;
using System.Text.Json;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Exceptions;

namespace TrabalhoPOO_HelpDeskPro_a29365.Models
{
    public sealed class Helpdesk
    {
        // Singleton instance implementation 
        private static Helpdesk? _instance = null;

        // this means if _instance is null, create a new Helpdesk instance and assign it to _instance
        public static Helpdesk Instance => _instance ??= new Helpdesk();

        // Current type of logged in user
        public Person? CurrentUser { get; set; }

        // As listas de Clientes e Operadores
        public List<Customer> Customers { get; private set; }
        public List<Operator> Operators { get; private set; }

        private static readonly object _fileLock = new object();

        // file path strings, the path is calculated on the constructor
        private readonly string _customersFilePath;
        private readonly string _operatorsFilePath;
        private Helpdesk()
        {
            Customers = new List<Customer>();
            Operators = new List<Operator>();

            // This will define where the folder will be (next to the .exe)
            string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

            // Verify if the path exists, if not, create
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }

            // Combine the folder with the file names
            _customersFilePath = Path.Combine(basePath, "CustomersData.json");
            _operatorsFilePath = Path.Combine(basePath, "OperatorsData.json");
            // !!!!!!---you can find the data files bin/Debug/net8.0/Data/xxxx.json---!!!!!!

            LoadData(); // This will load the data when the program starts.
        }

        public void SaveData()
        {
            lock (_fileLock)
            {
                // WriteIndented makes the json more readable
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                var options = new JsonSerializerOptions 
                {
                    WriteIndented = true,
                    Converters = 
                    { 
                        new System.Text.Json.Serialization.JsonStringEnumConverter() 
                    }
                };

                // 2. Gravar Clientes (Usando o caminho que definiste no construtor)
                string jsonCustomers = JsonSerializer.Serialize(Customers, options);
                File.WriteAllText(_customersFilePath, jsonCustomers);

                // 3. Gravar Operadores
                string jsonOperators = JsonSerializer.Serialize(Operators, options);
                File.WriteAllText(_operatorsFilePath, jsonOperators);

            }
        }
        public void LoadData()
        {
            // Loading Clients:
            try
            {
                if (File.Exists(_customersFilePath))
                {
                    string json = File.ReadAllText(_customersFilePath);
                    // Se o JSON estiver vazio ou inválido, cria lista nova para não dar erro
                    Customers = JsonSerializer.Deserialize<List<Customer>>(json) ?? new List<Customer>();
                }
            }
            catch (Exception ex) // Can be JsonException or IOException
            {
                // Failsafe
                // If the file is corrupted we will assume an empty list so the program can open
                Customers = new List<Customer>();
                Logger.Log($"Erro a carregar clientes: {ex.Message}", "ERROR");
            }

            // Loading operators
            try
            {
                if (File.Exists(_operatorsFilePath))
                {
                    string json = File.ReadAllText(_operatorsFilePath);
                    Operators = JsonSerializer.Deserialize<List<Operator>>(json) ?? new List<Operator>();
                }
            }
            catch (Exception ex)
            {
                Operators = new List<Operator>();
                Logger.Log($"Erro a carregar operadores: {ex.Message}", "ERROR");
            }

            // This will create a default user (admin)
            if (!Operators.Any())
            {
                Operators.Add(new Operator
                {
                    Id = Guid.NewGuid(), 
                    Name = "Administrador",
                    Username = "admin",
                    Password = "admin",
                    Specialty = "Geral",
                    Available = true,
                    IsAdmin = true 
                });
                SaveData();
            }
        }

        // Methods for login
        public Person Authenticate(string username, string password)
        {
            // Searches the operators list that was loaded in the beginning,
            // using a LINQ query to find a matching username and password
            var op = Operators.FirstOrDefault(o => o.Username == username && o.Password == password);
            if (op != null)
            {
                CurrentUser = op;
                return op;
            }
            // Searches the customers list that was loaded in the beginning
            var cust = Customers.FirstOrDefault(c => c.Username == username && c.Password == password);
            if (cust != null)
            {
                CurrentUser = cust;
                return cust;
            }
            // If it gets to this point, the login failed, and the user will
            // have to try again
            throw new InvalidLoginException();
        }

        // Method to logout the current user
        public void Logout() 
        {
            CurrentUser = null;
        }

        public void RegisterCustomer(string username, string password, string email)
        {
        // This will verify if the user already exists:
            if (Customers.Any(c => c.Username == username) ||
                Operators.Any(o => o.Username == username))
            {
                throw new UserAlreadyExistsException(username);
            }

        // This will create a new User
            Customer newCustomer = new Customer
            {
                Username = username,
                Password = password,
                Email = email,
                Name = username, // Usamos o username como nome inicial
                AssistanceHistory = new List<Assistance>() // Inicializar a lista para não dar erro depois
            };

        // Add to the list
        Customers.Add(newCustomer);

        // Immediately saves to the json file
        SaveData();
        }

        // Em Models/Helpdesk.cs

        public void RegisterOperator(string name, string username, string password, string specialty)
        {
            // Verify if theres anybody with that username
            if (Operators.Any(o => o.Username == username))
            {
                throw new UserAlreadyExistsException(username);
            }

            Operator newOp = new Operator
            {
                Name = name,
                Username = username,
                Password = password,
                Specialty = specialty,
                Available = true,
                IsAdmin = false 
            };

            Operators.Add(newOp);
            SaveData(); 
        }
        public void RemoveOperator(Operator op)
        {
            if (op == null) return;

            // Remove da lista
            Operators.Remove(op);

            // Grava a alteração no JSON
            SaveData();
        }
    }
}
