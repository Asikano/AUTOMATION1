using System.Collections.Concurrent;
using System.Linq;
using AUTOMATION1.Models;
using AUTOMATION1.Models.UserAccount.cs;

namespace AUTOMATION1.Data
{
    public class FakeDb
    {
        private int _taskId = 0;
        public ConcurrentDictionary<string, UserAccount> Users { get; } = new();
        public ConcurrentDictionary<int, TaskItem> Tasks { get; } = new();

        public int NextTaskId() => System.Threading.Interlocked.Increment(ref _taskId);

        public bool UsernameExists(string username) => Users.ContainsKey(username.ToLowerInvariant());

        public UserAccount? GetUser(string username)
        {
            Users.TryGetValue(username.ToLowerInvariant(), out var user);
            return user;
        }

        public void AddUser(UserAccount user)
        {
            Users.TryAdd(user.Username.ToLowerInvariant(), user);
        }

        public TaskItem AddTask(TaskItem item)
        {
            item.Id = NextTaskId();
            Tasks[item.Id] = item;
            return item;
        }

        public IQueryable<TaskItem> QueryTasks() => Tasks.Values.AsQueryable();
    }
}