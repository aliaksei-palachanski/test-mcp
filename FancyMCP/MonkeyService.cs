using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FancyMCP
{
    public class MonkeyService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://jsonplaceholder.typicode.com";

        public MonkeyService()
        {
            _httpClient = new HttpClient();
        }

        // Get a list of posts
        public async Task<string> GetPostsAsync()
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/posts");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // Get a single post by ID
        public async Task<string> GetPostByIdAsync(int postId)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/posts/{postId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // Get comments for a specific post
        public async Task<string> GetCommentsForPostAsync(int postId)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/posts/{postId}/comments");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // Get all users
        public async Task<string> GetUsersAsync()
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/users");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // Create a new post
        public async Task<string> CreatePostAsync(string title, string body, int userId)
        {
            var post = new
            {
                title = title,
                body = body,
                userId = userId
            };

            var json = JsonSerializer.Serialize(post);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{BaseUrl}/posts", content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // Update an existing post
        public async Task<string> UpdatePostAsync(int postId, string title, string body, int userId)
        {
            var post = new
            {
                id = postId,
                title = title,
                body = body,
                userId = userId
            };

            var json = JsonSerializer.Serialize(post);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{BaseUrl}/posts/{postId}", content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // Delete a post
        public async Task<bool> DeletePostAsync(int postId)
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/posts/{postId}");
            return response.IsSuccessStatusCode;
        }

        // Get all todos
        public async Task<string> GetTodosAsync()
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/todos");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // Example usage method
        public async Task DemoAllCallsAsync()
        {
            Console.WriteLine("=== Getting Posts ===");
            var posts = await GetPostsAsync();
            Console.WriteLine(posts.Substring(0, Math.Min(200, posts.Length)) + "...\n");

            Console.WriteLine("=== Getting Post #1 ===");
            var post = await GetPostByIdAsync(1);
            Console.WriteLine(post + "\n");

            Console.WriteLine("=== Getting Comments for Post #1 ===");
            var comments = await GetCommentsForPostAsync(1);
            Console.WriteLine(comments.Substring(0, Math.Min(200, comments.Length)) + "...\n");

            Console.WriteLine("=== Getting Users ===");
            var users = await GetUsersAsync();
            Console.WriteLine(users.Substring(0, Math.Min(200, users.Length)) + "...\n");

            Console.WriteLine("=== Creating New Post ===");
            var newPost = await CreatePostAsync("Test Title", "Test Body", 1);
            Console.WriteLine(newPost + "\n");

            Console.WriteLine("=== Updating Post #1 ===");
            var updatedPost = await UpdatePostAsync(1, "Updated Title", "Updated Body", 1);
            Console.WriteLine(updatedPost + "\n");

            Console.WriteLine("=== Deleting Post #1 ===");
            var deleted = await DeletePostAsync(1);
            Console.WriteLine($"Deleted: {deleted}\n");

            Console.WriteLine("=== Getting Todos ===");
            var todos = await GetTodosAsync();
            Console.WriteLine(todos.Substring(0, Math.Min(200, todos.Length)) + "...\n");
        }
    }
}