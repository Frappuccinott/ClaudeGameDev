# Mekanikler ve ekonomi

## Referanslardan ne alıyoruz

| Oyun | Aldığımız | Almadığımız |
|---|---|---|
| Game Dev Tycoon | Tür seçimi, kod/tasarım dengesi, jüri puanının geliri belirlemesi | Platformlar, araştırma |
| Software Inc. | Ekip, farklı yetenekler, çalışan ihtiyacı (bizde: enerji) | Bina kurma, ekip liderleri |
| Startup Company | Mobilyanın çalışana etkisi (bizde: kahve makinesi) | Site özellikleri, sunucular |

Toplantı ve Demo Day bizim eklememiz. Oyunu ayıran şey bu ikisi.

## Para nereden gelir, nereye gider

- **Gelir:** sadece Demo Day
- **Gider:** proje maliyeti, işe alma, saniyelik maaş, kahve makinesi
- **Gerilim:** Büyük ekip hızlı üretir ama her saniye para yakar

Başlangıç parası: **500**

## 1. Proje başlatma

| Boyut | Gereken puan | Maliyet | Taban gelir | En az ekip | Toplantı anı |
|---|---|---|---|---|---|
| Küçük | 60 | 0 | 500 | 1 | %50 |
| Orta | 240 | 300 | 1800 | 3 | %50 |
| Büyük | 800 | 1000 | 6000 | 5 | %33 ve %66 |

| Tür | İdeal kod oranı |
|---|---|
| Bulmaca | %50 |
| Aksiyon | %70 |
| Hikâye | %30 |

## 2. Üretim

| Kişi | Kod/sn | Tasarım/sn |
|---|---|---|
| Kurucu (Karma) | 1 | 1 |
| Kurucu (Kod odağı) | 2 | 0 |
| Kurucu (Tasarım odağı) | 0 | 2 |
| Programcı | 2 | 0 |
| Tasarımcı | 0 | 2 |

- Kurucu odağı proje sırasında değiştirilebilir.
- Kod + tasarım gereken puana ulaşınca proje biter, Demo Day başlar.

**Enerji (bütün ekip için tek çubuk, 0-100, başlangıç 100):**

```
uretim carpani = 0.5 + 0.5 * enerji / 100
uretim sirasinda enerji: saniyede -1.5
kahve makinesi varsa:    saniyede -0.75
Demo Day sonrasi:        +30
```

## 3. Toplantı

İlerleme toplantı anına gelince üretim durur, ekip masaya geçer (yürüme yok, kısa kararma ve yer değiştirme). Oyuncu tek kart seçer:

| Kart | Etki |
|---|---|
| Teknik sprint | Gereken puanın %8'i kadar **kod** |
| Tasarım sprinti | Gereken puanın %8'i kadar **tasarım** |
| Mola | Enerji **+40** (en fazla 100) |

Seçimden sonra ekip masalarına döner. Maaş toplantı süresince işlemez, oyuncu rahat düşünür.

## 4. Demo Day

Her proje bitince. Oyuncu sunum tarzını seçer:

| Sunum | Şans payı |
|---|---|
| Güvenli | -0.5 ile +0.5 |
| Cesur | -2 ile +2 |

```
kodOrani = kod / (kod + tasarim)
puan  = 10 - 15 * |kodOrani - idealOran|
puan -= 2                (önceki oyunla aynı türse)
puan += sunumun şans payı
puan  = 1 ile 10 arasına sıkıştır
gelir = tabanGelir * puan / 7
```

**Üç jüri** puan - 0.5, puan ve puan + 0.5 değerlerini karışık sırayla, birer saniye arayla açar (10'u geçmez, 1'in altına inmez). Sonra ortadaki asıl puan ve gelir görünür. Maaş Demo Day'de işlemez.

## 5. Büyüme

- İşe alma **300**, kişi başı saniyede **1** maaş. Kurucu maaş almaz.
- Maaş **sadece üretim sırasında** işler. Proje seçimi, toplantı ve Demo Day'de durur.
- En fazla **6 kişi**. Yeni gelen sıradaki masaya oturur. İşten çıkarma yok.
- Kahve makinesi **400**, bir kez alınır ve odada görünür.

## 6. Bitiş

- **Kazanma:** Büyük projenin Demo Day'inde 8 veya üstü puan
- **Kaybetme:** Paranın 0'ın altına düşmesi
- Sonuç ekranı + "Tekrar"

## Denge denemesi

Simülasyonda 1000'er oyun, projeler ve toplantılar arası kısa beklemeyle:

| Oynayış | Kazanma | Süre (ortanca) |
|---|---|---|
| Türü ekibe göre seçen, kasada pay bırakan | %100 | ~190 sn, 5 proje |
| Aynı oynayış, kahve makinesiz | %100 | ~205 sn |
| Rastgele seçen, parayı hemen harcayan | ~%50 | ~290 sn |

- Kahve makinesi küçük bir kazanç; asıl işi odayı canlandırmak.
- Gerçek oyuncuyla denenmedi. Kolay gelirse ilk artırılacak sayı maaş.
