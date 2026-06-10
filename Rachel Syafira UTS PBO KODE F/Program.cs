using System;

abstract class PinjamBuku
{
    private string namaAnggota;
    private string idAnggota;
    private string judulBuku;
    public PinjamBuku(string namaAnggota, string idAnggota, string judulBuku)
    {
        this.namaAnggota = namaAnggota;
        this.idAnggota = idAnggota;
        this.judulBuku = judulBuku;
    }
    public string NamaAnggota
    {
        get { return namaAnggota; }
        set { namaAnggota = value; }
    }
    public string IdAnggota
    {
        get { return idAnggota; }
        set { idAnggota = value; }
    }
    public string JudulBuku
    {
        get { return judulBuku; }
        set { judulBuku = value; }
    }
    public void TampilInfo()
    {
        Console.WriteLine("Anggota: " + namaAnggota +
                          " | ID: " + idAnggota +
                          " | Buku: " + judulBuku);
    }
    public abstract double HitungBiayaPinjam(int lamaHari);
}

class BukuReguler : PinjamBuku
{
    private double biayaPerHari;
    public BukuReguler(string namaAnggota, string idAnggota,
                       string judulBuku, double biayaPerHari)
        : base(namaAnggota, idAnggota, judulBuku)
    {
        this.biayaPerHari = biayaPerHari;
    }
    public override double HitungBiayaPinjam(int lamaHari)
    {
        return lamaHari * biayaPerHari;
    }
}

class BukuReferensi : PinjamBuku
{
    private double biayaPerHari;
    private double biayaAsuransi;
    public BukuReferensi(string namaAnggota, string idAnggota,
                         string judulBuku, double biayaPerHari,
                         double biayaAsuransi)
        : base(namaAnggota, idAnggota, judulBuku)
    {
        this.biayaPerHari = biayaPerHari;
        this.biayaAsuransi = biayaAsuransi;
    }
    public override double HitungBiayaPinjam(int lamaHari)
    {
        return (lamaHari * biayaPerHari) + biayaAsuransi;
    }
}

class Program
{
    static void Main(string[] args)
    {
        BukuReferensi bf = new BukuReferensi("Rachel", "A102", "The Alchemist", 10000, 0);

        bf.TampilInfo();
        Console.WriteLine("Total Biaya: Rp " +
                          bf.HitungBiayaPinjam(5));
        Console.WriteLine("1. Referensi | 5 hari | 15-10-2025");
    }
}
