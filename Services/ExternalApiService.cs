using System.Net.Http.Json;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services
{
    public class ExternalApiService
    {
        private readonly HttpClient _httpClient;

        public ExternalApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // TODOS
        public async Task<List<TaskItem>> GetTodosAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<TaskItem>>("https://jsonplaceholder.typicode.com/todos")
                   ?? new List<TaskItem>();
        }

        public async Task<TaskItem?> GetTodoByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<TaskItem>($"https://jsonplaceholder.typicode.com/todos/{id}");
            }
            catch { return null; }
        }

        // USERS
        public async Task<List<User>> GetUsersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<User>>("https://jsonplaceholder.typicode.com/users")
                   ?? new List<User>();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<User>($"https://jsonplaceholder.typicode.com/users/{id}");
            }
            catch { return null; }
        }

        // POSTS
        public async Task<List<Post>> GetPostsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Post>>("https://jsonplaceholder.typicode.com/posts")
                   ?? new List<Post>();
        }

        public async Task<Post?> GetPostByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Post>($"https://jsonplaceholder.typicode.com/posts/{id}");
            }
            catch { return null; }
        }
    }
}