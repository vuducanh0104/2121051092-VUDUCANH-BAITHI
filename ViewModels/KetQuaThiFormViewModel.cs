using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MyFirstMVC.ViewModels;

public class KetQuaThiFormViewModel
{
    public int MaKetQuaThi { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn sinh viên")]
    [Display(Name = "Sinh viên")]
    public int MaSinhVien { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn bài thi")]
    [Display(Name = "Bài thi")]
    public int MaBaiThi { get; set; }

    [Display(Name = "Ngày nhập")]
    public DateTime NgayNhap { get; set; } = DateTime.Now;

    public List<DiemCauHoiInputViewModel> DiemCauHoi { get; set; } = [];
    public List<SelectListItem> SinhVienOptions { get; set; } = [];
    public List<SelectListItem> BaiThiOptions { get; set; } = [];
}

public class DiemCauHoiInputViewModel
{
    public int MaCauHoi { get; set; }
    public string NoiDung { get; set; } = string.Empty;
    public string MaCDR { get; set; } = string.Empty;
    public decimal DiemToiDa { get; set; }

    [Range(0, 100, ErrorMessage = "Điểm phải nằm trong khoảng hợp lệ")]
    public decimal DiemDat { get; set; }
}