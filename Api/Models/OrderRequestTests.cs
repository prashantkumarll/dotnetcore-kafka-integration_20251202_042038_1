using System;
using Xunit;
using FluentAssertions;
using Api.Models;

namespace Api.Tests.Models
{
    public class OrderRequestTests
    {
        [Fact]
        public void OrderRequest_NegativeQuantity_ShouldBeAllowed()
        {
            // Arrange & Act
            var orderRequest = new OrderRequest
            {
                id = 1,
                productname = "NegativeProduct",
                quantity = -5,
                status = OrderStatus.REJECTED
            };

            // Assert
            orderRequest.quantity.Should().Be(-5);
        }

        [Fact]
        public void OrderRequest_LargeId_ShouldBeSupported()
        {
            // Arrange & Act
            var orderRequest = new OrderRequest
            {
                id = int.MaxValue,
                productname = "LargeIdProduct",
                quantity = 1000,
                status = OrderStatus.COMPLETED
            };

            // Assert
            orderRequest.id.Should().Be(int.MaxValue);
            orderRequest.productname.Should().Be("LargeIdProduct");
        }
    }
}