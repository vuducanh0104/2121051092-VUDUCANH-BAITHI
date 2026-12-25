using System.ComponentModel.DataAnnotations;

namespace MyFirstMVC.Models;

public class SinhVien
{
    public int MaSinhVien { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    public string HoTen { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập lớp")]
    public string Lop { get; set; } = string.Empty;
    [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;
    public ICollection<KetQuaThi> KetQuaThi { get; set; } = new List<KetQuaThi>();
}