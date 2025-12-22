using TrabalhoPOO_HelpDeskPro_a29365.Models;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Enums;
using TrabalhoPOO_HelpDeskPro_a29365.Models.Exceptions;

namespace TrabalhoPOO.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class HelpdeskTests
    {
        [TestInitialize]
        public void Setup()
        {
            Helpdesk.Instance.Customers.Clear();
            Helpdesk.Instance.Operators.Clear();
        }

        [TestMethod]
        public void RegisterCustomer_ShouldAddToCustomerList()
        {
            // Arrange
            string user = "testUser_" + Guid.NewGuid(); // Nome único
            string pass = "1234";
            string email = "teste@email.com";

            // Act 
            Helpdesk.Instance.RegisterCustomer(user, pass, email);

            // Assert 
            // Verifies if the user was added to the list
            bool exists = Helpdesk.Instance.Customers.Any(c => c.Username == user);
            Assert.IsTrue(exists, "O cliente deveria estar na lista.");
        }

        [TestMethod]
        public void Authenticate_CorrectCredentials_ShouldReturnUser()
        {
            // Arrange
            string user = "loginUser_" + Guid.NewGuid();
            string pass = "pass123";
            Helpdesk.Instance.RegisterCustomer(user, pass, "a@a.com");

            // Act
            var result = Helpdesk.Instance.Authenticate(user, pass);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(user, result.Username);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidLoginException))] // here it should give an error
        public void Authenticate_WrongPassword_ShouldThrowException()
        {
            // Arrange
            string user = "hacker_" + Guid.NewGuid();
            Helpdesk.Instance.RegisterCustomer(user, "passwordCerta", "h@h.com");

            // Act
            // Trying to enter with the wrong password
            Helpdesk.Instance.Authenticate(user, "passwordErrada");
        }

        [TestMethod]
        public void RegisterOperator_ShouldAddToOperatorList()
        {
            // Arrange
            string opUser = "adminOp_" + Guid.NewGuid();

            // Act
            Helpdesk.Instance.RegisterOperator("Operador Teste", opUser, "123", "Hardware");

            // Assert
            bool exists = Helpdesk.Instance.Operators.Any(o => o.Username == opUser);
            Assert.IsTrue(exists);
        }

        [TestMethod]
        [ExpectedException(typeof(UserAlreadyExistsException))]
        public void RegisterOperator_DuplicateUsername_ShouldThrow()
        {
            // Arrange
            string opUser = "duplicado_" + Guid.NewGuid();
            Helpdesk.Instance.RegisterOperator("Op 1", opUser, "123", "Redes");

            // Act
            // Try to register the same username twice
            Helpdesk.Instance.RegisterOperator("Op 2", opUser, "456", "Software");
        }

        [TestMethod]
        public void Assistance_Creation_ShouldHaveCorrectStatus()
        {
            // Testing assistance class logic separately
            var ticket = new Assistance();

            // Verifica se o estado inicial é Open (definido no construtor)
            Assert.AreEqual(Status.Pending, ticket.Status);
        }

        [TestMethod]
        public void Assistance_UpdateStatus_ShouldChangeValue()
        {
            // Arrange
            var ticket = new Assistance();

            // Act
            ticket.UpdateStatus(Status.InProgress);

            // Assert
            Assert.AreEqual(Status.InProgress, ticket.Status, "The ticket's state should have changed to InProgress");
        }

        [TestMethod]
        public void Operator_AssignAssistance_ShouldLinkOperatorAndTicket()
        {
            // Arrange
            var op = new Operator { Id = Guid.NewGuid(), Name = "Op Teste" };
            var ticket = new Assistance { Id = Guid.NewGuid() };

            // Act
            op.AssignAssistance(ticket);

            // Assert
            Assert.AreEqual(op.Id, ticket.OperatorId, "The ticket should have the operator's ID associated with it");
            Assert.IsTrue(op.AssignedAssistances.Contains(ticket), "The ticket should appear in the operator's list");
        }

        [TestMethod]
        public void RemoveOperator_ShouldDeleteFromList()
        {
            // Arrange: Registar um operador só para apagar
            string user = "opToRemove_" + Guid.NewGuid(); // Nome único para não dar conflito
            Helpdesk.Instance.RegisterOperator("To Remove", user, "123", "Geral");

            // Garantir que ele entrou
            var op = Helpdesk.Instance.Operators.First(o => o.Username == user);

            // Act: Apagar
            Helpdesk.Instance.RemoveOperator(op);

            // Assert: Verificar se desapareceu
            bool exists = Helpdesk.Instance.Operators.Any(o => o.Username == user);
            Assert.IsFalse(exists, "O operador devia ter sido removido da lista.");
        }
    }
}