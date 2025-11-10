using Modul4_GudangOOP.Models;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SISTEM GUDANG OOP (Modul 4: Abstract Class vs Interface) ===\n");

        // --- Objek Barang biasa (dari modul 2) ---
        Barang b1 = new Barang("BRG001", "Karton", 120, "Kemasan");
        Barang b2 = new Barang("BRG002", "BubbleWrap", 40, "Pelindung");

        // --- Objek BarangElektronik (baru di modul 3) ---
        BarangElektronik e1 = new BarangElektronik("ELK001", "Timbangan", 15, "Elektronik", 50);
        BarangElektronik e2 = new BarangElektronik("ELK002", "Scanner", 10, "Elektronik", 25);

        // --- Polymorphism: semua bisa dimasukkan ke array Barang ---
        Barang[] daftarBarang = { b1, b2, e1, e2 };

        // --- Tampilkan data semua barang ---
        Console.WriteLine($"{"Kode",-10} | {"Nama Barang",-15} | {"Stok",-5} | {"Kategori",-10} | Info Tambahan");
        Console.WriteLine(new string('-', 75));

        foreach (var barang in daftarBarang)
        {
            barang.TampilkanInfo(); // Akan otomatis pilih versi sesuai jenis objek
            Console.WriteLine($"Status: {barang.Status}\n");
        }

        Console.WriteLine("=== Program Selesai ===");
    }
}
