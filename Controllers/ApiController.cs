using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Models;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api")]
    public class TasksController : ControllerBase
    {
        // ---------------- LOCAL STORAGE ----------------
        private static List<TaskItem> LocalTasks = new();
        private static List<User> LocalUsers = new();
        private static List<Post> LocalPosts = new();

        private static int taskId = 1;
        private static int userId = 1;
        private static int postId = 1;

        private readonly ExternalApiService _external;

        public TasksController(ExternalApiService external)
        {
            _external = external;
        }

        // ================= TASKS LOCAL =================
        [HttpGet("tasks/local")]
        public IActionResult GetLocalTasks() => Ok(LocalTasks);

        [HttpGet("tasks/local/{id}")]
        public IActionResult GetLocalTask(int id)
        {
            var task = LocalTasks.FirstOrDefault(t => t.Id == id);
            return task == null ? NotFound() : Ok(task);
        }

        [HttpPost("tasks/local")]
        public IActionResult CreateTask(TaskItem task)
        {
            task.Id = taskId++;
            LocalTasks.Add(task);
            return Ok(task);
        }

        [HttpPut("tasks/local/{id}")]
        public IActionResult UpdateTask(int id, TaskItem updated)
        {
            var task = LocalTasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return NotFound();

            task.Title = updated.Title;
            task.Completed = updated.Completed;
            return NoContent();
        }

        [HttpDelete("tasks/local/{id}")]
        public IActionResult DeleteTask(int id)
        {
            var task = LocalTasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return NotFound();

            LocalTasks.Remove(task);
            return NoContent();
        }

        // ================= USERS LOCAL =================
        [HttpGet("users/local")]
        public IActionResult GetLocalUsers() => Ok(LocalUsers);

        [HttpGet("users/local/{id}")]
        public IActionResult GetLocalUser(int id)
        {
            var user = LocalUsers.FirstOrDefault(u => u.Id == id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost("users/local")]
        public IActionResult CreateUser(User user)
        {
            user.Id = userId++;
            LocalUsers.Add(user);
            return Ok(user);
        }

        [HttpPut("users/local/{id}")]
        public IActionResult UpdateUser(int id, User updated)
        {
            var user = LocalUsers.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            user.Name = updated.Name;
            user.Username = updated.Username;
            user.Email = updated.Email;
            return NoContent();
        }

        [HttpDelete("users/local/{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = LocalUsers.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            LocalUsers.Remove(user);
            return NoContent();
        }

        // ================= POSTS LOCAL =================
        [HttpGet("posts/local")]
        public IActionResult GetLocalPosts() => Ok(LocalPosts);

        [HttpGet("posts/local/{id}")]
        public IActionResult GetLocalPost(int id)
        {
            var post = LocalPosts.FirstOrDefault(p => p.Id == id);
            return post == null ? NotFound() : Ok(post);
        }

        [HttpPost("posts/local")]
        public IActionResult CreatePost(Post post)
        {
            post.Id = postId++;
            LocalPosts.Add(post);
            return Ok(post);
        }

        [HttpPut("posts/local/{id}")]
        public IActionResult UpdatePost(int id, Post updated)
        {
            var post = LocalPosts.FirstOrDefault(p => p.Id == id);
            if (post == null) return NotFound();

            post.Title = updated.Title;
            post.Body = updated.Body;
            post.UserId = updated.UserId;
            return NoContent();
        }

        [HttpDelete("posts/local/{id}")]
        public IActionResult DeletePost(int id)
        {
            var post = LocalPosts.FirstOrDefault(p => p.Id == id);
            if (post == null) return NotFound();

            LocalPosts.Remove(post);
            return NoContent();
        }

        // ================= EXTERNAL =================
        [HttpGet("todos/external")]
        public async Task<IActionResult> GetExternalTodos()
            => Ok(await _external.GetTodosAsync());

        [HttpGet("users/external")]
        public async Task<IActionResult> GetExternalUsers()
            => Ok(await _external.GetUsersAsync());

        [HttpGet("posts/external")]
        public async Task<IActionResult> GetExternalPosts()
            => Ok(await _external.GetPostsAsync());
    }
}