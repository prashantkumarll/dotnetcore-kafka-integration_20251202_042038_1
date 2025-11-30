using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Confluent.Kafka;
using Newtonsoft.Json;
using Api.Controllers;
using Api.Models;

namespace Api.Tests
{
    public class OrderControllerTests
    {
        private readonly Mock<ProducerConfig> _mockProducerConfig;
        private readonly OrderController _controller;

        public OrderControllerTests()
        {
            _mockProducerConfig = new Mock<ProducerConfig>();
            _controller = new OrderController(_mockProducerConfig.Object);
        }

        [Fact]
        public async Task PostAsync_NullOrderRequest_ReturnsBadRequest()
        {
            // Arrange
            OrderRequest nullRequest = default!;

            // Act
            var result = await _controller.PostAsync(nullRequest);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task PostAsync_ProducerThrowsException_HandlesError()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var mockProducerWrapper = new Mock<ProducerWrapper>(_mockProducerConfig.Object, "orderrequests");
            mockProducerWrapper.Setup(x => x.writeMessage(It.IsAny<string>())).ThrowsAsync(new Exception("Producer error"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _controller.PostAsync(orderRequest));
        }

        [Fact]
        public void Constructor_NullProducerConfig_ThrowsArgumentNullException()
        {
            // Act & Assert
            Action act = () => new OrderController(default!);
            act.Should().Throw<ArgumentNullException>();
        }
    }
}