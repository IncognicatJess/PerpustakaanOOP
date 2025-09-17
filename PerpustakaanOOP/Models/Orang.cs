using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PerpustakaanOOP.Models
{
    internal class Orang
    {
        // Encapsulation: field private, akses lewat property
        private string nama;
        private string alamat;

        public string Nama { get => nama; set => nama = value; }
        public string Alamat { get => alamat; set => alamat = value; }

        // Constructor
        public Orang(string nama, string alamat)
        {
            this.nama = nama;
            this.alamat = alamat;
        }

        // Virtual method → bisa dioverride di subclass
        public virtual void CetakInfo()
        {
            Console.WriteLine($"Nama: {nama}, Alamat: {alamat}");
        }
    }
}
