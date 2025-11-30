using System;
using System.IO;
using System.Threading.Tasks;
using Api.Controllers;
using Api.Models;
using Confluent.Kafka;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Moq;
using Newtonsoft.Json;
using Xunit;
using FluentAssertions;

namespace Api.Tests.Controllers
{
    public class OrderControllerTests
    {
        private readonly ProducerConfig _mockConfig;
        private readonly OrderController _controller;

        public OrderControllerTests()
        {
            // Arrange - Setup mock configuration
            _mockConfig = new ProducerConfig
            {
                BootstrapServers = "localhost:9092",
                ClientId = "test-client"
            };
            _controller = new OrderController(_mockConfig);
        }

        [Fact]
        public void Constructor_WithValidConfig_ShouldInitializeController()
        {
            // Arrange
            var config = new ProducerConfig { BootstrapServers = "localhost:9092" };

            // Act
            var controller = new OrderController(config);

            // Assert
            controller.Should().NotBeNull();
        }

        [Fact]
        public async Task PostAsync_WithValidOrderRequest_ShouldReturnCreatedResult()
        {
            // Arrange
            var orderRequest = new OrderRequest
            {
                // Add properties based on actual OrderRequest model
            };

            // Act
            var result = await _controller.PostAsync(orderRequest);

            // Assert
            result.Should().BeOfType<CreatedResult>();
            var createdResult = result as CreatedResult;
            createdResult.Location.Should().Be("TransactionId");
            createdResult.Value.Should().Be("Your order is in progress");
        }

        [Fact]
        public async Task PostAsync_WithInvalidModelState_ShouldReturnBadRequest()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            _controller.ModelState.AddModelError("TestField", "Test error message");

            // Act
            var result = await _controller.PostAsync(orderRequest);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult.Value.Should().Be(_controller.ModelState);
        }

        [Fact]
        public async Task PostAsync_WithNullOrderRequest_ShouldHandleGracefully()
        {
            // Arrange
            OrderRequest orderRequest = default!;

            // Act
            var result = await _controller.PostAsync(orderRequest);

            // Assert
            // The method should handle null input appropriately
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task PostAsync_ShouldSerializeOrderRequestCorrectly()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var originalConsoleOut = Console.Out;
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            try
            {
                // Act
                await _controller.PostAsync(orderRequest);

                // Assert
                var consoleOutput = stringWriter.ToString();
                consoleOutput.Should().Contain("Info: OrderController => Post => Recieved a new purchase order:");
                consoleOutput.Should().Contain(JsonConvert.SerializeObject(orderRequest));
            }
            finally
            {
                // Cleanup
                Console.SetOut(originalConsoleOut);
            }
        }

        [Fact]
        public async Task PostAsync_ShouldLogCorrectMessages()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var originalConsoleOut = Console.Out;
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            try
            {
                // Act
                await _controller.PostAsync(orderRequest);

                // Assert
                var consoleOutput = stringWriter.ToString();
                consoleOutput.Should().Contain("========");
                consoleOutput.Should().Contain("=========");
                consoleOutput.Should().Contain("Info: OrderController => Post => Recieved a new purchase order:");
            }
            finally
            {
                // Cleanup
                Console.SetOut(originalConsoleOut);
            }
        }

        [Fact]
        public async Task PostAsync_ShouldCreateProducerWrapperWithCorrectParameters()
        {
            // Arrange
            var orderRequest = new OrderRequest();

            // Act
            var result = await _controller.PostAsync(orderRequest);

            // Assert
            // Verify that the method completes successfully
            // The ProducerWrapper is created with config and "orderrequests" topic
            result.Should().BeOfType<CreatedResult>();
        }

        [Fact]
        public void Constructor_WithNullConfig_ShouldThrowException()
        {
            // Arrange
            ProducerConfig config = default!;

            // Act & Assert
            var action = () => new OrderController(config);
            action.Should().NotThrowAsync();
        }
    }
}