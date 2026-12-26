# Mekanikler ve ekonomi

## Referanslardan ne alıyoruz

| Oyun | Aldığımız | Almadığımız |
|---|---|---|
| Game Dev Tycoon | Tür seçimi, kod/tasarım dengesi, jüri puanının geliri belirlemesi | Platformlar, araştırma |
| Software Inc. | Tasarım Belgesi (tür, özellik, fiyat, önerilen ekip), farklı yetenekler, çalışan ihtiyacı (bizde: enerji) | Oyun dışı yazılımlar, bina kurma, ekip liderleri, sunucu, yayıncı |
| Startup Company | Mobilyanın çalışana etkisi (bizde: kahve makinesi) | Site özellikleri, sunucular |

Toplantı ve Demo Day bizim eklememiz. Oyunu ayıran şey bu ikisi.

## Para nereden gelir, nereye gider

- **Gelir:** sadece oyun çıkınca (Demo Day'in ardından, `05-PAZAR.md`)
- **Gider:** proje ve özellik maliyeti, işe alma, saniyelik maaş, kampanyalar, kahve makinesi
- **Gerilim:** Büyük ekip hızlı üretir ama her saniye para yakar

Başlangıç parası: **500**

## 1. Tasarım Belgesi (yeni oyun başlatma)

Software Inc.'teki "Tasarım Belgesi" penceresinin sadece oyun yapan hali. Oyuncu adı yazar, türü ve boyutu seçer, özellikleri işaretler, sağdaki sayılara bakıp **Geliştir**'e basar.

```
+-- Tasarım Belgesi -------------------------------------------+
| Ad:    [__________]    | AYRINTILAR        | OYUN TASARIMI   |
| Tür:   [RPG       v]   | Süre       ~50 sn | [x] Dallanan .. |
| Boyut: [Orta      v]   | Programcı     1/2 | [ ] Fizik    ** |
| Fiyat: [-] $15 [+]     | Tasarımcı     1/2 | GRAFİK          |
|                        | Maliyet       480 | [ ] Arayüz    * |
|                        | Beklenen ilgi 115%| SES             |
|                        | Tahmini puan  8-9 | [ ] Müzik     * |
| [      Geliştir     ]  | Kalan para    310 | AĞ ...          |
+--------------------------------------------------------------+
```

**Ad** boş bırakılırsa "Oyun 1", "Oyun 2" yazılır. Ad, üretim ekranında ve Demo Day'de görünür.

### Boyut

| Boyut | Taban puan | Taban maliyet | Taban gelir | En az ekip | Toplantı anı | Önerilen ekip | Beklenen ★ | Adil fiyat |
|---|---|---|---|---|---|---|---|---|
| Küçük | 60 | 0 | 500 | 1 | %50 | 2 | 0 | $5 |
| Orta | 240 | 300 | 1800 | 3 | %50 | 4 | 1 | $15 |
| Büyük | 800 | 1000 | 6000 | 5 | %33 ve %66 | 5 | 3 | $40 |

En az ekibe kurucu dahil, önerilen ekibe dahil değil.

**Boyutlar StartGate'in gerçek programlarıdır.** Ekranda program adıyla görünür, sayılar değişmez:

| Boyut | Program | Gerçekte ne |
|---|---|---|
| Küçük | DreamForge | Ön kuluçka: prototipten Pre-Alpha'ya |
| Orta | GamesForge | Kuluçka: Pre-Alpha'dan Beta'ya |
| Büyük | GameAscend | Hızlandırıcı: Beta'dan yayınlanabilir ürüne |

### Tür

Software Inc.'in altı oyun türü. Kod oranları ve uyan özellikler bizim denge sayılarımız.

| Tür | Kod oranı | Uyan özellikler |
|---|---|---|
| RPG | %40 | Dallanan hikâye, Açık dünya, Seslendirme, Mod desteği |
| Macera | %30 | Dallanan hikâye, Seslendirme, Yüz animasyonları, Uyarlanan müzik |
| Simülasyon | %60 | Fizik, Mod desteği, Gelişmiş arayüz, Prosedürel üretim |
| Spor | %50 | Fizik, Yüz animasyonları, Gelişmiş arayüz, Çevrimiçi oyun |
| Strateji (RTS) | %65 | Çevrimiçi oyun, Gelişmiş arayüz, Mod desteği, Prosedürel üretim |
| Nişancı (FPS) | %70 | Çevrimiçi oyun, Fizik, Uyarlanan müzik, Açık dünya |

### Özellikler

| Grup | Özellik | ★ | Kod payı |
|---|---|---|---|
| Oyun tasarımı | Dallanan hikâye | 1 | %20 |
| Oyun tasarımı | Mod desteği | 2 | %90 |
| Oyun tasarımı | Fizik | 2 | %100 |
| Oyun tasarımı | Açık dünya | 2 | %50 |
| Grafik | Gelişmiş arayüz | 1 | %30 |
| Grafik | Yüz animasyonları | 1 | %10 |
| Grafik | Prosedürel üretim | 2 | %90 |
| Ses | Uyarlanan müzik | 1 | %20 |
| Ses | Seslendirme | 2 | %10 |
| Ağ | Çevrimiçi oyun | 3 | %90 |

Her ★ için:

- iş: taban puanın **+%10**'u
- maliyet: taban gelirin **+%10**'u, Geliştir'e basınca peşin ödenir
- ilgi: türe uyuyorsa **+%15**, uymuyorsa **+%5** (parasını çıkarmaz)

Türe uyan özellik **yeşil** görünür. Her özelliği işaretlemek pahalı ve yavaştır, yani iyi strateji değildir.

**Beklenen ★:** Oyuncular orta ve büyük oyundan özellik bekler. Sadece uyan yıldızlar sayılır, her eksik yıldız **-1 puan**.

### Hesap

```
yildiz         = secilen ozelliklerin yildiz toplami
uyanYildiz     = bunlardan ture uyanlar
gerekenPuan    = tabanPuan * (1 + 0.10 * yildiz)
maliyet        = tabanMaliyet + 0.10 * tabanGelir * yildiz
ilgi           = 1 + 0.15 * uyanYildiz + 0.05 * (yildiz - uyanYildiz)
idealOran      = (turOrani + toplam(0.10 * yildiz_i * kodPayi_i)) / (1 + 0.10 * yildiz)
eksikYildiz    = max(0, beklenenYildiz - uyanYildiz)
onerilenProg   = floor(onerilenEkip * idealOran + 0.5)
onerilenTas    = onerilenEkip - onerilenProg
```

Özellikler ideal kod oranını kaydırır: fizik eklersen daha çok programcı, seslendirme eklersen daha çok tasarımcı istersin. Yani özellikler **elindeki ekibe göre** seçilir.

**Örnek:** Orta boy RPG + Fizik (uymuyor, 2★) + Dallanan hikâye (uyuyor, 1★): gereken puan 312, maliyet 840, ilgi %125, ideal kod oranı %48, önerilen ekip 2 programcı / 2 tasarımcı.

### Fiyat

Adil fiyatın %50, %75, %100, %125 veya %150'si. Başlangıçta %100. Fiyat, puan belli olmadan seçilir: iyi oyun pahalıya satar, kötü oyun pahalıysa satmaz.

```
f            = fiyat / adilFiyat
fiyatCarpani = max(0, f * (1 - (f - 1) * (7 / puan)^2))
```

| Puan | %50 | %75 | %100 | %125 | %150 |
|---|---|---|---|---|---|
| 4 | 1.27 | 1.32 | 1 | 0.29 | 0 |
| 7 | 0.75 | 0.94 | 1 | 0.94 | 0.75 |
| 10 | 0.62 | 0.84 | 1 | 1.10 | 1.13 |

### Ayrıntılar paneli

Her seçimde yeniden hesaplanır:

| Satır | Hesap |
|---|---|
| Süre | Üretimi şu anki ekip ve enerjiyle hesapta ileri sar (0.5 sn adım, kurucu Karma, toplantısız). Düz bölme yapma: enerji düştükçe süre uzar, panel iyimser kalır |
| Programcı, Tasarımcı | Sendeki / önerilen. Önerileni aşarsa kırmızı |
| Maliyet | Yukarıdaki formül. Para yetmezse kırmızı, Geliştir kapalı |
| Beklenen ilgi | `ilgi`, yüzde olarak |
| Tahmini puan | Demo Day formülü, şu anki ekiple, Güvenli sunum aralığı |
| Kalan para | Para - maliyet - süre * saniyelik maaş. **Eksiyse kırmızı: üretimde batarsın** |

### Software Inc.'ten neyi neden almadık

Sunucu, SKS, yayıncı, fikri mülk, abonelik, teknoloji yılı ve mağaza payı yok: hepsi oyunda olmayan sistemlere bağlı. Sanatçı ayrı rol değil, grafik ve ses işi **tasarım** puanına yazılır.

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
- **Fazla kadro:** Bir rolde önerilen sayıyı aşan her kişi **yarı hızda** üretir ama tam maaş alır.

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
| Mola | Enerji **+40** (en fazla 100). Kart yazısı: oyun odası, uyku kapsülü ya da teras |

Seçimden sonra ekip masalarına döner. Maaş toplantı süresince işlemez, oyuncu rahat düşünür.

## 4. Demo Day

Her proje bitince, StartGate'in **Amfi**'sinde (gerçekte 150 m², 250 kişiye kadar). Büyük oyununki gerçek adını taşır: **The Arena of Glory**. Amfi modeli yoksa toplantı masası ve ekran kullanılır. Oyuncu sunum tarzını seçer:

| Sunum | Şans payı |
|---|---|
| Güvenli | -0.5 ile +0.5 |
| Cesur | -2 ile +2 |

```
kodOrani = kod / (kod + tasarim)
puan  = 10 - 15 * |kodOrani - idealOran|   (idealOran: 1. bölüm)
puan -= eksikYildiz
puan -= 2                (önceki oyunla aynı türse)
puan += sunumun şans payı
puan  = 1 ile 10 arasına sıkıştır
gelir = tabanGelir * ilgi * puan / 7 * fiyatCarpani * pazarCarpani
        (pazarCarpani: 05-PAZAR.md, o katman yoksa 1)
satilanKopya = gelir / fiyat         (sadece gösterim)
```

**Üç jüri** puan - 0.5, puan ve puan + 0.5 değerlerini karışık sırayla, birer saniye arayla açar (10'u geçmez, 1'in altına inmez). Sonra oyunun adı, ortadaki asıl puan, satılan kopya ve gelir görünür. Maaş Demo Day'de işlemez.

## 5. Büyüme

- İşe alma **300**, kişi başı saniyede **1** maaş. Kurucu maaş almaz.
- Maaş **sadece üretim sırasında** işler. Proje seçimi, toplantı ve Demo Day'de durur.
- En fazla **6 kişi**. Yeni gelen sıradaki masaya oturur. İşten çıkarma yok.
- Kahve makinesi **400**, bir kez alınır ve odada görünür.

## 6. Bitiş

- **Kazanma:** Büyük projenin Demo Day'inde (The Arena of Glory) 8 veya üstü puan
- **Kaybetme:** Paranın 0'ın altına düşmesi
- Sonuç ekranı + "Tekrar"

## Denge denemesi

Pazar katmanı **olmadan** (pazarlı sonuçlar `05-PAZAR.md`'de). Simülasyonda, projeler arası 12 sn beklemeyle (dikkatli oynayış 300, diğerleri 1000 oyun):

| Oynayış | Kazanma | Süre (ortanca) |
|---|---|---|
| Ekibe göre tür ve özellik seçen, maaşı hesaplayan | %100 | ~200 sn, 4 proje |
| Aynı oynayış, kahve makinesiz | %100 | ~225 sn |
| Aynı oynayış, bütün özellikleri işaretleyen | %100 | ~720 sn, 11 proje |
| Aynı oynayış, hiç özellik seçmeyen | %0 | büyük oyun 8 puana ulaşamıyor |
| Çoğunlukla yeşil özellik seçen ama parayı hesaplamayan | ~%40 | ~780 sn |
| Tamamen rastgele | ~%30 | ~1100 sn |

- Altı türün hepsiyle büyük oyun kazanılabiliyor (tür başına 100 oyun).
- Dikkatsiz oyuncu için zor. Panelin **Kalan para** satırı bu yüzden önemli.
- Gerçek oyuncuyla denenmedi. Zor gelirse Büyük'ün beklenen ★ sayısını 3'ten 2'ye indir. Kolay gelirse maaşı artır.
