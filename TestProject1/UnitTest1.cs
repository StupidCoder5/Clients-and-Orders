using Clients_and_Orders.Controllers;
using Clients_and_Orders.Models;
using Clients_and_Orders.Repository;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace TestProject1
{
    public class OrderAndClientTests
    {
        // Тест 1: GetAll возвращает список клиентов
        [Fact]
        public async Task GetAll_ReturnsOkWithClients()
        {
            // Arrange
            var mockRepo = new Mock<IClientRepository>();
            mockRepo.Setup(r => r.GetAllAsync(null, null, null, 1, 10))
                    .ReturnsAsync(new List<Client>
                    {
                        new Client { Id = 1, Surname = "Иванов", Name = "Иван", DateOfBirth = new DateOnly(1990, 5, 15) },
                        new Client { Id = 2, Surname = "Петров", Name = "Пётр", DateOfBirth = new DateOnly(1985, 7, 5) }
                    });

            var controller = new ClientController(mockRepo.Object);

            // Act
            var result = await controller.GetAll(null, null, null, 1, 10);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var clients = Assert.IsType<List<Client>>(okResult.Value);
            Assert.Equal(2, clients.Count);
        }

        // Тест 2: GetById возвращает клиента если он существует
        [Fact]
        public async Task GetById_ReturnsOkWithClient_WhenExists()
        {
            // Arrange
            var mockRepo = new Mock<IClientRepository>();
            mockRepo.Setup(r => r.GetByIdAsync(1))
                    .ReturnsAsync(new Client { Id = 1, Surname = "Иванов", Name = "Иван" });

            var controller = new ClientController(mockRepo.Object);

            // Act
            var result = await controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var client = Assert.IsType<Client>(okResult.Value);
            Assert.Equal(1, client.Id);
        }

        // Тест 3: GetById возвращает NotFound если клиент не существует
        [Fact]
        public async Task GetById_ReturnsNotFound_WhenNotExists()
        {
            // Arrange
            var mockRepo = new Mock<IClientRepository>();
            mockRepo.Setup(r => r.GetByIdAsync(999))
                    .ReturnsAsync((Client?)null);

            var controller = new ClientController(mockRepo.Object);

            // Act
            var result = await controller.GetById(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        // Тест 4: GetAll возвращает список заказов
        [Fact]
        public async Task GetAllOrders_ReturnsOkWithOrders()
        {
            // Arrange
            var mockRepo = new Mock<IOrderRepository>();
            mockRepo.Setup(r => r.GetAllAsync(null, null, null, null, 1, 10))
                    .ReturnsAsync(new List<Order>
                    {
                        new Order { Id = 1, Sum = 500, Status = OrderStatus.Выполнен, ClientId = 1 },
                        new Order { Id = 2, Sum = 300, Status = OrderStatus.Необработан, ClientId = 2 }
                    });

            var controller = new OrderController(mockRepo.Object);

            // Act
            var result = await controller.GetAll(null, null, null, null, 1, 10);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var orders = Assert.IsType<List<Order>>(okResult.Value);
            Assert.Equal(2, orders.Count);
        }

        // Тест 5: Create возвращает CreatedAtAction после создания заказа
        [Fact]
        public async Task CreateOrder_ReturnsCreatedAtAction()
        {
            // Arrange
            var mockRepo = new Mock<IOrderRepository>();
            var order = new Order { Id = 1, Sum = 500, Status = OrderStatus.Выполнен, ClientId = 1 };

            mockRepo.Setup(r => r.CreateAsync(order)).Returns(Task.CompletedTask);

            var controller = new OrderController(mockRepo.Object);

            // Act
            var result = await controller.Create(order);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(controller.GetById), createdResult.ActionName);
        }
    }
}