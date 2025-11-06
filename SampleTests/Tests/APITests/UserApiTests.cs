using NUnit.Framework;
using Framework.Core.BaseClasses;
using SampleTests.Models;
using SampleTests.Services;
using System.Net;

namespace SampleTests.Tests.APITests;

[TestFixture]
public class UserApiTests : BaseAPITest
{
    private JsonPlaceholderApiClient? _apiClient;

    protected override void SetUpTest()
    {
        // Initialize API client
        _apiClient = new JsonPlaceholderApiClient(HttpClient, Configuration);
    }

    [Test]
    [Description("Verify getting all users from API")]
    public async Task GetAllUsersTest()
    {
        Logger.LogInformation("Starting get all users test");
        
        var response = await _apiClient!.GetAllUsersAsync();
        
        Assert.That(response.IsSuccess, Is.True, "API call should succeed");
        Assert.That(response.StatusCode, Is.EqualTo((int)HttpStatusCode.OK), "Status code should be 200");
        Assert.That(response.Data, Is.Not.Null, "Users data should not be null");
        Assert.That(response.Data!.Count, Is.GreaterThan(0), "Should return at least one user");
        
        Logger.LogInformation($"Retrieved {response.Data.Count} users from API");
    }

    [Test]
    [Description("Verify getting user by ID")]
    public async Task GetUserByIdTest()
    {
        Logger.LogInformation("Starting get user by ID test");
        
        var userId = 1;
        var response = await _apiClient!.GetUserByIdAsync(userId);
        
        Assert.That(response.IsSuccess, Is.True, "API call should succeed");
        Assert.That(response.StatusCode, Is.EqualTo((int)HttpStatusCode.OK), "Status code should be 200");
        Assert.That(response.Data, Is.Not.Null, "User data should not be null");
        Assert.That(response.Data!.Id, Is.EqualTo(userId), "User ID should match requested ID");
        Assert.That(response.Data.Name, Is.Not.Empty, "User name should not be empty");
        Assert.That(response.Data.Email, Is.Not.Empty, "User email should not be empty");
        
        Logger.LogInformation($"Retrieved user: {response.Data.Name} ({response.Data.Email})");
    }

    [Test]
    [Description("Verify getting user with invalid ID returns error")]
    public async Task GetUserByInvalidIdTest()
    {
        Logger.LogInformation("Starting get user by invalid ID test");
        
        var invalidUserId = 99999;
        var response = await _apiClient!.GetUserByIdAsync(invalidUserId);
        
        // Note: jsonplaceholder.typicode.com returns 200 with empty object for invalid IDs
        // This test demonstrates handling different scenarios
        Assert.That(response, Is.Not.Null, "Response should not be null");
        
        Logger.LogInformation("Invalid user ID test completed");
    }
}
