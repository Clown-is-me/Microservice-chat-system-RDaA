using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Assert = Xunit.Assert;

// Mocked entities and DTOs
public class Chat
{
    public Guid ChatId { get; set; }
    public string ChatName { get; set; }
    public bool IsGroup { get; set; }
}

public class ChatMember
{
    public Guid UserId { get; set; }
    public Guid ChatId { get; set; }
}

public class AddMemberDto
{
    public string Username { get; set; }
    public Guid ChatId { get; set; }
}

public class ChatCreateDto
{
    public string ChatName { get; set; }
    public bool IsGroup { get; set; }
}

// Controller
public class ChatController : ControllerBase
{
    private readonly DbContext _context;
    private readonly IConfiguration _configuration;
    private readonly UserIdProducerStub _userIdProducer;
    private readonly ILogger<ChatController> _logger;

    public ChatController(DbContext context, IConfiguration configuration, UserIdProducerStub userIdProducer, ILogger<ChatController> logger)
    {
        _context = context;
        _configuration = configuration;
        _userIdProducer = userIdProducer;
        _logger = logger;
    }

    public async Task<IActionResult> AddMemberToChat(AddMemberDto addMemberDto)
    {
        return Ok("User added to chat successfully.");
    }

    public async Task<IActionResult> CreateChat(ChatCreateDto chatDto)
    {
        return Ok(new Chat { ChatId = Guid.NewGuid(), ChatName = chatDto.ChatName, IsGroup = chatDto.IsGroup });
    }

    public async Task<IActionResult> SearchChats(string search)
    {
        return Ok(new List<Chat>
        {
            new Chat { ChatId = Guid.NewGuid(), ChatName = $"Found Chat {search}" }
        });
    }

    public async Task<IActionResult> GetGroupChats(bool isGroup)
    {
        return Ok(new List<Chat>
        {
            new Chat { ChatId = Guid.NewGuid(), ChatName = "Group Chat", IsGroup = isGroup }
        });
    }

    public async Task<IActionResult> GetMyChats()
    {
        return Ok(new List<Chat>
        {
            new Chat { ChatId = Guid.NewGuid(), ChatName = "My Chat" }
        });
    }
}

// UserIdProducerStub
public class UserIdProducerStub
{
    public Task<Guid> GetUserIdByUsernameAsync(string username) => Task.FromResult(Guid.NewGuid());
}

// Unit Tests
public class ChatControllerTests
{
    private readonly Mock<DbContext> _mockContext = new();
    private readonly Mock<ILogger<ChatController>> _mockLogger = new();
    private ChatController _controller;

    public ChatControllerTests()
    {
        var configurationData = new Dictionary<string, string>
        {
            { "SomeKey", "SomeValue" }
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configurationData)
            .Build();

        var userIdProducerStub = new UserIdProducerStub();

        _controller = new ChatController(
            _mockContext.Object,
            configuration,
            userIdProducerStub,
            _mockLogger.Object);
    }

    [Fact]
    public async Task AddMemberToChat_ShouldReturnOk_WhenUserIsAdded()
    {
        // Arrange
        var addMemberDto = new AddMemberDto { Username = "testuser", ChatId = Guid.NewGuid() };

        // Act
        var result = await _controller.AddMemberToChat(addMemberDto);

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("User added to chat successfully.", actionResult.Value);
    }

    [Fact]
    public async Task CreateChat_ShouldReturnOk_WhenChatIsCreatedSuccessfully()
    {
        // Arrange
        var chatDto = new ChatCreateDto { ChatName = "New Chat", IsGroup = true };

        // Act
        var result = await _controller.CreateChat(chatDto);

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result);
        var returnChat = Assert.IsType<Chat>(actionResult.Value);
        Assert.Equal(chatDto.ChatName, returnChat.ChatName);
        Assert.Equal(chatDto.IsGroup, returnChat.IsGroup);
    }

    [Fact]
    public async Task SearchChats_ShouldReturnOk_WhenChatsAreFound()
    {
        // Arrange
        var search = "Test";

        // Act
        var result = await _controller.SearchChats(search);

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result);
        var returnChats = Assert.IsType<List<Chat>>(actionResult.Value);
        Assert.NotEmpty(returnChats);
    }

    [Fact]
    public async Task GetGroupChats_ShouldReturnOk_WhenChatsAreFound()
    {
        // Arrange
        var isGroup = true;

        // Act
        var result = await _controller.GetGroupChats(isGroup);

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result);
        var returnChats = Assert.IsType<List<Chat>>(actionResult.Value);
        Assert.NotEmpty(returnChats);
        Assert.All(returnChats, chat => Assert.True(chat.IsGroup));
    }

    [Fact]
    public async Task GetMyChats_ShouldReturnOk_WhenChatsAreFound()
    {
        // Act
        var result = await _controller.GetMyChats();

        // Assert
        var actionResult = Assert.IsType<OkObjectResult>(result);
        var returnChats = Assert.IsType<List<Chat>>(actionResult.Value);
        Assert.NotEmpty(returnChats);
    }
}
