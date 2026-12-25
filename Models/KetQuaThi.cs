namespace MyFirstMVC.Models;

public class KetQuaThi
{
    public int MaKetQuaThi { get; set; }
    public int MaSinhVien { get; set; }
    public int MaBaiThi { get; set; }
    public DateTime NgayNhap { get; set; } = DateTime.Now;
    public decimal TongDiem { get; set; }
    public string TrangThai { get; set; } = "Chưa đánh giá";
    public SinhVien? SinhVien { get; set; }
    public BaiThi? BaiThi { get; set; }
    public ICollection<DiemCauHoi> DiemCauHoi { get; set; } = new List<DiemCauHoi>();
}