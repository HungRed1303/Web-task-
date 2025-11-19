using System.ComponentModel.DataAnnotations;

namespace TaskApi.DTOs
{
    public class TaskUpdateDto
    {
        [Required(ErrorMessage = "Tên task là bắt buộc")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Tên task phải từ 1-200 ký tự")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ngày hết hạn là bắt buộc")]
        public DateTime DueDate { get; set; }

        [Required]
        [RegularExpression("^(Đang làm|Hoàn thành)$", ErrorMessage = "Trạng thái chỉ được là 'Đang làm' hoặc 'Hoàn thành'")]
        public string Status { get; set; } = string.Empty;
    }
}
