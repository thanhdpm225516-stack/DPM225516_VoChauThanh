// 5️⃣ Product – kết quả cuối cùng
class BuaAn
{
    private List<string> _monAn = new List<string>();

    public void ThemMon(string mon)
    {
        _monAn.Add(mon);
    }

    public void HienThi()
    {
        Console.WriteLine("\n💡 Bữa ăn gồm:");
        foreach (var mon in _monAn)
            Console.WriteLine(" - " + mon);
    }
}