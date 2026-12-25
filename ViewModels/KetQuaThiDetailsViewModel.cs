namespace MyFirstMVC.ViewModels;

public class KetQuaThiDetailsViewModel
{
    public int MaKetQuaThi { get; set; }
    public string SinhVien { get; set; } = string.Empty;
    public string Lop { get; set; } = string.Empty;
    public string BaiThi { get; set; } = string.Empty;
    public string MonHoc { get; set; } = string.Empty;
    public DateTime NgayThi { get; set; }
    public decimal TongDiem { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public List<CdrResultViewModel> CdrResults { get; set; } = [];
}

public class CdrResultViewModel
{
    public string MaCDR { get; set; } = string.Empty;
    public string TenChuanDauRa { get; set; } = string.Empty;
    public decimal TyLeDat { get; set; }
    public decimal MucDoCanDat { get; set; }
    public bool DaDat => TyLeDat >= MucDoCanDat;
}