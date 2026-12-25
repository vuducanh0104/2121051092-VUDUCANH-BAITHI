namespace MyFirstMVC.Services;

public sealed record AuthAccount(
    string Username,
    string DisplayName,
    string Role,
    int? MaSinhVien = null);

public sealed class AuthService
{
    public AuthAccount? Authenticate(string username, string password)
    {
        if (username == "giaovien" && password == "123456")
        {
            return new AuthAccount(username, "Giáo viên", "GiaoVien");
        }

        if (username == "sinhvien" && password == "123456")
        {
            return new AuthAccount(username, "Sinh viên Nguyễn Minh Anh", "SinhVien", 1);
        }

        return null;
    }
}
