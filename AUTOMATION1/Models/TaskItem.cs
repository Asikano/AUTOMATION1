namespace AUTOMATION1.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string FromUser { get; set; } = "";
        public string ToUser { get; set; } = "";
        public string Message { get; set; } = "";
        public TaskStatus Status { get; set; } = TaskStatus.New;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
