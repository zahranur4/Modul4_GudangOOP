using System;

namespace Modul4_GudangOOP.Models
{
    public class Barang
    {
        public string KodeBarang { get; set; }
        public string NamaBarang { get; set; }
        public int JumlahStok { get; set; }
        public string Kategori { get; set; }

        // Tambahan
        public string Status
        {
            get
            {
                if (JumlahStok == 0)
                    return "Habis";
                else
                    return "Tersedia";
            }
        }

        public Barang(string kode, string nama, int stok, string kategori)
        {
            KodeBarang = kode;
            NamaBarang = nama;
            JumlahStok = stok;
            Kategori = kategori;
        }

        public virtual void TampilkanInfo()
        {
            Console.WriteLine($"[{KodeBarang}] {NamaBarang} - Stok: {JumlahStok}, Kategori: {Kategori}, Status: {Status}");
        }
    }
}
