import random
from abc import ABC, abstractmethod

# Özel Hata Sınıfı
class KuantumCokusuException(Exception):
    def __init__(self, id):
        # ID mesajda olmalı
        super().__init__(f"{id} patladı!")

# IKritik Arayüzü
class IKritik(ABC):
    @abstractmethod
    def acil_durum_sogutmasi(self):
        pass

# KuantumNesnesi
class KuantumNesnesi(ABC):
    def __init__(self, id, stabilite, tehlike):
        self.id = id
        self.tehlike_seviyesi = tehlike
        self._stabilite = stabilite # property için alt çizgi

    # Kapsülleme
    @property
    def stabilite(self):
        return self._stabilite

    @stabilite.setter
    def stabilite(self, value):
        self._stabilite = value
        if self._stabilite > 100: self._stabilite = 100
        
        # 0 veya altına düşerse hata
        if self._stabilite <= 0:
            self._stabilite = 0
            raise KuantumCokusuException(self.id)

    # Soyut metot
    @abstractmethod
    def analiz_et(self):
        pass

    # DurumBilgisi
    def durum_bilgisi(self):
        return f"ID: {self.id} | Stabilite: {self.stabilite}"

# VeriPaketi
class VeriPaketi(KuantumNesnesi):
    def __init__(self, id):
        super().__init__(id, 50, 1)

    # -5 birim
    def analiz_et(self):
        self.stabilite -= 5
        print("Veri içeriği okundu.")

# KaranlikMadde
class KaranlikMadde(KuantumNesnesi, IKritik):
    def __init__(self, id):
        super().__init__(id, 70, 5)

    # -15 birim
    def analiz_et(self):
        self.stabilite -= 15

    # +50 birim
    def acil_durum_sogutmasi(self):
        self.stabilite += 50

# AntiMadde
class AntiMadde(KuantumNesnesi, IKritik):
    def __init__(self, id):
        super().__init__(id, 90, 10)

    # -25 birim ve mesaj
    def analiz_et(self):
        self.stabilite -= 25
        print("Evrenin dokusu titriyor...")

    def acil_durum_sogutmasi(self):
        self.stabilite += 50

# OYNANIŞ DÖNGÜSÜ
def main():
    envanter = [] # List kullanımı
    
    try:
        # Sonsuz döngü
        while True:
            print("\nKUANTUM AMBARI KONTROL PANELİ")
            print("1. Yeni Nesne Ekle")
            print("2. Tüm Envanteri Listele")
            print("3. Nesneyi Analiz Et")
            print("4. Acil Durum Soğutmasi Yap")
            print("5. Çikiş")
            secim = input("Seçiminiz: ")

            if secim == "1":
                tur = random.randint(1, 3)
                yeni = None
                r_id = random.randint(1, 100)
                if tur == 1: yeni = VeriPaketi(f"VP{r_id}")
                elif tur == 2: yeni = KaranlikMadde(f"KM{r_id}")
                else: yeni = AntiMadde(f"AM{r_id}")
                
                envanter.append(yeni)
                print("Eklendi.")

            elif secim == "2":
                # Polimorfizm
                for nesne in envanter:
                    print(nesne.durum_bilgisi())

            elif secim == "3":
                girilen_id = input("ID Giriniz: ")
                # ID eşleştirme
                nesne = next((x for x in envanter if x.id == girilen_id), None)
                if nesne: nesne.analiz_et()

            elif secim == "4":
                girilen_id = input("ID Giriniz: ")
                nesne = next((x for x in envanter if x.id == girilen_id), None)
                
                if nesne:
                    # IKritik kontrolü (isinstance)
                    if isinstance(nesne, IKritik):
                        nesne.acil_durum_sogutmasi()
                        print("Soğutma başarili.")
                    else:
                        # Hata mesajı
                        print("Bu nesne soğutulamaz!")

            elif secim == "5":
                break

    except KuantumCokusuException as ex:
        # Game Over
        print("\nSİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...")

if __name__ == "__main__":
    main()