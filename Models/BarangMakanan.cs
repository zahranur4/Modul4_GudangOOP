using System;

namespace Modul4_GudangOOP.Models
{
    public class BarangMakanan : ItemGudang, IPeriksaKadaluarsa
    {
        public DateTime TanggalKadaluarsa { get; set; }

        public BarangMakanan(string kode, string nama, DateTime kadaluarsa)
            : base(kode, nama)
        {
            TanggalKadaluarsa = kadaluarsa;
        }

        public override string EvaluasiResiko()
        {
            return "Perlu suhu penyimpanan stabil.";
        }

        public bool ApakahKadaluarsa()
        {
            // Cek apakah tanggal kadaluarsa sudah lewat dari hari ini
            return TanggalKadaluarsa < DateTime.Today;
        }
    }
}
