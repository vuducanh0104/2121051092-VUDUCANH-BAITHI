using System.ComponentModel.DataAnnotations;

namespace MyFirstMVC.Models;

public class BaiThi
{
    public int MaBaiThi { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn môn học")]
    public int MaMonHoc { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập tên bài thi")]
    public string TenBaiThi { get; set; } = string.Empty;
    public DateTime NgayThi { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập hình thức")]
    public string HinhThuc { get; set; } = string.Empty;
    [Range(0.5, 100, ErrorMessage = "Tổng điểm phải lớn hơn 0")]
    public decimal TongDiem { get; set; }
    public MonHoc? MonHoc { get; set; }
    public ICollection<CauHoi> CauHoi { get; set; } = new List<CauHoi>();
    public ICollection<KetQuaThi> KetQuaThi { get; set; } = new List<KetQuaThi>();
}