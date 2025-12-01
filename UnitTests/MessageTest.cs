using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Assert = Xunit.Assert;

// Моковые сущности и DTO
public class Message
{
    public Guid MessageId { get; set; }
    public string Content { get; set; }
    public Guid UserId { get; set; }
    public Guid ChatId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SendMessageRequest
{
    public string Username { get; set; }
    public Guid ChatId { get; set; }
    public string Content { get; set; }
}

public class MessageController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<MessageController> _logger;

    public MessageController(IConfiguration configuration, ILogger<MessageController> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    // Метод для отправки сообщения
    public async Task<IActionResult> SendMessage(SendMessageRequest request)
    {
        return Ok("Message sent successfully.");
    }

    // Метод для получения всех сообщений по чату
    public async Task<IActionResult> GetMessagesByChatId(Guid chatId)
    {
        return Ok(new List<Message>
        {
            new Message { MessageId = Guid.NewGuid(), Content = "Test message", ChatId = chatId, UserId = Guid.NewGuid(), CreatedAt = DateTime.Now }
        });
    }

    // Метод для получения сообщений пользователя
    public async Task<IActionResult> GetMessagesByUsername(string username)
    {
        return Ok(new List<Message>
        {
            new Message { MessageId = Guid.NewGuid(), Content = "Test message", ChatId = Guid.NewGuid(), UserId = Guid.NewGuid(), CreatedAt = DateTime.Now }
        });
    }
}

// Юнит тесты
public class MessageControllerTests
{
    private readonly Mock<ILogger<MessageController>> _mockLogger = new();
    private MessageController _controller;

    public MessageControllerTests()
    {
        var configurationData = new Dictionary<string, string>
        {
            { "SomeKey", "SomeValue" }
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configurationData)
            .Build();

        _controller = new MessageController(configuration, _mockLogger.Object);
    }

    [Fact]
    public async Task SendMessage_ShouldReturnOk_WhenMessageIsSent()
    {
        // Arrange
        var request = new SendMessageRequest { Username = "testuser", ChatId = Guid.NewGuid(), Content = "Hello, world!" };

        // Act
        var result = await _controller.SendMessage(request);

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Message sent successfully.", actionResult.Value);
    }

    [Fact]
    public async Task GetMessagesByChatId_ShouldReturnOk_WhenMessagesExist()
    {
        // Arrange
        var chatId = Guid.NewGuid();

        // Act
        var result = await _controller.GetMessagesByChatId(chatId);

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result);
        var returnMessages = Assert.IsType<List<Message>>(actionResult.Value);
        Assert.NotEmpty(returnMessages);
    }

    [Fact]
    public async Task GetMessagesByUsername_ShouldReturnOk_WhenMessagesExist()
    {
        // Arrange
        var username = "testuser";

        // Act
        var result = await _controller.GetMessagesByUsername(username);

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result);
        var returnMessages = Assert.IsType<List<Message>>(actionResult.Value);
        Assert.NotEmpty(returnMessages);
    }
}
