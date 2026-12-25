using System.ComponentModel.DataAnnotations;

namespace MyFirstMVC.Models;

public class CauHoi
{
    public int MaCauHoi { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn bài thi")]
    public int MaBaiThi { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn CĐR")]
    public int MaChuanDauRa { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập nội dung câu hỏi")]
    public string NoiDung { get; set; } = string.Empty;
    [Range(0.5, 100, ErrorMessage = "Điểm tối đa phải lớn hơn 0")]
    public decimal DiemToiDa { get; set; }
    public BaiThi? BaiThi { get; set; }
    public ChuanDauRa? ChuanDauRa { get; set; }
    public ICollection<DiemCauHoi> DiemCauHoi { get; set; } = new List<DiemCauHoi>();
}