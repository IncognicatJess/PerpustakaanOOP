using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PerpustakaanOOP.Models
{
    class Petugas : Orang
    {
        public string IdPetugas { get; set; }

        public Petugas(string nama, string alamat, string id)
            : base(nama, alamat)
        {
            IdPetugas = id;
        }

        public override void CetakInfo()
        {
            Console.WriteLine($"[Petugas] {Nama}, ID: {IdPetugas}, Alamat: {Alamat}");
        }
    }
}

