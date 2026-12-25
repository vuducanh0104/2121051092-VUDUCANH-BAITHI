namespace MyFirstMVC.Models;

public class DiemCauHoi
{
    public int MaDiemCauHoi { get; set; }
    public int MaKetQuaThi { get; set; }
    public int MaCauHoi { get; set; }
    public decimal DiemDat { get; set; }
    public KetQuaThi? KetQuaThi { get; set; }
    public CauHoi? CauHoi { get; set; }
}