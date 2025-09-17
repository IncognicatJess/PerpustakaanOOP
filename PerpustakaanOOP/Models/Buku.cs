using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PerpustakaanOOP.Models
{
    class Buku
    {
        private string judul;
        private string penulis;
        private int stok;

        public string Judul { get => judul; set => judul = value; }
        public string Penulis { get => penulis; set => penulis = value; }
        public int Stok { get => stok; set => stok = value; }

        // Constructor
        public Buku(string judul, string penulis, int stok)
        {
            this.judul = judul;
            this.penulis = penulis;
            this.stok = stok;
        }

        // Overloading
        public void CetakInfo()
        {
            Console.WriteLine($"Judul: {Judul}, Penulis: {Penulis}");
        }

        public void CetakInfo(bool tampilStok)
        {
            Console.WriteLine($"Judul: {Judul}, Penulis: {Penulis}, Stok: {Stok}");
        }
    }
}
