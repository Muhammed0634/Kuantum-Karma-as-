const readline = require('readline');
const rl = readline.createInterface({ input: process.stdin, output: process.stdout });
const prompt = (query) => new Promise((resolve) => rl.question(query, resolve));

// KuantumCokusuException
class KuantumCokusuException extends Error {
    constructor(id) {
        super(`${id} patladi!`);
        this.name = "KuantumCokusuException";
    }
}

// KuantumNesnesi
class KuantumNesnesi {
    constructor(id, stabilite, tehlike) {
        this.id = id;
        this.tehlikeSeviyesi = tehlike;
        this.setStabilite(stabilite);
    }

    // Kapsülleme (Setter Metodu ile)
    setStabilite(value) {
        this.stabilite = value;
        if (this.stabilite > 100) this.stabilite = 100;

        // Hata fırlatma
        if (this.stabilite <= 0) {
            this.stabilite = 0;
            throw new KuantumCokusuException(this.id);
        }
    }

    analizEt() { throw new Error("Abstract method!"); } // Soyut metot simülasyonu

    // DurumBilgisi
    durumBilgisi() {
        return `ID: ${this.id} | Stabilite: ${this.stabilite}`;
    }
}

// VeriPaketi
class VeriPaketi extends KuantumNesnesi {
    constructor(id) { super(id, 50, 1); }

    // 
    analizEt() {
        this.setStabilite(this.stabilite - 5);
        console.log("Veri içeriği okundu.");
    }
}

// KaranlikMadde
class KaranlikMadde extends KuantumNesnesi {
    constructor(id) { super(id, 70, 5); }

    // 
    analizEt() {
        this.setStabilite(this.stabilite - 15);
    }

    // Interface metodu
    acilDurumSogutmasi() {
        this.setStabilite(this.stabilite + 50);
    }
}

// AntiMadde
class AntiMadde extends KuantumNesnesi {
    constructor(id) { super(id, 90, 10); }

    // 
    analizEt() {
        this.setStabilite(this.stabilite - 25);
        console.log("Evrenin dokusu titriyor...");
    }

    acilDurumSogutmasi() {
        this.setStabilite(this.stabilite + 50);
    }
}

async function main() {
    let envanter = []; // List

    try {
        // Sonsuz döngü
        while (true) {
            console.log("\nKUANTUM AMBARI KONTROL PANELİ");
            console.log("1. Yeni Nesne Ekle");
            console.log("2. Tüm Envanteri Listele");
            console.log("3. Nesneyi Analiz Et");
            console.log("4. Acil Durum Soğutmasi Yap");
            console.log("5. Çikiş");
            
            let secim = await prompt("Seçiminiz: ");

            if (secim === "1") {
                let r = Math.floor(Math.random() * 3);
                let id = Math.floor(Math.random() * 100);
                let yeni;
                if (r === 0) yeni = new VeriPaketi("VP" + id);
                else if (r === 1) yeni = new KaranlikMadde("KM" + id);
                else yeni = new AntiMadde("AM" + id);

                envanter.push(yeni);
                console.log("Eklendi.");
            }
            else if (secim === "2") {
                // 
                envanter.forEach(n => console.log(n.durumBilgisi()));
            }
            else if (secim === "3") {
                let id = await prompt("ID Giriniz: ");
                let nesne = envanter.find(n => n.id === id);
                if (nesne) nesne.analizEt();
            }
            else if (secim === "4") {
                let id = await prompt("ID Giriniz: ");
                let nesne = envanter.find(n => n.id === id);

                if (nesne) {
                    // JS'de metod varlığı kontrolü ile Type Check yapılır
                    if (typeof nesne.acilDurumSogutmasi === 'function') {
                        nesne.acilDurumSogutmasi();
                        console.log("Soğutma başarılı.");
                    } else {
                        // 
                        console.log("Bu nesne soğutulamaz!");
                    }
                }
            }
            else if (secim === "5") {
                rl.close();
                break;
            }
        }
    } catch (e) {
        if (e.name === 'KuantumCokusuException') {
            // 
            console.log("\nSİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
            rl.close();
        }
    }
}

main();