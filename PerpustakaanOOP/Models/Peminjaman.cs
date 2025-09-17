using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PerpustakaanOOP.Models
{
    class Peminjaman
    {
        public Anggota Peminjam { get; set; }
        public Buku BukuPinjaman { get; set; }
        public DateTime TanggalPinjam { get; set; }
        public DateTime TanggalKembali { get; set; }

        public Peminjaman(Anggota anggota, Buku buku)
        {
            Peminjam = anggota;
            BukuPinjaman = buku;
            TanggalPinjam = DateTime.Now;
            TanggalKembali = TanggalPinjam.AddDays(7);
        }

        public void CetakDetail()
        {
            Console.WriteLine($"{Peminjam.Nama} meminjam {BukuPinjaman.Judul}");
            Console.WriteLine($"Tanggal Pinjam: {TanggalPinjam}");
            Console.WriteLine($"Tanggal Kembali: {TanggalKembali}");
        }
    }
}

