using AUTOMATION1.Data;
using AUTOMATION1.Models;
using Microsoft.AspNetCore.Mvc;
using AUTOMATION1.Data;
using AUTOMATION1.Models;

namespace YourProject.Controllers
{
    public class TasksController : Controller
    {
        private readonly FakeDb _db;
        public TasksController(FakeDb db) { _db = db; }

        private string? CurrentUser => HttpContext.Session.GetString("Username");

        private IActionResult RequireLogin()
        {
            if (CurrentUser == null) return RedirectToAction("Login", "Auth");
            return null!;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var gate = RequireLogin(); if (gate != null) return gate;

            var me = CurrentUser!;
            var myTasks = _db.QueryTasks()
                .Where(t => t.ToUser.Equals(me, StringComparison.OrdinalIgnoreCase)
                         || t.FromUser.Equals(me, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(t => t.CreatedAt)
                .ToList();

            ViewBag.AllUsers = _db.Users.Values.Select(u => u.Username).OrderBy(u => u).ToList();
            return View(myTasks);
        }

        [HttpPost]
        public IActionResult Create(string toUser, string message)
        {
            var gate = RequireLogin(); if (gate != null) return gate;

            if (string.IsNullOrWhiteSpace(toUser) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Recipient and message are required.";
                return RedirectToAction("Index");
            }

            if (_db.GetUser(toUser) == null)
            {
                TempData["Error"] = "Recipient user does not exist.";
                return RedirectToAction("Index");
            }

            var task = new TaskItem
            {
                FromUser = CurrentUser!,
                ToUser = toUser.Trim(),
                Message = message.Trim(),
                Status = AUTOMATION1.Models.TaskStatus.New
            };
            _db.AddTask(task);
            TempData["Msg"] = "Task assigned.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, TaskStatus status)
        {
            var gate = RequireLogin(); if (gate != null) return gate;

            if (!_db.Tasks.TryGetValue(id, out var task))
            {
                TempData["Error"] = "Task not found.";
                return RedirectToAction("Index");
            }

            // Simple rule: recipient OR sender can update status (demo)
            var me = CurrentUser!;
            if (!task.ToUser.Equals(me, StringComparison.OrdinalIgnoreCase) &&
                !task.FromUser.Equals(me, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "You are not allowed to update this task.";
                return RedirectToAction("Index");
            }

            task.Status = status;
            TempData["Msg"] = "Status updated.";
            return RedirectToAction("Index");
        }
    }
}
