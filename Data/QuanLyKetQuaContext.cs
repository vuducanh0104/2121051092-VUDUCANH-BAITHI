using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Models;

namespace MyFirstMVC.Data;

public class QuanLyKetQuaContext : DbContext
{
    public QuanLyKetQuaContext(DbContextOptions<QuanLyKetQuaContext> options) : base(options) { }

    public DbSet<SinhVien> SinhVien => Set<SinhVien>();
    public DbSet<MonHoc> MonHoc => Set<MonHoc>();
    public DbSet<ChuanDauRa> ChuanDauRa => Set<ChuanDauRa>();
    public DbSet<BaiThi> BaiThi => Set<BaiThi>();
    public DbSet<CauHoi> CauHoi => Set<CauHoi>();
    public DbSet<DiemCauHoi> DiemCauHoi => Set<DiemCauHoi>();
    public DbSet<KetQuaThi> KetQuaThi => Set<KetQuaThi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SinhVien>().HasKey(x => x.MaSinhVien);
        modelBuilder.Entity<MonHoc>().HasKey(x => x.MaMonHoc);
        modelBuilder.Entity<ChuanDauRa>().HasKey(x => x.MaChuanDauRa);
        modelBuilder.Entity<BaiThi>().HasKey(x => x.MaBaiThi);
        modelBuilder.Entity<CauHoi>().HasKey(x => x.MaCauHoi);
        modelBuilder.Entity<DiemCauHoi>().HasKey(x => x.MaDiemCauHoi);
        modelBuilder.Entity<KetQuaThi>().HasKey(x => x.MaKetQuaThi);

        modelBuilder.Entity<ChuanDauRa>()
            .HasOne(x => x.MonHoc).WithMany(x => x.ChuanDauRa)
            .HasForeignKey(x => x.MaMonHoc).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BaiThi>()
            .HasOne(x => x.MonHoc).WithMany(x => x.BaiThi)
            .HasForeignKey(x => x.MaMonHoc).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CauHoi>()
            .HasOne(x => x.BaiThi).WithMany(x => x.CauHoi)
            .HasForeignKey(x => x.MaBaiThi).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CauHoi>()
            .HasOne(x => x.ChuanDauRa).WithMany(x => x.CauHoi)
            .HasForeignKey(x => x.MaChuanDauRa).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<KetQuaThi>()
            .HasOne(x => x.SinhVien).WithMany(x => x.KetQuaThi)
            .HasForeignKey(x => x.MaSinhVien).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<KetQuaThi>()
            .HasOne(x => x.BaiThi).WithMany(x => x.KetQuaThi)
            .HasForeignKey(x => x.MaBaiThi).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DiemCauHoi>()
            .HasOne(x => x.KetQuaThi).WithMany(x => x.DiemCauHoi)
            .HasForeignKey(x => x.MaKetQuaThi).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DiemCauHoi>()
            .HasOne(x => x.CauHoi).WithMany(x => x.DiemCauHoi)
            .HasForeignKey(x => x.MaCauHoi).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DiemCauHoi>()
            .HasIndex(x => new { x.MaKetQuaThi, x.MaCauHoi }).IsUnique();

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SinhVien>().HasData(
            new SinhVien { MaSinhVien = 1, HoTen = "Nguyễn Minh Anh", Lop = "CNTT-K18", Email = "anh.nguyen@example.edu.vn" },
            new SinhVien { MaSinhVien = 2, HoTen = "Trần Quốc Bảo", Lop = "CNTT-K18", Email = "bao.tran@example.edu.vn" },
            new SinhVien { MaSinhVien = 3, HoTen = "Lê Thu Hà", Lop = "CNTT-K19", Email = "ha.le@example.edu.vn" });

        modelBuilder.Entity<MonHoc>().HasData(
            new MonHoc { MaMonHoc = 1, MaMon = "INT3306", TenMonHoc = "Phát triển ứng dụng web", SoTinChi = 3 },
            new MonHoc { MaMonHoc = 2, MaMon = "INT3401", TenMonHoc = "Cơ sở dữ liệu", SoTinChi = 3 });

        modelBuilder.Entity<ChuanDauRa>().HasData(
            new ChuanDauRa { MaChuanDauRa = 1, MaMonHoc = 1, MaCDR = "CDR1", TenChuanDauRa = "Thiết kế kiến trúc ứng dụng", MoTa = "Phân tích và thiết kế kiến trúc MVC.", MucDoDat = 50 },
            new ChuanDauRa { MaChuanDauRa = 2, MaMonHoc = 1, MaCDR = "CDR2", TenChuanDauRa = "Xây dựng chức năng web", MoTa = "Cài đặt chức năng an toàn và đúng nghiệp vụ.", MucDoDat = 50 },
            new ChuanDauRa { MaChuanDauRa = 3, MaMonHoc = 2, MaCDR = "CDR1", TenChuanDauRa = "Thiết kế cơ sở dữ liệu", MoTa = "Chuẩn hóa và thiết kế lược đồ dữ liệu.", MucDoDat = 50 });

        modelBuilder.Entity<BaiThi>().HasData(
            new BaiThi { MaBaiThi = 1, MaMonHoc = 1, TenBaiThi = "Giữa kỳ - Ứng dụng web", NgayThi = new DateTime(2026, 10, 15), HinhThuc = "Thực hành", TongDiem = 10 },
            new BaiThi { MaBaiThi = 2, MaMonHoc = 2, TenBaiThi = "Cuối kỳ - Cơ sở dữ liệu", NgayThi = new DateTime(2026, 11, 20), HinhThuc = "Tự luận", TongDiem = 10 });

        modelBuilder.Entity<CauHoi>().HasData(
            new CauHoi { MaCauHoi = 1, MaBaiThi = 1, MaChuanDauRa = 1, NoiDung = "Vẽ và giải thích kiến trúc MVC", DiemToiDa = 4 },
            new CauHoi { MaCauHoi = 2, MaBaiThi = 1, MaChuanDauRa = 2, NoiDung = "Cài đặt luồng CRUD hoàn chỉnh", DiemToiDa = 6 },
            new CauHoi { MaCauHoi = 3, MaBaiThi = 2, MaChuanDauRa = 3, NoiDung = "Thiết kế lược đồ và chuẩn hóa dữ liệu", DiemToiDa = 10 });

        modelBuilder.Entity<KetQuaThi>().HasData(
            new KetQuaThi { MaKetQuaThi = 1, MaSinhVien = 1, MaBaiThi = 1, NgayNhap = new DateTime(2026, 10, 16), TongDiem = 8.5m, TrangThai = "Đạt" },
            new KetQuaThi { MaKetQuaThi = 2, MaSinhVien = 2, MaBaiThi = 1, NgayNhap = new DateTime(2026, 10, 17), TongDiem = 4.5m, TrangThai = "Chưa đạt" });

        modelBuilder.Entity<DiemCauHoi>().HasData(
            new DiemCauHoi { MaDiemCauHoi = 1, MaKetQuaThi = 1, MaCauHoi = 1, DiemDat = 3.5m },
            new DiemCauHoi { MaDiemCauHoi = 2, MaKetQuaThi = 1, MaCauHoi = 2, DiemDat = 5m },
            new DiemCauHoi { MaDiemCauHoi = 3, MaKetQuaThi = 2, MaCauHoi = 1, DiemDat = 2m },
            new DiemCauHoi { MaDiemCauHoi = 4, MaKetQuaThi = 2, MaCauHoi = 2, DiemDat = 2.5m });
    }
}