# Emin'in görevleri

Her görev sonunda oyun çalışır durumda kalır. Süre biterse o ana kadarki sürüm gösterilebilir.

## Başlangıç (5 dakika)

Unity projesi **repo kökünde** durmalı, `.gitignore` buna göre yazılmış. Unity Hub dolu klasöre proje açmadığı için:

- [ ] Unity 6000.4.6f1 ile repo dışında geçici bir 3D (URP) proje aç, sonra Unity'yi kapat
- [ ] İçindeki `Assets`, `Packages`, `ProjectSettings` klasörlerini repo köküne taşı
- [ ] Unity Hub > Add ile repo klasörünü aç, derlendiğini gör, commit + push
- [ ] Claude Code'u repo kökünde başlat, şunu yaz:

> 01-MEKANIK.md, 02-MODEL.md, 03-KOD.md, 04-GOREVLER-EMIN.md ve 05-PAZAR.md dosyalarını oku. Sadece Görev 1'i yap, derlendiğini doğrula ve dur.

Sonraki her görev için: "Görev N'i yap, derlendiğini doğrula ve dur."

## Görev 1: Sahne (modeller hazır, küp yok)

- [ ] `GameConfig` içinde bütün sayılar
- [ ] `git pull`, boş nesneye `LayoutSpawner`, kameraya `OfficeCamera` ekle
- [ ] Yönlü ışık (50, -35, 0), yumuşak gölge
- [ ] Kurucuyu `EmployeeFactory` ile 1. masaya oturt

**Bitti:** Play'de oda görünüyor, kurucu 1. masada.

## Görev 2: Proje ve üretim (14:50)

- [ ] `GameDesign`: `01-MEKANIK.md` 1. bölümdeki hesap
- [ ] Tasarım Belgesi: ad, 6 tür, 3 boyut, Geliştir
- [ ] Özellik kutuları (türe uyan yeşil) ve Ayrıntılar paneli
- [ ] Fiyat ve fazla kadro cezası (en son, kesilebilir)
- [ ] Kod/tasarım üretimi, ilerleme ve denge çubuğu
- [ ] Kurucu odağı: Kod / Karma / Tasarım

**Bitti:** Adı yazılmış küçük bir oyun başlıyor ve %100'e ulaşıyor. Örnek kontrol: `01-MEKANIK.md`'deki orta boy RPG örneği panelde 312 puan ve 840 maliyet veriyor.

## Görev 3: Demo Day (15:00)

- [ ] Güvenli / Cesur seçimi
- [ ] Puan ve gelir formülü (eksik ★, ilgi, fiyat çarpanı), 3 jüri puanı sırayla
- [ ] Ekip toplantı masasına, kurucu ekranın önüne geçer (amfi hazır: `OfficeSpots.Presenter`, `Jury`, `Audience`, kamera `ShowStage()`)

**Bitti:** Arka arkaya iki proje çıkıyor, para artıyor.

## Görev 4: Ekip ve bitiş (15:10)

- [ ] Programcı / Tasarımcı alma: rastgele isim ve görünüş (`EmployeeFactory`), masaya oturma, maaş
- [ ] Boyut kilitleri (ekip sayısı ve para)
- [ ] Kazanma, kaybetme, Tekrar
- [ ] `F1`, `F2`, `F3` tuşları

**Bitti:** Oyun hem kazanılabiliyor hem kaybedilebiliyor.

## Görev 5: Toplantı (15:20)

- [ ] Toplantı anında üretim durur, ekip masaya geçer
- [ ] 3 kart ve etkileri
- [ ] Enerji çubuğu, sonra kahve makinesi

**Bitti:** Küçük projede 1, büyük projede 2 toplantı oluyor.

## Görev 6: Pazar (15:28)

Sırayla yap, süre nerede biterse orada bırak. Yapılmayan parçanın çarpanı 1'dir (`05-PAZAR.md` 6. bölüm).

- [ ] Takvim, 5 rakip, pazar payı, çıkış ekranı
- [ ] Üç kampanya, hype, iade, tanınırlık
- [ ] Şirketler tablosu, Postası satırı

**Bitti:** Rakip çıkışları takvimde ilerliyor, `05-PAZAR.md`'deki kontrol örneği 2282 veriyor.

## Görev 7: Görsel son rötuş (15:35)

- [ ] Işık, yumuşak gölge, hafif bloom (LED'ler ve logo parlasın)
- [ ] Açılışta `ShowCity(true)`, sonra `ShowOffice()`: bina açılıp giriş katı görünür

## 15:35 sonrası

Yeni özellik yok. Hata düzelt, Windows build al, iki kez baştan sona oyna. Build sorun çıkarırsa editörden gösterin.

## Geç kalırsan kesme sırası

15:20'de Görev 5 bitmediyse Görev 6'ya başlama, doğrudan Görev 7'ye geç. Sonra:

1. Fiyat (hep adil fiyat, çarpan 1)
2. Fazla kadro cezası
3. Kahve makinesi
4. Enerji (Mola kartı da gider, 2 kart kalır)
5. Kurucu odağı
6. Cesur / Güvenli seçimi
7. Özellikler. **Beklenen ★ kuralı da birlikte kesilir**, yoksa büyük oyun kazanılamaz

Ad ve 6 tür kesilmez.

Toplantı, Demo Day ve ekip alma kesilmez.
