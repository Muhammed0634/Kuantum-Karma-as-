using System;
using System.Collections.Generic;

// KuantumCokusuException adında bir hata sınıfı yazın.
public class KuantumCokusuException : Exception
{
    // Hatanın mesajında patlayan nesnenin ID'si yazmalıdır.
    public KuantumCokusuException(string id) 
        : base($"{id} patladi!") { }
}

// Sadece tehlikeli olanlar için IKritik arayüzünü (interface) oluşturun.
public interface IKritik
{
    // Metot: AcilDurumSogutmasi()
    void AcilDurumSogutmasi();
}

// Tüm nesnelerin atası olan KuantumNesnesi adında soyut (abstract) bir sınıf tasarlayın.
public abstract class KuantumNesnesi
{
    // ID (string): Nesnenin kimliği.
    public string ID { get; set; }

    // TehlikeSeviyesi (int): 1-10 arası bir sayı.
    public int TehlikeSeviyesi { get; set; }

    private double _stabilite;

    // Kapsülleme (Encapsulation) kullanarak 100'den büyük veya 0'dan küçük girilmesini engelleyin.
    public double Stabilite
    {
        get { return _stabilite; }
        set
        {
            _stabilite = value;
            if (_stabilite > 100) _stabilite = 100;

            // Bir nesnenin stabilitesi 0 veya altına düştüğünde sistem bu hatayı fırlatmalı.
            if (_stabilite <= 0)
            {
                _stabilite = 0;
                throw new KuantumCokusuException(ID);
            }
        }
    }

    // AnalizEt(): Soyut (abstract) metot.
    public abstract void AnalizEt();

    // DurumBilgisi(): Nesnenin ID'sini ve o anki stabilitesini string olarak döndüren metot.
    public string DurumBilgisi()
    {
        return $"ID: {ID} | Stabilite: {Stabilite}";
    }
}

// VeriPaketi: Sıradan, güvenli veridir. IKritik değildir.
public class VeriPaketi : KuantumNesnesi
{
    // AnalizEt() çalıştığında: Stabilite sadece 5 birim düşer. Ekrana "Veri içeriği okundu." yazar.
    public override void AnalizEt()
    {
        Stabilite -= 5;
        Console.WriteLine("Veri içeriği okundu.");
    }
}

// KaranlikMadde: Tehlikelidir! IKritik arayüzünü uygular.
public class KaranlikMadde : KuantumNesnesi, IKritik
{
    // AnalizEt() çalıştığında: Stabilite 15 birim düşer.
    public override void AnalizEt()
    {
        Stabilite -= 15;
    }

    // AcilDurumSogutmasi(): Stabiliteyi yeniler.
    // Bu metot çağrıldığında nesnenin stabilitesi +50 artar.
    public void AcilDurumSogutmasi()
    {
        Stabilite += 50;
    }
}

// AntiMadde: Çok Tehlikelidir! IKritik arayüzünü uygular.
public class AntiMadde : KuantumNesnesi, IKritik
{
    // Her işlemde stabilitesi 25 birim düşer.
    // Eğer analiz edilirse "Evrenin dokusu titriyor..." diye uyarı verir.
    public override void AnalizEt()
    {
        Stabilite -= 25;
        Console.WriteLine("Evrenin dokusu titriyor...");
    }

    public void AcilDurumSogutmasi()
    {
        Stabilite += 50;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Generic List: Nesneleri saklamak için List<KuantumNesnesi> kullanın.
        List<KuantumNesnesi> envanter = new List<KuantumNesnesi>();
        Random rnd = new Random();

        try
        {
            // Program Main metodunda sonsuz bir döngü (while) içinde çalışmalıdır.
            while (true)
            {
                // KUANTUM AMBARI KONTROL PANELİ
                Console.WriteLine("\nKUANTUM AMBARI KONTROL PANELİ");
                Console.WriteLine("1. Yeni Nesne Ekle");
                Console.WriteLine("2. Tüm Envanteri Listele");
                Console.WriteLine("3. Nesneyi Analiz Et");
                Console.WriteLine("4. Acil Durum Soğutmasi Yap");
                Console.WriteLine("5. Çikiş");
                Console.Write("Seçiminiz: "); // 
                
                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    // Rastgele Veri/Karanlık Madde/Anti Madde üretir.
                    int tur = rnd.Next(1, 4);
                    KuantumNesnesi yeni = null;

                    if (tur == 1) yeni = new VeriPaketi { ID = "VP" + rnd.Next(100), Stabilite = 50, TehlikeSeviyesi = 1 };
                    else if (tur == 2) yeni = new KaranlikMadde { ID = "KM" + rnd.Next(100), Stabilite = 70, TehlikeSeviyesi = 5 };
                    else yeni = new AntiMadde { ID = "AM" + rnd.Next(100), Stabilite = 90, TehlikeSeviyesi = 10 };

                    envanter.Add(yeni);
                    Console.WriteLine("Nesne eklendi: " + yeni.ID);
                }
                else if (secim == "2")
                {
                    // Polimorfizm: Listeleme yaparken döngü içinde hepsinin DurumBilgisi() metodunu çağırın.
                    foreach (var nesne in envanter)
                    {
                        Console.WriteLine(nesne.DurumBilgisi());
                    }
                }
                else if (secim == "3")
                {
                    // Nesneyi Analiz Et (ID isteyerek)
                    Console.Write("ID Giriniz: ");
                    string id = Console.ReadLine();
                    var nesne = envanter.Find(x => x.ID == id);
                    if (nesne != null) nesne.AnalizEt();
                }
                else if (secim == "4")
                {
                    // Acil Durum Soğutması Yap (Sadece IKritik olanlar için!)
                    Console.Write("ID Giriniz: ");
                    string id = Console.ReadLine();
                    var nesne = envanter.Find(x => x.ID == id);

                    if (nesne != null)
                    {
                        // IKritik olup olmadığını (is veya as anahtar kelimesi ile) kontrol edin.
                        if (nesne is IKritik kritikNesne)
                        {
                            kritikNesne.AcilDurumSogutmasi();
                            Console.WriteLine("Soğutma başarili.");
                        }
                        else
                        {
                            // Eğer sıradan bir VeriPaketi ise "Bu nesne soğutulamaz!" hatası verin.
                            Console.WriteLine("Bu nesne soğutulamaz!");
                        }
                    }
                }
                else if (secim == "5") break;
            }
        }
        // Game Over: Eğer herhangi bir işlem sırasında KuantumCokusuException yakalanırsa (try-catch)
        catch (KuantumCokusuException ex)
        {
            // Ekrana büyük harflerle "SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR..." yazıp programı sonlandırın.
            Console.WriteLine("\nSİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
        }
    }
}   