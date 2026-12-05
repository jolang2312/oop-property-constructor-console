using System;

class Barang
{
    public string Nama { get; set; }
    public decimal Harga { get; set; }
    public int Jumlah { get; set; }

    public Barang(string nama, decimal harga)
    {
        Nama = nama;
        Harga = harga;
    }

    public decimal HitungSubtotal()
    {
        return Harga * Jumlah;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("==============================");
        Console.WriteLine("        cofee kanesa");
        Console.WriteLine("==============================");

        Console.WriteLine("1. chocoolate ice - Rp20000");
        Console.WriteLine("2. matcha     - Rp18000");
        Console.WriteLine("3. expresso  - Rp20000");
        Console.WriteLine("4. capucinoo   - Rp16000");

        Console.WriteLine();

        Console.Write("pilih menu: ");
        int pilihan = Convert.ToInt32(Console.ReadLine());

        Barang barang;

        switch (pilihan)
        {
            case 1:
                barang = new Barang("chocoolate ice", 20000);
                break;

            case 2:
                barang = new Barang("matcha", 18000);
                break;

            case 3:
                barang = new Barang("expresso", 20000);
                break;

            case 4:
                barang = new Barang("capucinoo", 16000);
                break;

            default:
                Console.WriteLine("menu tidak ada!");
                return;
        }

        Console.Write("masukkkan jumlah beli: ");
        barang.Jumlah = Convert.ToInt32(Console.ReadLine());

        decimal total = barang.HitungSubtotal();

        Console.WriteLine();
        Console.WriteLine("==============================");
        Console.WriteLine("           STRUK");
        Console.WriteLine("==============================");

        Console.WriteLine("Nama     : " + barang.Nama);
        Console.WriteLine("Harga    : Rp" + barang.Harga);
        Console.WriteLine("Jumlah   : " + barang.Jumlah);
        Console.WriteLine("Total    : Rp" + total);

        Console.WriteLine();

        Console.Write("uang bayar: Rp");
        decimal bayar = Convert.ToDecimal(Console.ReadLine());

        if (bayar >= total)
        {
            decimal kembalian = bayar - total;

            Console.WriteLine("kembalian : Rp" + kembalian);
        }
        else
        {
            Console.WriteLine("uang tidak cukup!");
        }

        Console.ReadLine();
    }                                   .
}