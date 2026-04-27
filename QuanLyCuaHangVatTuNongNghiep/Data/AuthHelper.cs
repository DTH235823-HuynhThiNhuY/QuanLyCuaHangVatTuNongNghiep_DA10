using QuanLyCuaHangVatTuNongNghiep.Data;

public static class AuthHelper
{
    public static NhanVien CurrentUser;

    // Thêm hàm Login để gán giá trị cho CurrentUser
    public static void Login(NhanVien nv)
    {
        CurrentUser = nv;
    }

    private static string Role => CurrentUser?.QuyenHan?.Trim().ToLower();

    public static bool IsAdmin()
    {
        // Kiểm tra logic chuỗi khớp với database (quanly)
        return Role == "quanly";
    }

    public static bool IsBanHang()
    {
        return Role == "banhang";
    }

    public static bool IsThuNgan()
    {
        return Role == "thungan";
    }

    public static bool IsLoggedIn()
    {
        return CurrentUser != null;
    }

    // Hàm Logout để xóa session
    public static void Logout()
    {
        CurrentUser = null;
    }
}