namespace TaskManager.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime Deadline { get; set; }
        public string Priority { get; set; } = "Low"; // Low, Medium, High
        public bool IsCompleted { get; set; } = false;
    }
    public record changeListStatus(int id, bool status);
}
