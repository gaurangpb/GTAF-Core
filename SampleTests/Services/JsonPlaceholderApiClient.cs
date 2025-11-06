using System.Net.Http.Json;
using System.Text.Json;
using SampleTests.Models;
using Microsoft.Extensions.Configuration;

namespace SampleTests.Services;

public class JsonPlaceholderApiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly bool _useBaseAddress;

    public JsonPlaceholderApiClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _baseUrl = configuration["Application:ApiBaseUrl"] ?? "https://jsonplaceholder.typicode.com";
        
        // Only set BaseAddress if it hasn't been set yet and no requests have been sent
        // This prevents errors when HttpClient is reused across multiple tests
        var baseUri = new Uri(_baseUrl);
        if (_httpClient.BaseAddress == null)
        {
            try
            {
                _httpClient.BaseAddress = baseUri;
                _useBaseAddress = true;
            }
            catch (InvalidOperationException)
            {
                // BaseAddress cannot be set after requests have been sent
                // In this case, we'll use full URLs in requests instead
                _useBaseAddress = false;
            }
        }
        else
        {
            // BaseAddress is already set - check if it matches our base URL
            // If it matches, use it; otherwise use full URLs
            _useBaseAddress = _httpClient.BaseAddress.Equals(baseUri);
        }
        
        // Only add headers if they haven't been added yet
        if (!_httpClient.DefaultRequestHeaders.Contains("Accept"))
        {
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Builds the full URL for a request, using BaseAddress if available, otherwise using the full URL.
    /// </summary>
    private string BuildUrl(string path)
    {
        if (_useBaseAddress && _httpClient.BaseAddress != null)
        {
            return path;
        }
        else
        {
            // Ensure path starts with / and baseUrl doesn't end with /
            var baseUrl = _baseUrl.TrimEnd('/');
            var cleanPath = path.StartsWith("/") ? path : "/" + path;
            return baseUrl + cleanPath;
        }
    }

    public async Task<ApiResponse<List<User>>> GetAllUsersAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(BuildUrl("/users"));
            var content = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                var users = JsonSerializer.Deserialize<List<User>>(content, _jsonOptions);
                return new ApiResponse<List<User>>
                {
                    IsSuccess = true,
                    StatusCode = (int)response.StatusCode,
                    Data = users,
                    ResponseContent = content
                };
            }

            return new ApiResponse<List<User>>
            {
                IsSuccess = false,
                StatusCode = (int)response.StatusCode,
                ErrorMessage = $"HTTP {response.StatusCode}: {content}",
                ResponseContent = content
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<List<User>>
            {
                IsSuccess = false,
                StatusCode = 0,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<ApiResponse<User>> GetUserByIdAsync(int userId)
    {
        try
        {
            var response = await _httpClient.GetAsync(BuildUrl($"/users/{userId}"));
            var content = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                var user = JsonSerializer.Deserialize<User>(content, _jsonOptions);
                return new ApiResponse<User>
                {
                    IsSuccess = true,
                    StatusCode = (int)response.StatusCode,
                    Data = user,
                    ResponseContent = content
                };
            }

            return new ApiResponse<User>
            {
                IsSuccess = false,
                StatusCode = (int)response.StatusCode,
                ErrorMessage = $"HTTP {response.StatusCode}: {content}",
                ResponseContent = content
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<User>
            {
                IsSuccess = false,
                StatusCode = 0,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<ApiResponse<Post>> CreatePostAsync(Post post)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(BuildUrl("/posts"), post);
            var content = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                var createdPost = JsonSerializer.Deserialize<Post>(content, _jsonOptions);
                return new ApiResponse<Post>
                {
                    IsSuccess = true,
                    StatusCode = (int)response.StatusCode,
                    Data = createdPost,
                    ResponseContent = content
                };
            }

            return new ApiResponse<Post>
            {
                IsSuccess = false,
                StatusCode = (int)response.StatusCode,
                ErrorMessage = $"HTTP {response.StatusCode}: {content}",
                ResponseContent = content
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<Post>
            {
                IsSuccess = false,
                StatusCode = 0,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<ApiResponse<List<Post>>> GetPostsByUserIdAsync(int userId)
    {
        try
        {
            var response = await _httpClient.GetAsync(BuildUrl($"/posts?userId={userId}"));
            var content = await response.Content.ReadAsStringAsync();
            
            if (response.IsSuccessStatusCode)
            {
                var posts = JsonSerializer.Deserialize<List<Post>>(content, _jsonOptions);
                return new ApiResponse<List<Post>>
                {
                    IsSuccess = true,
                    StatusCode = (int)response.StatusCode,
                    Data = posts,
                    ResponseContent = content
                };
            }

            return new ApiResponse<List<Post>>
            {
                IsSuccess = false,
                StatusCode = (int)response.StatusCode,
                ErrorMessage = $"HTTP {response.StatusCode}: {content}",
                ResponseContent = content
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<List<Post>>
            {
                IsSuccess = false,
                StatusCode = 0,
                ErrorMessage = ex.Message
            };
        }
    }
}
