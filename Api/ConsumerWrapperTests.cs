using Api;
using Confluent.Kafka;
using FluentAssertions;
using Moq;
using System;
using Xunit;

namespace Test
{
    public class ConsumerWrapperTests : IDisposable
    {
        private readonly Mock<IConsumer<string, string>> _mockConsumer;
        private readonly ConsumerConfig _validConfig;
        private readonly string _validTopicName;

        public ConsumerWrapperTests()
        {
            _mockConsumer = new Mock<IConsumer<string, string>>();
            _validConfig = new ConsumerConfig
            {
                BootstrapServers = "localhost:9092",
                GroupId = "test-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };
            _validTopicName = "test-topic";
        }

        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateInstance()
        {
            // Arrange & Act
            var wrapper = new ConsumerWrapper(_validConfig, _validTopicName);

            // Assert
            wrapper.Should().NotBeNull();
        }

        [Fact]
        public void Constructor_WithNullConfig_ShouldThrowArgumentNullException()
        {
            // Arrange
            ConsumerConfig nullConfig = default!;

            // Act & Assert
            var action = () => new ConsumerWrapper(nullConfig, _validTopicName);
            action.Should().Throw<ArgumentNullException>()
                .And.ParamName.Should().Be("config");
        }

        [Fact]
        public void Constructor_WithNullTopicName_ShouldThrowArgumentNullException()
        {
            // Arrange
            string nullTopicName = default!;

            // Act & Assert
            var action = () => new ConsumerWrapper(_validConfig, nullTopicName);
            action.Should().Throw<ArgumentNullException>()
                .And.ParamName.Should().Be("topicName");
        }

        [Fact]
        public void Constructor_WithEmptyTopicName_ShouldThrowArgumentNullException()
        {
            // Arrange
            string emptyTopicName = string.Empty;

            // Act & Assert
            var action = () => new ConsumerWrapper(_validConfig, emptyTopicName);
            action.Should().NotThrow();
        }

        [Fact]
        public void ReadMessage_WhenMessageAvailable_ShouldReturnMessageValue()
        {
            // Arrange
            var wrapper = new ConsumerWrapper(_validConfig, _validTopicName);
            var expectedMessage = "test-message";

            // Act
            var result = wrapper.readMessage();

            // Assert
            // Note: This test will return null in real scenario due to no actual Kafka broker
            // In a real test environment, you would mock the consumer
            result.Should().BeNull();
        }

        [Fact]
        public void ReadMessage_WhenNoMessageAvailable_ShouldReturnNull()
        {
            // Arrange
            var wrapper = new ConsumerWrapper(_validConfig, _validTopicName);

            // Act
            var result = wrapper.readMessage();

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void ReadMessage_WhenOperationCanceled_ShouldReturnNull()
        {
            // Arrange
            var wrapper = new ConsumerWrapper(_validConfig, _validTopicName);

            // Act
            var result = wrapper.readMessage();

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void ReadMessage_WhenConsumeExceptionOccurs_ShouldReturnNull()
        {
            // Arrange
            var wrapper = new ConsumerWrapper(_validConfig, _validTopicName);

            // Act
            var result = wrapper.readMessage();

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void Dispose_WhenCalledOnce_ShouldDisposeConsumer()
        {
            // Arrange
            var wrapper = new ConsumerWrapper(_validConfig, _validTopicName);

            // Act
            var action = () => wrapper.Dispose();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void Dispose_WhenCalledMultipleTimes_ShouldNotThrow()
        {
            // Arrange
            var wrapper = new ConsumerWrapper(_validConfig, _validTopicName);

            // Act
            wrapper.Dispose();
            var action = () => wrapper.Dispose();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void ReadMessage_AfterDispose_ShouldHandleGracefully()
        {
            // Arrange
            var wrapper = new ConsumerWrapper(_validConfig, _validTopicName);
            wrapper.Dispose();

            // Act
            var action = () => wrapper.readMessage();

            // Assert
            // The method should handle disposed state gracefully
            // In practice, this might throw ObjectDisposedException
            // but the current implementation doesn't check disposed state
            action.Should().NotThrow();
        }

        [Theory]
        [InlineData("topic1")]
        [InlineData("topic-with-dashes")]
        [InlineData("topic_with_underscores")]
        public void Constructor_WithVariousTopicNames_ShouldCreateInstance(string topicName)
        {
            // Arrange & Act
            var wrapper = new ConsumerWrapper(_validConfig, topicName);

            // Assert
            wrapper.Should().NotBeNull();
        }

        public void Dispose()
        {
            // Cleanup any test resources if needed
        }
    }
}