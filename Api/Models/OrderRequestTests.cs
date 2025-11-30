using Xunit;
using FluentAssertions;
using Api.Models;
using System;
using System.Linq;

namespace Test
{
    public class OrderRequestTests
    {
        [Fact]
        public void OrderRequest_DefaultConstructor_ShouldCreateInstance()
        {
            // Arrange & Act
            var orderRequest = new OrderRequest();

            // Assert
            orderRequest.Should().NotBeNull();
            orderRequest.id.Should().Be(0);
            orderRequest.quantity.Should().Be(0);
            orderRequest.status.Should().Be(OrderStatus.IN_PROGRESS);
        }

        [Fact]
        public void OrderRequest_SetId_ShouldUpdateIdProperty()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var expectedId = 123;

            // Act
            orderRequest.id = expectedId;

            // Assert
            orderRequest.id.Should().Be(expectedId);
        }

        [Fact]
        public void OrderRequest_SetProductName_ShouldUpdateProductNameProperty()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var expectedProductName = "TestProduct";

            // Act
            orderRequest.productname = expectedProductName;

            // Assert
            orderRequest.productname.Should().Be(expectedProductName);
        }

        [Fact]
        public void OrderRequest_SetQuantity_ShouldUpdateQuantityProperty()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var expectedQuantity = 5;

            // Act
            orderRequest.quantity = expectedQuantity;

            // Assert
            orderRequest.quantity.Should().Be(expectedQuantity);
        }

        [Fact]
        public void OrderRequest_SetStatus_ShouldUpdateStatusProperty()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var expectedStatus = OrderStatus.COMPLETED;

            // Act
            orderRequest.status = expectedStatus;

            // Assert
            orderRequest.status.Should().Be(expectedStatus);
        }

        [Theory]
        [InlineData(1, "Product1", 10, OrderStatus.IN_PROGRESS)]
        [InlineData(2, "Product2", 20, OrderStatus.COMPLETED)]
        [InlineData(3, "Product3", 30, OrderStatus.REJECTED)]
        public void OrderRequest_SetAllProperties_ShouldUpdateAllValues(int id, string productName, int quantity, OrderStatus status)
        {
            // Arrange
            var orderRequest = new OrderRequest();

            // Act
            orderRequest.id = id;
            orderRequest.productname = productName;
            orderRequest.quantity = quantity;
            orderRequest.status = status;

            // Assert
            orderRequest.id.Should().Be(id);
            orderRequest.productname.Should().Be(productName);
            orderRequest.quantity.Should().Be(quantity);
            orderRequest.status.Should().Be(status);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(int.MaxValue)]
        [InlineData(int.MinValue)]
        public void OrderRequest_SetIdBoundaryValues_ShouldAcceptAllIntegerValues(int id)
        {
            // Arrange
            var orderRequest = new OrderRequest();

            // Act
            orderRequest.id = id;

            // Assert
            orderRequest.id.Should().Be(id);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(int.MaxValue)]
        [InlineData(int.MinValue)]
        public void OrderRequest_SetQuantityBoundaryValues_ShouldAcceptAllIntegerValues(int quantity)
        {
            // Arrange
            var orderRequest = new OrderRequest();

            // Act
            orderRequest.quantity = quantity;

            // Assert
            orderRequest.quantity.Should().Be(quantity);
        }

        [Fact]
        public void OrderRequest_SetProductNameToEmptyString_ShouldAcceptEmptyString()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var emptyProductName = string.Empty;

            // Act
            orderRequest.productname = emptyProductName;

            // Assert
            orderRequest.productname.Should().Be(emptyProductName);
        }

        [Fact]
        public void OrderRequest_SetProductNameToLongString_ShouldAcceptLongString()
        {
            // Arrange
            var orderRequest = new OrderRequest();
            var longProductName = new string('A', 1000);

            // Act
            orderRequest.productname = longProductName;

            // Assert
            orderRequest.productname.Should().Be(longProductName);
            orderRequest.productname.Length.Should().Be(1000);
        }

        [Theory]
        [InlineData(OrderStatus.IN_PROGRESS)]
        [InlineData(OrderStatus.COMPLETED)]
        [InlineData(OrderStatus.REJECTED)]
        public void OrderRequest_SetStatusToAllValidValues_ShouldAcceptAllEnumValues(OrderStatus status)
        {
            // Arrange
            var orderRequest = new OrderRequest();

            // Act
            orderRequest.status = status;

            // Assert
            orderRequest.status.Should().Be(status);
        }

        [Fact]
        public void OrderStatus_Enum_ShouldHaveExpectedValues()
        {
            // Arrange
            var expectedValues = new[] { OrderStatus.IN_PROGRESS, OrderStatus.COMPLETED, OrderStatus.REJECTED };

            // Act
            var actualValues = Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>().ToArray();

            // Assert
            actualValues.Should().BeEquivalentTo(expectedValues);
            actualValues.Length.Should().Be(3);
        }

        [Fact]
        public void OrderStatus_Enum_ShouldHaveCorrectUnderlyingValues()
        {
            // Arrange & Act & Assert
            ((int)OrderStatus.IN_PROGRESS).Should().Be(0);
            ((int)OrderStatus.COMPLETED).Should().Be(1);
            ((int)OrderStatus.REJECTED).Should().Be(2);
        }

        [Fact]
        public void OrderRequest_MultipleInstances_ShouldBeIndependent()
        {
            // Arrange
            var orderRequest1 = new OrderRequest();
            var orderRequest2 = new OrderRequest();

            // Act
            orderRequest1.id = 1;
            orderRequest1.productname = "Product1";
            orderRequest1.quantity = 10;
            orderRequest1.status = OrderStatus.COMPLETED;

            orderRequest2.id = 2;
            orderRequest2.productname = "Product2";
            orderRequest2.quantity = 20;
            orderRequest2.status = OrderStatus.REJECTED;

            // Assert
            orderRequest1.id.Should().Be(1);
            orderRequest1.productname.Should().Be("Product1");
            orderRequest1.quantity.Should().Be(10);
            orderRequest1.status.Should().Be(OrderStatus.COMPLETED);

            orderRequest2.id.Should().Be(2);
            orderRequest2.productname.Should().Be("Product2");
            orderRequest2.quantity.Should().Be(20);
            orderRequest2.status.Should().Be(OrderStatus.REJECTED);
        }

        [Fact]
        public void OrderRequest_PropertyModification_ShouldNotAffectOtherProperties()
        {
            // Arrange
            var orderRequest = new OrderRequest
            {
                id = 100,
                productname = "InitialProduct",
                quantity = 50,
                status = OrderStatus.IN_PROGRESS
            };

            // Act
            orderRequest.productname = "ModifiedProduct";

            // Assert
            orderRequest.id.Should().Be(100);
            orderRequest.productname.Should().Be("ModifiedProduct");
            orderRequest.quantity.Should().Be(50);
            orderRequest.status.Should().Be(OrderStatus.IN_PROGRESS);
        }
    }
}