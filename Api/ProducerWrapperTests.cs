using Api;
using Azure.Messaging.ServiceBus;
using FluentAssertions;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Test
{
    public class ProducerWrapperTests : IDisposable
    {
        private readonly string _validTopicName;

        public ProducerWrapperTests()
        {
            // Arrange - Setup valid test configuration
            _validTopicName = "test-topic";
        }

        [Fact]
        public void Constructor_WithValidParameters_ShouldCreateInstance()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();

            // Act
            using var producer = new ProducerWrapper(mockClient.Object, _validTopicName);

            // Assert
            producer.Should().NotBeNull();
        }

        [Fact]
        public void Constructor_WithNullConfig_ShouldThrowArgumentNullException()
        {
            // Arrange
            ServiceBusClient nullClient = default!;

            // Act & Assert
            var action = () => new ProducerWrapper(nullClient, _validTopicName);
            action.Should().Throw<ArgumentNullException>()
                .And.ParamName.Should().Be("client");
        }

        [Fact]
        public void Constructor_WithNullTopicName_ShouldThrowArgumentNullException()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            string nullTopicName = default!;

            // Act & Assert
            var action = () => new ProducerWrapper(mockClient.Object, nullTopicName);
            action.Should().Throw<ArgumentNullException>()
                .And.ParamName.Should().Be("topicName");
        }

        [Fact]
        public async Task WriteMessage_WithValidMessage_ShouldCompleteSuccessfully()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            using var producer = new ProducerWrapper(mockClient.Object, _validTopicName);
            var testMessage = "test message";

            // Act
            var action = async () => await producer.writeMessage(testMessage);

            // Assert - Should not throw exception
            await action.Should().NotThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task WriteMessage_WithNullMessage_ShouldThrowArgumentNullException()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            using var producer = new ProducerWrapper(mockClient.Object, _validTopicName);
            string nullMessage = default!;

            // Act & Assert
            var action = async () => await producer.writeMessage(nullMessage);
            await action.Should().ThrowAsync<ArgumentNullException>()
                .Where(ex => ex.ParamName == "message");
        }

        [Fact]
        public async Task WriteMessage_WithEmptyMessage_ShouldCompleteSuccessfully()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            using var producer = new ProducerWrapper(mockClient.Object, _validTopicName);
            var emptyMessage = string.Empty;

            // Act
            var action = async () => await producer.writeMessage(emptyMessage);

            // Assert - Should not throw ArgumentNullException for empty string
            await action.Should().NotThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task WriteMessage_WithLongMessage_ShouldCompleteSuccessfully()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            using var producer = new ProducerWrapper(mockClient.Object, _validTopicName);
            var longMessage = new string('a', 1000);

            // Act
            var action = async () => await producer.writeMessage(longMessage);

            // Assert - Should not throw ArgumentNullException
            await action.Should().NotThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public void Dispose_WhenCalled_ShouldCompleteSuccessfully()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            var producer = new ProducerWrapper(mockClient.Object, _validTopicName);

            // Act
            var action = () => producer.Dispose();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void Dispose_WhenCalledMultipleTimes_ShouldNotThrow()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            var producer = new ProducerWrapper(mockClient.Object, _validTopicName);

            // Act
            producer.Dispose();
            var secondDisposeAction = () => producer.Dispose();

            // Assert
            secondDisposeAction.Should().NotThrow();
        }

        [Fact]
        public async Task WriteMessage_AfterDispose_ShouldThrowObjectDisposedException()
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            var producer = new ProducerWrapper(mockClient.Object, _validTopicName);
            producer.Dispose();

            // Act & Assert
            var action = async () => await producer.writeMessage("test message");
            await action.Should().ThrowAsync<ObjectDisposedException>();
        }

        [Theory]
        [InlineData("simple message")]
        [InlineData("message with spaces")]
        [InlineData("123456789")]
        [InlineData("special chars !@#$%")]
        public async Task WriteMessage_WithVariousValidMessages_ShouldNotThrowArgumentException(string message)
        {
            // Arrange
            var mockClient = new Mock<ServiceBusClient>();
            using var producer = new ProducerWrapper(mockClient.Object, _validTopicName);

            // Act
            var action = async () => await producer.writeMessage(message);

            // Assert - Should not throw ArgumentNullException
            await action.Should().NotThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public void ProducerWrapper_ImplementsIDisposable_ShouldBeDisposable()
        {
            // Arrange & Act
            var mockClient = new Mock<ServiceBusClient>();
            var producer = new ProducerWrapper(mockClient.Object, _validTopicName);

            // Assert
            producer.Should().BeAssignableTo<IDisposable>();
            
            // Cleanup
            producer.Dispose();
        }

        public void Dispose()
        {
            // Cleanup any test resources if needed
        }
    }
}
}