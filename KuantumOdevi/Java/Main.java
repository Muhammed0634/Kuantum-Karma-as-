import java.util.ArrayList;
import java.util.List;
import java.util.Random;
import java.util.Scanner;

// KuantumCokusuException
class KuantumCokusuException extends RuntimeException {
    public KuantumCokusuException(String id) {
        // Patlayan nesnenin ID'si
        super(id + " patladi!");
    }
}

// IKritik Arayüzü
interface IKritik {
    void acilDurumSogutmasi();
}

// KuantumNesnesi Abstract Class
abstract class KuantumNesnesi {
    protected String id;
    protected double stabilite;
    protected int tehlikeSeviyesi;

    public KuantumNesnesi(String id, double stabilite, int tehlikeSeviyesi) {
        this.id = id;
        this.tehlikeSeviyesi = tehlikeSeviyesi;
        setStabilite(stabilite);
    }

    // Kapsülleme (Encapsulation)
    public void setStabilite(double value) {
        this.stabilite = value;
        if (this.stabilite > 100) this.stabilite = 100;
        
        // Stabilite 0 veya altına düşerse hata fırlat
        if (this.stabilite <= 0) {
            this.stabilite = 0;
            throw new KuantumCokusuException(this.id);
        }
    }

    public double getStabilite() { return stabilite; }
    public String getId() { return id; }

    // Soyut metot
    public abstract void analizEt();

    // DurumBilgisi metodu
    public String durumBilgisi() {
        return "ID: " + id + " | Stabilite: " + stabilite;
    }
}

// VeriPaketi
class VeriPaketi extends KuantumNesnesi {
    public VeriPaketi(String id) { super(id, 50, 1); }

    // Stabilite 5 düşer, mesaj yazar
    @Override
    public void analizEt() {
        setStabilite(stabilite - 5);
        System.out.println("Veri içeriği okundu.");
    }
}

// KaranlikMadde
class KaranlikMadde extends KuantumNesnesi implements IKritik {
    public KaranlikMadde(String id) { super(id, 70, 5); }

    // Stabilite 15 düşer
    @Override
    public void analizEt() {
        setStabilite(stabilite - 15);
    }

    // Stabilite +50 artar
    public void acilDurumSogutmasi() {
        setStabilite(stabilite + 50);
    }
}

// AntiMadde
class AntiMadde extends KuantumNesnesi implements IKritik {
    public AntiMadde(String id) { super(id, 90, 10); }

    // Stabilite 25 düşer, uyarı verir
    @Override
    public void analizEt() {
        setStabilite(stabilite - 25);
        System.out.println("Evrenin dokusu titriyor...");
    }

    public void acilDurumSogutmasi() {
        setStabilite(stabilite + 50);
    }
}

public class Main {
    public static void main(String[] args) {
        // List<KuantumNesnesi> (Java'da ArrayList)
        List<KuantumNesnesi> envanter = new ArrayList<>();
        Scanner scanner = new Scanner(System.in);
        Random rnd = new Random();

        try {
            // Sonsuz döngü (while)
            while (true) {
                System.out.println("\nKUANTUM AMBARI KONTROL PANELİ");
                System.out.println("1. Yeni Nesne Ekle");
                System.out.println("2. Tüm Envanteri Listele");
                System.out.println("3. Nesneyi Analiz Et");
                System.out.println("4. Acil Durum Soğutmasi Yap");
                System.out.println("5. Çikiş");
                System.out.print("Seçiminiz: ");
                
                String secim = scanner.next();

                if (secim.equals("1")) {
                    int tur = rnd.nextInt(3);
                    KuantumNesnesi yeni;
                    if (tur == 0) yeni = new VeriPaketi("VP" + rnd.nextInt(100));
                    else if (tur == 1) yeni = new KaranlikMadde("KM" + rnd.nextInt(100));
                    else yeni = new AntiMadde("AM" + rnd.nextInt(100));
                    
                    envanter.add(yeni);
                    System.out.println("Eklendi.");
                }
                else if (secim.equals("2")) {
                    // Polimorfizm ile listeleme
                    for (KuantumNesnesi n : envanter) {
                        System.out.println(n.durumBilgisi());
                    }
                }
                else if (secim.equals("3")) {
                    System.out.print("ID Giriniz: ");
                    String id = scanner.next();
                    for(KuantumNesnesi n : envanter) {
                        if(n.getId().equals(id)) n.analizEt();
                    }
                }
                else if (secim.equals("4")) {
                    System.out.print("ID Giriniz: ");
                    String id = scanner.next();
                    KuantumNesnesi bulunan = null;
                    for(KuantumNesnesi n : envanter) {
                        if(n.getId().equals(id)) bulunan = n;
                    }

                    if (bulunan != null) {
                        // IKritik kontrolü (instanceof)
                        if (bulunan instanceof IKritik) {
                            ((IKritik) bulunan).acilDurumSogutmasi();
                            System.out.println("Soğutma başarili.");
                        } else {
                            // Hata mesajı
                            System.out.println("Bu nesne soğutulamaz!");
                        }
                    }
                }
                else if (secim.equals("5")) break;
            }
        } catch (KuantumCokusuException e) {
            // Game Over mesajı
            System.out.println("\nSİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
        }
    }
}