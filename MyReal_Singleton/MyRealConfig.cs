// -----------------------------
// 1️⃣ Singleton – cấu hình hệ thống MyReal
// -----------------------------
public class MyRealConfig
{
    private static MyRealConfig instance;

    // Các thuộc tính cấu hình
    public string AppName { get; private set; }
    public string Version { get; private set; }

    // Constructor protected để không thể tạo bên ngoài
    protected MyRealConfig()
    {
        AppName = "MyReal";
        Version = "1.0.0";
    }

    // Lấy instance duy nhất
    public static MyRealConfig Instance()
    {
        if (instance == null)
        {
            instance = new MyRealConfig();
        }
        return instance;
    }

    // Phương thức hiển thị cấu hình
    public void ShowConfig()
    {
        Console.WriteLine($"Ứng dụng: {AppName}, Phiên bản: {Version}");
    }
}