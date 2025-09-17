using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using PerpustakaanOOP.Models;

class Program
{
    static void Main(string[] args)
    {
        Anggota a1 = new Anggota("Budi", "Jakarta", "A001");
        Petugas p1 = new Petugas("Ani", "Bandung", "P001");
        Buku b1 = new Buku("Belajar C#", "Joko", 5);

        a1.CetakInfo();
        p1.CetakInfo();
        b1.CetakInfo(true);

        Peminjaman pinjam1 = new Peminjaman(a1, b1);
        pinjam1.CetakDetail();

        Console.ReadLine();
    }
}

