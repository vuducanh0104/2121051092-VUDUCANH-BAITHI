using System.ComponentModel.DataAnnotations;

namespace MyFirstMVC.Models;

public class MonHoc
{
    public int MaMonHoc { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập mã môn")]
    public string MaMon { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập tên môn học")]
    public string TenMonHoc { get; set; } = string.Empty;
    [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10")]
    public int SoTinChi { get; set; }
    public ICollection<ChuanDauRa> ChuanDauRa { get; set; } = new List<ChuanDauRa>();
    public ICollection<BaiThi> BaiThi { get; set; } = new List<BaiThi>();
}