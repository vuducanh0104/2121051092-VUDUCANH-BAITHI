namespace MyFirstMVC.ViewModels;

public class DashboardViewModel
{
    public int TongSinhVien { get; set; }
    public int TongBaiThi { get; set; }
    public int TongKetQua { get; set; }
    public int SoKetQuaDat { get; set; }
    public decimal TyLeDat => TongKetQua == 0 ? 0 : Math.Round((decimal)SoKetQuaDat * 100 / TongKetQua, 1);
    public List<CdrAttainmentViewModel> CdrAttainment { get; set; } = [];
    public List<KetQuaGanDayViewModel> KetQuaGanDay { get; set; } = [];
}

public class CdrAttainmentViewModel
{
    public string MaCDR { get; set; } = string.Empty;
    public string TenChuanDauRa { get; set; } = string.Empty;
    public decimal TyLeDat { get; set; }
    public decimal MucDoCanDat { get; set; }
    public bool DaDat => TyLeDat >= MucDoCanDat;
}

public class KetQuaGanDayViewModel
{
    public int MaKetQuaThi { get; set; }
    public string SinhVien { get; set; } = string.Empty;
    public string BaiThi { get; set; } = string.Empty;
    public decimal TongDiem { get; set; }
    public string TrangThai { get; set; } = string.Empty;
}