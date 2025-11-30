using System;
using Xunit;
using Moq;
using FluentAssertions;
using Confluent.Kafka;

namespace Api.Tests
{
    public class ConsumerWrapperTests
    {
        [Fact]
        public void Constructor_InvalidTimeout_ShouldThrowArgumentException()
        {
            // Arrange
            var config = new ConsumerConfig();
            var invalidTopicName = string.Empty;

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new ConsumerWrapper(config, invalidTopicName));
        }

        [Fact]
        public void ReadMessage_ConsumerNotSubscribed_ShouldHandleGracefully()
        {
            // Arrange
            var mockConfig = new ConsumerConfig();
            var mockConsumer = new Mock<IConsumer<string, string>>();
            mockConsumer.Setup(c => c.Consume(It.IsAny<TimeSpan>())).Returns((ConsumeResult<string, string>)null);

            // Act
            using var consumerWrapper = new ConsumerWrapper(mockConfig, "test-topic");
            var result = consumerWrapper.readMessage();

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void Dispose_UnsubscribedConsumer_ShouldNotThrowException()
        {
            // Arrange
            var config = new ConsumerConfig();
            var topicName = "test-topic";

            // Act
            using var consumerWrapper = new ConsumerWrapper(config, topicName);
            Action disposeAction = () => consumerWrapper.Dispose();

            // Assert
            disposeAction.Should().NotThrow();
        }
    }
}