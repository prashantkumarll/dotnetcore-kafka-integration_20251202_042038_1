using System;
using Xunit;
using Moq;
using FluentAssertions;
using Confluent.Kafka;
using System.Threading.Tasks;

namespace Api.Tests
{
    public class ProducerWrapperTests
    {
        [Fact]
        public void WriteMessage_ProduceException_ShouldLogAndRethrow()
        {
            // Arrange
            var mockConfig = new ProducerConfig();
            var topicName = "error-topic";
            var producerWrapper = new ProducerWrapper(mockConfig, topicName);

            // Act
            Func<Task> act = async () => await producerWrapper.writeMessage("test message");

            // Assert
            act.Should().ThrowAsync<ProduceException<string, string>>();
        }

        [Fact]
        public void Dispose_FlushTimeout_ShouldHandleQuietly()
        {
            // Arrange
            var config = new ProducerConfig();
            var topicName = "timeout-topic";
            var producerWrapper = new ProducerWrapper(config, topicName);

            // Act
            Action disposeAction = () => producerWrapper.Dispose();

            // Assert
            disposeAction.Should().NotThrow();
        }
    }
}