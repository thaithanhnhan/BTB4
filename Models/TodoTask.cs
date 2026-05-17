using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BTB4.Models;

public class TodoTask
{
    [DisplayName("Mã công việc")]
    [Required(ErrorMessage = "Bắt buộc nhập mã công việc")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã công việc phải lớn hơn 0")]
    public int Id { get; set; }

    [DisplayName("Tên công việc")]
    [Required(ErrorMessage = "Bắt buộc nhập tên công việc")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên công việc phải từ 2 đến 100 ký tự")]
    public string Name { get; set; } = string.Empty;

    [DisplayName("Trạng thái hoàn thành")]
    public bool IsCompleted { get; set; }
}
