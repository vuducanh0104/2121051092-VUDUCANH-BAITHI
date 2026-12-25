using System.ComponentModel.DataAnnotations;

namespace MyFirstMVC.Models;

public class ChuanDauRa
{
    public int MaChuanDauRa { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn môn học")]
    public int MaMonHoc { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập mã CĐR")]
    public string MaCDR { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập tên CĐR")]
    public string TenChuanDauRa { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
    [Range(0, 100, ErrorMessage = "Ngưỡng đạt phải từ 0 đến 100")]
    public decimal MucDoDat { get; set; } = 50;
    public MonHoc? MonHoc { get; set; }
    public ICollection<CauHoi> CauHoi { get; set; } = new List<CauHoi>();
}