using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using OrderProcessing.Interfaces;
using OrderProcessing.Models;
using OrderProcessing.Services;
using Xunit;

namespace OrderProcessing.Tests
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _ordersMock;
        private readonly Mock<ICustomerRepository> _customersMock;
        private readonly Mock<IMessageBus> _busMock;
        private readonly OrderService _service;

        public OrderServiceTests()
        {
            _ordersMock = new Mock<IOrderRepository>();
            _customersMock = new Mock<ICustomerRepository>();
            _busMock = new Mock<IMessageBus>();
            _service = new OrderService(_ordersMock.Object, _customersMock.Object, _busMock.Object);
        }

        // ============================================================
        // 1. CreateOrderAsync
        // ============================================================

        [Fact]
        public async Task CreateOrderAsync_CustomerExists_CreatesOrderAndPublishesEvent()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            var customer = new Customer { Id = customerId, Name = "Иван Иванов", Email = "ivan@example.com" };
            decimal totalAmount = 2500m;

            _customersMock
                .Setup(r => r.GetByIdAsync(customerId))
                .Returns(Task.FromResult<Customer?>(customer));

            _ordersMock
                .Setup(r => r.AddAsync(It.IsAny<Order>()))
                .Returns(Task.CompletedTask);

            _busMock
                .Setup(b => b.PublishAsync("order.created", It.IsAny<object>()))
                .Returns(Task.CompletedTask);

            // Act
            var order = await _service.CreateOrderAsync(customerId, totalAmount);

            // Assert
            order.Should().NotBeNull();
            order.CustomerId.Should().Be(customerId);
            order.TotalAmount.Should().Be(totalAmount);
            order.Status.Should().Be(OrderStatus.Pending);

            _customersMock.Verify(r => r.GetByIdAsync(customerId), Times.Once);
            _ordersMock.Verify(r => r.AddAsync(It.Is<Order>(o =>
                o.Id == order.Id &&
                o.CustomerId == customerId &&
                o.TotalAmount == totalAmount)), Times.Once);
            _busMock.Verify(b => b.PublishAsync("order.created", It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task CreateOrderAsync_CustomerNotFound_ThrowsInvalidOperationException()
        {
            // Arrange
            var customerId = Guid.NewGuid();

            _customersMock
                .Setup(r => r.GetByIdAsync(customerId))
                .Returns(Task.FromResult<Customer?>(null));

            // Act
            Func<Task> act = async () => await _service.CreateOrderAsync(customerId, 1500m);

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("Клиент не найден.");

            _ordersMock.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Never);
            _busMock.Verify(b => b.PublishAsync(It.IsAny<string>(), It.IsAny<object>()), Times.Never);
        }

        // ============================================================
        // 2. ConfirmPaymentAsync
        // ============================================================

        [Fact]
        public async Task ConfirmPaymentAsync_OrderExists_SetsPaidStatusAndPublishesEvent()
        {
            // Arrange
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                TotalAmount = 3000m,
                Status = OrderStatus.Pending
            };

            _ordersMock
                .Setup(r => r.GetByIdAsync(order.Id))
                .Returns(Task.FromResult<Order?>(order));

            _ordersMock
                .Setup(r => r.UpdateAsync(order))
                .Returns(Task.CompletedTask);

            _busMock
                .Setup(b => b.PublishAsync("order.paid", It.IsAny<object>()))
                .Returns(Task.CompletedTask);

            // Act
            await _service.ConfirmPaymentAsync(order.Id);

            // Assert
            order.Status.Should().Be(OrderStatus.Paid);
            _ordersMock.Verify(r => r.UpdateAsync(order), Times.Once);
            _busMock.Verify(b => b.PublishAsync("order.paid", It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task ConfirmPaymentAsync_OrderNotFound_ThrowsInvalidOperationException()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _ordersMock
                .Setup(r => r.GetByIdAsync(orderId))
                .Returns(Task.FromResult<Order?>(null));

            // Act
            Func<Task> act = async () => await _service.ConfirmPaymentAsync(orderId);

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("Заказ не найден.");

            _ordersMock.Verify(r => r.UpdateAsync(It.IsAny<Order>()), Times.Never);
            _busMock.Verify(b => b.PublishAsync(It.IsAny<string>(), It.IsAny<object>()), Times.Never);
        }

        // ============================================================
        // 3. CancelOrderAsync
        // ============================================================

        [Fact]
        public async Task CancelOrderAsync_OrderExists_SetsCancelledStatusAndPublishesEvent()
        {
            // Arrange
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                TotalAmount = 1200m,
                Status = OrderStatus.Pending
            };

            _ordersMock
                .Setup(r => r.GetByIdAsync(order.Id))
                .Returns(Task.FromResult<Order?>(order));

            _ordersMock
                .Setup(r => r.UpdateAsync(order))
                .Returns(Task.CompletedTask);

            _busMock
                .Setup(b => b.PublishAsync("order.cancelled", It.IsAny<object>()))
                .Returns(Task.CompletedTask);

            // Act
            await _service.CancelOrderAsync(order.Id);

            // Assert
            order.Status.Should().Be(OrderStatus.Cancelled);
            _ordersMock.Verify(r => r.UpdateAsync(order), Times.Once);
            _busMock.Verify(b => b.PublishAsync("order.cancelled", It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task CancelOrderAsync_OrderNotFound_ThrowsInvalidOperationException()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _ordersMock
                .Setup(r => r.GetByIdAsync(orderId))
                .Returns(Task.FromResult<Order?>(null));

            // Act
            Func<Task> act = async () => await _service.CancelOrderAsync(orderId);

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("Заказ не найден.");

            _ordersMock.Verify(r => r.UpdateAsync(It.IsAny<Order>()), Times.Never);
            _busMock.Verify(b => b.PublishAsync(It.IsAny<string>(), It.IsAny<object>()), Times.Never);
        }

        // ============================================================
        // 4. ShipOrderAsync
        // ============================================================

        [Fact]
        public async Task ShipOrderAsync_PaidOrder_SetsShippedStatusAndPublishesEvent()
        {
            // Arrange
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                TotalAmount = 4500m,
                Status = OrderStatus.Paid
            };

            _ordersMock
                .Setup(r => r.GetByIdAsync(order.Id))
                .Returns(Task.FromResult<Order?>(order));

            _ordersMock
                .Setup(r => r.UpdateAsync(order))
                .Returns(Task.CompletedTask);

            _busMock
                .Setup(b => b.PublishAsync("order.shipped", It.IsAny<object>()))
                .Returns(Task.CompletedTask);

            // Act
            await _service.ShipOrderAsync(order.Id);

            // Assert
            order.Status.Should().Be(OrderStatus.Shipped);
            _ordersMock.Verify(r => r.UpdateAsync(order), Times.Once);
            _busMock.Verify(b => b.PublishAsync("order.shipped", It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task ShipOrderAsync_OrderNotFound_ThrowsInvalidOperationException()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            _ordersMock
                .Setup(r => r.GetByIdAsync(orderId))
                .Returns(Task.FromResult<Order?>(null));

            // Act
            Func<Task> act = async () => await _service.ShipOrderAsync(orderId);

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("Заказ не найден.");

            _ordersMock.Verify(r => r.UpdateAsync(It.IsAny<Order>()), Times.Never);
            _busMock.Verify(b => b.PublishAsync(It.IsAny<string>(), It.IsAny<object>()), Times.Never);
        }

        [Theory]
        [InlineData(OrderStatus.Pending)]
        [InlineData(OrderStatus.Shipped)]
        [InlineData(OrderStatus.Cancelled)]
        public async Task ShipOrderAsync_OrderNotPaid_ThrowsInvalidOperationException(OrderStatus initialStatus)
        {
            // Arrange
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = Guid.NewGuid(),
                TotalAmount = 4500m,
                Status = initialStatus
            };

            _ordersMock
                .Setup(r => r.GetByIdAsync(order.Id))
                .Returns(Task.FromResult<Order?>(order));

            // Act
            Func<Task> act = async () => await _service.ShipOrderAsync(order.Id);

            // Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("Отправить можно только оплаченные заказы.");

            order.Status.Should().Be(initialStatus);
            _ordersMock.Verify(r => r.UpdateAsync(It.IsAny<Order>()), Times.Never);
            _busMock.Verify(b => b.PublishAsync(It.IsAny<string>(), It.IsAny<object>()), Times.Never);
        }
    }
}
