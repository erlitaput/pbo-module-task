using System.Reflection.Metadata.Ecma335;
using System.Xml.Serialization;

namespace tugas_pbo
{
    class Kendaraan
    {
        public string nama;
        public int kecepatan;

        public Kendaraan(string nama, int kecepatan)
        {
            this.nama = nama;
            this.kecepatan = kecepatan;
        }

        public virtual void Bergerak()
        {
            Console.WriteLine($"Kendaraan {nama} bergerak ke segala arah");
        }

        public virtual void InfoKendaraan()
        {
            Console.WriteLine($"Nama Kendaraan: {nama}");
            Console.WriteLine($"Kecepatan: {kecepatan} km/h");
        }
    }

    class Darat : Kendaraan
    {
        public int jumlahRoda;

        public Darat(string nama, int kecepatan, int jumlahRoda) : base(nama, kecepatan)
        {
            this.jumlahRoda = jumlahRoda;
        }
        public void HitungRoda()
        {
            Console.WriteLine($"Kendaraan darat {nama} memiliki {jumlahRoda} roda.");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"Kendaraan darat {nama} bergerak membelah jalanan");
        }
        public override void InfoKendaraan()
        {
            base.InfoKendaraan();
            Console.WriteLine($"Jumlah Roda: {jumlahRoda} roda");
        }
    }
    class Air : Kendaraan
    {
        public string jenisAir;
        public Air(string nama, int kecepatan, string jenisAir) : base(nama, kecepatan)
        {
            this.jenisAir = jenisAir;
        }
        public void CekKondisiAir()
        {
            Console.WriteLine($"Kendaraan air {nama} berada di {jenisAir}.");
        }
        public override void Bergerak()
        {
            Console.WriteLine($"Kendaraan air {nama} bergerak dengan kecepatan {kecepatan} km/h ");
        }
    }

    class Mobil : Darat
    {
        public Mobil(int jumlahRoda, string nama, int kecepatan) : base(nama, kecepatan, jumlahRoda)
        { }
        public void Klakson()
        {
            Console.WriteLine($"Mobil {nama} memiliki {jumlahRoda} roda membunyikan klakson tin tin");
        }
    }

    class Motor : Darat
    {
        public Motor(int jumlahRoda, string nama, int kecepatan) : base(nama, kecepatan, jumlahRoda)
        { }
        public void GasPol()
        {
            Console.WriteLine($"Motor {nama} melaju dengan kecepatan {kecepatan} km/h.");
        }
    }

    class Kapal : Air
    {
        public Kapal(string jenisAir, string nama, int kecepatan) : base(nama, kecepatan, jenisAir)
        { }
        public void Berlayar()
        {
            Console.WriteLine($"Kapal {nama} sedang berlayar di {jenisAir} dengan kecepatan {kecepatan}.");
        }
    }
    class Perahu : Air
    {
        public Perahu(string jenisAir, string nama, int kecepatan) : base(nama, kecepatan, jenisAir)
        { }
        public void Dayung()
        {
            Console.WriteLine($"Perahu {nama} di dayung beberapa orang dengan kecepatan {kecepatan} km/h mengarungi {jenisAir}");
        }
    }

    class Garasi
    {
        public List<Kendaraan> koleksiKendaraan = new List<Kendaraan>();

        public void TambahKendaraan(Kendaraan kendaraan)
        {
            koleksiKendaraan.Add(kendaraan);
            Console.WriteLine($"Kendaraan {kendaraan.nama} ditambahkan ke garasi.");
        }

        public void TampilkanKendaraan()
        {
            Console.WriteLine("### Daftar Kendaraan ###");
            if (koleksiKendaraan.Count == 0)
            {
                Console.WriteLine("Garasi kosong.");
                return;
            }

            foreach (Kendaraan vehicle in koleksiKendaraan)
            {
                Console.WriteLine($"Nama: {vehicle.nama}, Kecepatan : {vehicle.kecepatan} km/h");
            }
            Console.WriteLine("______________________________________________________");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Garasi garasi = new Garasi();
            Mobil mobil1 = new Mobil(4, "Toyota", 120);
            Motor motor1 = new Motor(2, "Honda", 100);
            Kapal kapal1 = new Kapal("laut", "Kapal Pesiar", 80);
            Perahu perahu1 = new Perahu("sungai", "Perahu Nelayan", 30);
            Kendaraan vehicle = new Motor(2, "Yamaha", 90);
            garasi.TambahKendaraan(mobil1);
            garasi.TambahKendaraan(motor1);
            garasi.TambahKendaraan(kapal1);
            garasi.TambahKendaraan(perahu1);
            garasi.TambahKendaraan(vehicle);
            garasi.TampilkanKendaraan();

            Console.WriteLine("### Informasi Kendaraan ###");
            mobil1.InfoKendaraan();
            Console.WriteLine("______________________________________________________");

            Console.WriteLine("### Demontrasi Polimorfisme (Bergerak) ###");
            foreach (Kendaraan k in garasi.koleksiKendaraan)
            {
                k.Bergerak();
            }
            Console.WriteLine("______________________________________________________");

            Console.WriteLine("### Method Khusus ###");
            mobil1.Klakson();
            motor1.GasPol();
            kapal1.Berlayar();
            perahu1.Dayung();
            Console.WriteLine("______________________________________________________");

            Console.WriteLine("tekan enter untuk keluar");
            Console.ReadLine();
            

        }
    }
}
