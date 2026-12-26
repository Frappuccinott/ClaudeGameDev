# Emin'in görevleri

Her görev sonunda oyun çalışır durumda kalır. Süre biterse o ana kadarki sürüm gösterilebilir.

## Başlangıç (5 dakika)

Unity projesi **repo kökünde** durmalı, `.gitignore` buna göre yazılmış. Unity Hub dolu klasöre proje açmadığı için:

- [ ] Unity 6000.3.6f1 ile repo dışında geçici bir 3D (URP) proje aç, sonra Unity'yi kapat
- [ ] İçindeki `Assets`, `Packages`, `ProjectSettings` klasörlerini repo köküne taşı
- [ ] Unity Hub > Add ile repo klasörünü aç, derlendiğini gör, commit + push
- [ ] Claude Code'u repo kökünde başlat, şunu yaz:

> 01-MEKANIK.md, 02-MODEL.md, 03-KOD.md ve 04-GOREVLER-EMIN.md dosyalarını oku. Sadece Görev 1'i yap, derlendiğini doğrula ve dur.

Sonraki her görev için: "Görev N'i yap, derlendiğini doğrula ve dur."

## Görev 1: Küplerle sahne (14:25)

- [ ] `GameConfig` içinde bütün sayılar
- [ ] Oda, 6 masa yeri, toplantı masası, ekran: küplerle, `02-MODEL.md` konumlarında
- [ ] Sabit kamera (sağ ön üst) ve ışık

**Bitti:** Play'de oda görünüyor, kurucu 1. masada.

## Görev 2: Proje ve üretim (14:50)

- [ ] Boyut + tür seçimi, Başla
- [ ] Kod/tasarım üretimi, ilerleme ve denge çubuğu
- [ ] Kurucu odağı: Kod / Karma / Tasarım

**Bitti:** Küçük proje başlıyor ve %100'e ulaşıyor.

## Görev 3: Demo Day (15:00)

- [ ] Güvenli / Cesur seçimi
- [ ] Puan formülü, 3 jüri puanı sırayla, gelir
- [ ] Ekip toplantı masasına, kurucu ekranın önüne geçer

**Bitti:** Arka arkaya iki proje çıkıyor, para artıyor.

## Görev 4: Ekip ve bitiş (15:10)

- [ ] Programcı / Tasarımcı alma, masaya oturma, maaş
- [ ] Boyut kilitleri (ekip sayısı ve para)
- [ ] Kazanma, kaybetme, Tekrar
- [ ] `F1`, `F2`, `F3` tuşları

**Bitti:** Oyun hem kazanılabiliyor hem kaybedilebiliyor.

## Görev 5: Toplantı (15:20)

- [ ] Toplantı anında üretim durur, ekip masaya geçer
- [ ] 3 kart ve etkileri
- [ ] Enerji çubuğu, sonra kahve makinesi

**Bitti:** Küçük projede 1, büyük projede 2 toplantı oluyor.

## Görev 6: Modeller (15:35)

- [ ] `git pull` ile gelen FBX'leri `Assets/Resources/Models/` içinde kontrol et
- [ ] Yön ve ölçek, tişört renkleri, ışık

Tek `Desk.fbx` 14:20 civarı gelecek: gelir gelmez dene, yön veya ölçek yanlışsa Mustafa'ya hemen söyle.

## 15:35 sonrası

Yeni özellik yok. Hata düzelt, Windows build al, iki kez baştan sona oyna. Build sorun çıkarırsa editörden gösterin.

## Geç kalırsan kesme sırası

1. Kahve makinesi
2. Enerji (Mola kartı da gider, 2 kart kalır)
3. Kurucu odağı
4. Cesur / Güvenli seçimi

Toplantı, Demo Day ve ekip alma kesilmez.
