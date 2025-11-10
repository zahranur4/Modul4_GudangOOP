namespace Modul4_GudangOOP.Models;

public class BarangElektronik : Barang
{
    public int DayaListrik { get; set; }

    public BarangElektronik(string kode, string nama, int stok, string kategori, int daya)
        : base(kode, nama, stok, kategori)
    {
        DayaListrik = daya;
    }

    // 🔹 Override method dari class Barang
    public override void TampilkanInfo()
    {
        Console.WriteLine($"[{KodeBarang}] {NamaBarang} - Stok: {JumlahStok}, Kategori: {Kategori}, Daya: {DayaListrik} Watt");
    }
}
