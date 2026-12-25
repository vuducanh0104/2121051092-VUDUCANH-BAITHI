using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Data;
using MyFirstMVC.Models;
using MyFirstMVC.ViewModels;

namespace MyFirstMVC.Services;

public class KetQuaThiService
{
    private readonly QuanLyKetQuaContext _context;

    public KetQuaThiService(QuanLyKetQuaContext context)
    {
        _context = context;
    }

    public async Task<(decimal TongDiem, string TrangThai)> TinhKetQuaAsync(
        int maBaiThi,
        IEnumerable<DiemCauHoiInputViewModel> diemCauHoi)
    {
        var cauHoi = await _context.CauHoi
            .Where(x => x.MaBaiThi == maBaiThi)
            .ToListAsync();

        var inputs = diemCauHoi.ToList();
        decimal tongDiem = 0;
        foreach (var question in cauHoi)
        {
            var input = inputs.FirstOrDefault(x => x.MaCauHoi == question.MaCauHoi);
            if (input is null)
            {
                throw new InvalidOperationException($"Thiếu điểm cho câu hỏi {question.MaCauHoi}.");
            }

            if (input.DiemDat < 0 || input.DiemDat > question.DiemToiDa)
            {
                throw new InvalidOperationException($"Điểm câu hỏi {question.MaCauHoi} không hợp lệ.");
            }

            tongDiem += input.DiemDat;
        }

        var baiThi = await _context.BaiThi.FindAsync(maBaiThi)
            ?? throw new InvalidOperationException("Không tìm thấy bài thi.");
        var tyLe = baiThi.TongDiem == 0 ? 0 : tongDiem * 100 / baiThi.TongDiem;
        return (tongDiem, tyLe >= 50 ? "Đạt" : "Chưa đạt");
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var allResults = await _context.KetQuaThi
            .Include(x => x.SinhVien)
            .Include(x => x.BaiThi)
            .ToListAsync();

        var cdrRows = await _context.DiemCauHoi
            .Include(x => x.CauHoi).ThenInclude(x => x!.ChuanDauRa)
            .Include(x => x.KetQuaThi)
            .ToListAsync();

        var cdrAttainment = cdrRows
            .Where(x => x.CauHoi?.ChuanDauRa is not null)
            .GroupBy(x => x.CauHoi!.MaChuanDauRa)
            .Select(group =>
            {
                var cdr = group.First().CauHoi!.ChuanDauRa!;
                var achieved = group.Sum(x => x.DiemDat);
                var maximum = group.Sum(x => x.CauHoi!.DiemToiDa);
                return new CdrAttainmentViewModel
                {
                    MaCDR = cdr.MaCDR,
                    TenChuanDauRa = cdr.TenChuanDauRa,
                    TyLeDat = maximum == 0 ? 0 : Math.Round(achieved * 100 / maximum, 1),
                    MucDoCanDat = cdr.MucDoDat
                };
            })
            .OrderBy(x => x.MaCDR)
            .ToList();

        return new DashboardViewModel
        {
            TongSinhVien = await _context.SinhVien.CountAsync(),
            TongBaiThi = await _context.BaiThi.CountAsync(),
            TongKetQua = allResults.Count,
            SoKetQuaDat = allResults.Count(x => x.TrangThai == "Đạt"),
            CdrAttainment = cdrAttainment,
            KetQuaGanDay = allResults
                .OrderByDescending(x => x.NgayNhap)
                .Take(5)
                .Select(x => new KetQuaGanDayViewModel
                {
                    MaKetQuaThi = x.MaKetQuaThi,
                    SinhVien = x.SinhVien?.HoTen ?? "",
                    BaiThi = x.BaiThi?.TenBaiThi ?? "",
                    TongDiem = x.TongDiem,
                    TrangThai = x.TrangThai
                }).ToList()
        };
    }

    public async Task<KetQuaThiDetailsViewModel> GetDetailsAsync(int id)
    {
        var result = await _context.KetQuaThi
            .Include(x => x.SinhVien)
            .Include(x => x.BaiThi).ThenInclude(x => x!.MonHoc)
            .Include(x => x.DiemCauHoi).ThenInclude(x => x.CauHoi).ThenInclude(x => x!.ChuanDauRa)
            .FirstOrDefaultAsync(x => x.MaKetQuaThi == id)
            ?? throw new InvalidOperationException("Không tìm thấy kết quả thi.");

        var cdrResults = result.DiemCauHoi
            .Where(x => x.CauHoi?.ChuanDauRa is not null)
            .GroupBy(x => x.CauHoi!.MaChuanDauRa)
            .Select(group =>
            {
                var cdr = group.First().CauHoi!.ChuanDauRa!;
                var achieved = group.Sum(x => x.DiemDat);
                var maximum = group.Sum(x => x.CauHoi!.DiemToiDa);
                return new CdrResultViewModel
                {
                    MaCDR = cdr.MaCDR,
                    TenChuanDauRa = cdr.TenChuanDauRa,
                    TyLeDat = maximum == 0 ? 0 : Math.Round(achieved * 100 / maximum, 1),
                    MucDoCanDat = cdr.MucDoDat
                };
            }).ToList();

        return new KetQuaThiDetailsViewModel
        {
            MaKetQuaThi = result.MaKetQuaThi,
            SinhVien = result.SinhVien?.HoTen ?? "",
            Lop = result.SinhVien?.Lop ?? "",
            BaiThi = result.BaiThi?.TenBaiThi ?? "",
            MonHoc = result.BaiThi?.MonHoc?.TenMonHoc ?? "",
            NgayThi = result.BaiThi?.NgayThi ?? DateTime.MinValue,
            TongDiem = result.TongDiem,
            TrangThai = result.TrangThai,
            CdrResults = cdrResults
        };
    }
}