using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PerpustakaanOOP.Models
{
    class Anggota : Orang
    {
        public string IdAnggota { get; set; }

        public Anggota(string nama, string alamat, string id)
            : base(nama, alamat)
        {
            IdAnggota = id;
        }

        // Override
        public override void CetakInfo()
        {
            Console.WriteLine($"[Anggota] {Nama}, ID: {IdAnggota}, Alamat: {Alamat}");
        }
    }
}