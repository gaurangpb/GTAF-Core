using NUnit.Framework;
using Framework.Core.BaseClasses;
using SampleTests.Models;
using SampleTests.Services;
using System.Net;

namespace SampleTests.Tests.APITests;

[TestFixture]
public class PostApiTests : BaseAPITest
{
    private JsonPlaceholderApiClient? _apiClient;

    protected override void SetUpTest()
    {
        // Initialize API client
        _apiClient = new JsonPlaceholderApiClient(HttpClient, Configuration);
    }

    [Test]
    [Description("Verify creating a new post")]
    public async Task CreatePostTest()
    {
        Logger.LogInformation("Starting create post test");

        var newPost = new Post
        {
            UserId = 1,
            Title = "Test Post Title",
            Body = "This is a test post body content"
        };

        var response = await _apiClient!.CreatePostAsync(newPost);

        Assert.That(response.IsSuccess, Is.True, "API call should succeed");
        Assert.That(response.StatusCode, Is.EqualTo((int)HttpStatusCode.Created), "Status code should be 201");
        Assert.That(response.Data, Is.Not.Null, "Post data should not be null");
        Assert.That(response.Data!.Title, Is.EqualTo(newPost.Title), "Post title should match");
        Assert.That(response.Data.Body, Is.EqualTo(newPost.Body), "Post body should match");
        Assert.That(response.Data.Id, Is.GreaterThan(0), "Post should have an ID assigned");

        Logger.LogInformation($"Created post with ID: {response.Data.Id}");
    }

    [Test]
    [Description("Verify getting posts by user ID")]
    public async Task GetPostsByUserIdTest()
    {
        Logger.LogInformation("Starting get posts by user ID test");

        var userId = 1;
        var response = await _apiClient!.GetPostsByUserIdAsync(userId);

        Assert.That(response.IsSuccess, Is.True, "API call should succeed");
        Assert.That(response.StatusCode, Is.EqualTo((int)HttpStatusCode.OK), "Status code should be 200");
        Assert.That(response.Data, Is.Not.Null, "Posts data should not be null");
        Assert.That(response.Data!.Count, Is.GreaterThan(0), "Should return at least one post");

        foreach (var post in response.Data)
        {
            Assert.That(post.UserId, Is.EqualTo(userId), "All posts should belong to the specified user");
            Assert.That(post.Title, Is.Not.Empty, "Post title should not be empty");
        }

        Logger.LogInformation($"Retrieved {response.Data.Count} posts for user {userId}");
    }
}
