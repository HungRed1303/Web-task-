namespace TaskApi.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "Đang làm"; // "Đang làm" hoặc "Hoàn thành"
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}