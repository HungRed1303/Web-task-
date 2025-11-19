namespace TaskApi.DTOs
{
    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        
        // Thêm các thông tin bổ sung
        public bool IsOverdue => DueDate < DateTime.Now && Status != "Hoàn thành";
        public int DaysRemaining => (DueDate - DateTime.Now).Days;
    }
}
