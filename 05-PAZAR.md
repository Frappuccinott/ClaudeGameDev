# Pazar: rakipler, pazarlama, çıkış tarihi

`01-MEKANIK.md`'nin üstüne oturan katman. Tek bağlantı noktası gelirdeki `pazarCarpani`. Bu katman yetişmezse çarpan **1** kalır, oyun eksiksiz çalışır.

## Software Inc.'ten ne öğrendik

| Orada nasıl | Bizde |
|---|---|
| Çıkış tarihi duyurulunca pazarlama başlar, ilk kampanyaya kadar takipçi 0 | Tarih Tasarım Belgesi'nde seçilir, hype 0'dan başlar |
| Tasarımda bülten, geliştirmede bülten, betada basın kopyası (en büyük etki) | Üretimin %25, %50 ve %80'inde açılan üç kampanya |
| Yeni sürümde (Beta 2) bülten yerine hype var: satışı artırır, iade ve kötü yorum riski getirir | Hype, oyunun puanını aşarsa iade |
| Duyurulandan erken çıkmanın cezası yok | Aynı |
| İyi ürün, benzer ve daha büyük bir ürünün ardından çıkarsa batar | Pazar payı |
| Tanınırlık iyi çıkışlarla yavaş birikir | Tanınırlık 0-30 |
| Rakiplerin gelecek çıkışları listede görünür | Çıkış takvimi |

Yorumlardaki en sık haklı şikâyetler: sayıların açıklanmaması ve yan sistemlerin asıl işi boğması. Bu yüzden her etki ekranda sayıyla görünür ve pazarlama için ayrı personel yok.

Kaynaklar: [resmi site ve yama notları](https://softwareinc.coredumping.com/), [Steam yorumları](https://steamcommunity.com/app/362620/reviews/) (en yararlı 110 İngilizce yorum), [Steam pazarlama rehberi](https://steamcommunity.com/sharedfiles/filedetails/?id=2926392699) (oyuncu yazısı, sürüm 1.6). Sayıların hepsi bizim, orada formül yayınlanmıyor. Geç kalma cezası da bizim kuralımız.

## 1. Takvim

- Üretimde **1 saniye = 1 gün**. Başlangıç: 1 Ocak 2027.
- Proje seçimi, toplantı ve Demo Day'de gün ilerlemez.
- Üretim sürerken rakipler de çıkış yapar. `F3` ile atlanan süre de gün, maaş ve rakip çıkışı olarak işlenir.
- Çıkışı beklerken günler anında atlanır, atlanan her günün maaşı kesilir.

## 2. Beş rakip

Hepsi StartGate binasında ofisi olan **uydurma** stüdyolar. Adlar StartGate'in sitesindeki 39 firmalık portföyde yok. Gerçek firmalar kullanılmıyor, çünkü oyun onlara puan ve kasa uydurmuş olur. İzin alınırsa sadece ad değişir.

| Stüdyo | Türler (sırayla) | Ortalama puan | En büyük boyut | Kasa | İlk çıkış | Ofis | Karakter |
|---|---|---|---|---|---|---|---|
| Pikselhane | RPG, Macera | 7.5 | Orta | 1500 | 12. gün | Kat 2 | Hikâyeci bağımsız ekip |
| Turbo Kaplan | Spor, Nişancı | 6.5 | Orta | 2000 | 20. gün | Kat 1 | Her sezon yeni oyun |
| Kare Kule | Strateji, Simülasyon | 8 | Büyük | 4000 | 40. gün | Kat 4 | Yavaş ama kaliteli |
| Gece Vardiyası | Nişancı, Macera | 7 | Büyük | 2500 | 28. gün | Kat 3 | Gösterişli işler |
| Mantar Stüdyo | Simülasyon, RPG | 5.5 | Küçük | 800 | 6. gün | Kat 1 | Ucuz ve hızlı |

Gerçek bina 5 katlı, bizim oda giriş katta. Kat numaraları uydurma ve sadece gösterim.

İlk oyunlar Orta, Mantar'ınki Küçük. Her stüdyonun **bir sonraki** oyunu (tür, boyut, gün) hep takvimde görünür.

| Boyut | Güç | Rakip üretim süresi | Rakip günlük gideri |
|---|---|---|---|
| Küçük | 1 | 30 gün | 10 |
| Orta | 2 | 45 gün | 25 |
| Büyük | 3 | 70 gün | 50 |

Rakibin çıkış günü gelince:

```
puan        = ortalamaPuan + rastgele(-1, +1)          (1-10)
gelir       = tabanGelir * puan / 7 * (1.10 + taninirlik / 100) * pazarPayi
kasa       += gelir - tabanMaliyet - gunlukGider * uretimSuresi
taninirlik += (puan - 5) * (Küçük 1, Orta 2, Büyük 4)  (0-30, başlangıç 10)

sonraki tür   = listedeki diğer tür
sonraki boyut = kasa >= 3000 ise Büyük, >= 900 ise Orta, değilse Küçük
                (stüdyonun en büyük boyutunu geçmez)
sonraki gün   = bugün + yeni boyutun üretim süresi
```

Yani rakipler de gerçekten kazanır, kaybeder ve büyür. **Senin çıkışın onların payını da düşürür.** Rakip iflas etmez, parası azalınca küçük oyuna döner.

## 3. Çıkış tarihi

**Tasarım Belgesi'nde:** `planlananGun = bugün + tahmini süre + pay`. Pay 0, 5, 10 veya 20 gün, başlangıçta 5. Yanında o türdeki rakip çıkışları görünür.

**Demo Day'den sonra**, puan belliyken, oyuncu seçer:

| Seçenek | Etki |
|---|---|
| Hemen çıkar | Ceza yok, ek kazanç yok |
| Söz verilen günde çıkar | Beklersin, hype **+5**. Gün geçtiyse bu seçenek yok |
| 15 gün ertele | Söz verilen günden (geçtiyse bugünden) 15 gün sonra. Hype **x0.8** |

- Üretim söz verilen günü geçerse hype bir kez **x0.8** olur.
- Maaşı karşılayacak para yoksa bekleme seçenekleri kapalıdır.
- Her düğmenin altında beklenen gelir ve maaş yazar.

## 4. Pazarlama

Kampanya düğmeleri üretim sırasında açılır, proje bitene kadar açık kalır, her biri bir kez kullanılır.

| Kampanya | Açılma | Üretim aşaması | Maliyet (taban gelirin) | Küçük / Orta / Büyük | Hype |
|---|---|---|---|---|---|
| Basın bülteni | %25 | Prototip | %4 | 20 / 72 / 240 | +15 |
| Fragman | %50 | Pre-Alpha | %6 | 30 / 108 / 360 | +20 |
| Basın kopyası | %80 | Beta | %8 | 40 / 144 / 480 | +30 |

**Hype riski:** Hype beklentiyi yükseltir. Oyun beklentinin altında kalırsa oyuncular iade eder.

```
beklenti = 3 + hype / 13
iade     = min(0.60, 0.15 * max(0, beklenti - puan))
```

Gelir çarpanı (tanınırlık 0 iken):

| Hype | Puan 4 | Puan 5 | Puan 6 | Puan 7 | Puan 8+ |
|---|---|---|---|---|---|
| 0 | 0.75 | 0.75 | 0.75 | 0.75 | 0.75 |
| 35 | 0.82 | 0.99 | 1.10 | 1.10 | 1.10 |
| 65 | 0.56 | 0.77 | 0.98 | 1.19 | 1.40 |

Kötü oyunu parlatmak zarar, iyi oyunu sessiz çıkarmak israf.

**Tanınırlık** stüdyonundur, 0'dan başlar, 30'u geçmez. Her çıkışta rakiplerle aynı formülle değişir.

## 5. Pazar payı

Aynı türde, çıkış günleri 20 günden yakın oyunlar pazarı bölüşür. Geçmiş çıkışlar da takvimdeki sıradaki çıkışlar da sayılır.

```
guc       = boyutGucu * puan / 10          (takvimdeki rakip için ortalama puan)
yakinlik  = max(0, 1 - |gun farki| / 20)
pazarPayi = guc / (guc + toplam(rakipGuc * yakinlik))
```

Türde yalnızsan pay %100. Büyük bir oyunla aynı gün çıkan küçük oyunun payı yaklaşık %25.

## 6. Gelire bağlanışı

```
hypeCarpani  = 0.75 + (hype + taninirlik) / 100
iadeCarpani  = 1 - iade
pazarCarpani = hypeCarpani * iadeCarpani * pazarPayi
gelir        = tabanGelir * ilgi * puan / 7 * fiyatCarpani * pazarCarpani
```

**Üç çarpanın her biri kendi parçası yazılana kadar 1'dir.** Kampanyalar yokken `hypeCarpani` 0.75 değil 1 olmalı, yoksa bütün gelirler sessizce %25 düşer.

Gelir çıkış günü tek seferde gelir. Pazar açıkken satılan kopya ve gelir Demo Day'de değil **çıkış ekranında** gösterilir. Tanınırlık gelirden **sonra** güncellenir.

**Kontrol örneği:** Orta boy Spor, ilgi %130, puan 8, adil fiyat, hype 35, tanınırlık 10. Turbo Kaplan 10 gün sonra Orta boy Spor çıkarıyor (ortalama 6.5). Pay 1.6 / (1.6 + 0.65) = %71, iade 0, pazarCarpani 0.853, gelir **2282**.

## 7. Ekranlar

- **Takvim şeridi** (hep, sağda): sıradaki 5 rakip çıkışı. Seçili türdekiler kırmızı.
- **Üretim:** üç kampanya düğmesi, hype çubuğu, söz verilen gün. Tahmini puan 6'nın altındaysa "hype riskli" uyarısı.
- **Çıkış ekranı** (Demo Day'den sonra): üç seçenek, sonra pay, iade ve gelir.
- **StartGate Postası:** her çıkışta tek satır haber. Örnek: "Kare Kule yeni strateji oyununu çıkardı: 8.2".
- **Şirketler tablosu** (düğmeyle açılır): ad, kasa, tanınırlık, oyun sayısı, son puan. 6 satır, kasaya göre sıralı, sen vurgulu.
- **Sonuç ekranı:** şirketler arasındaki sıran. Kazanma koşulu değişmedi (Büyük oyunda 8+).

## StartGate gerçekleri (oyunda kullanılanlar)

| Gerçek | Oyunda |
|---|---|
| Üç program: [DreamForge](https://www.startgate.com/dreamforge), [GamesForge](https://www.startgate.com/gamesforge), [GameAscend](https://www.startgate.com/gameascend) | Küçük, Orta, Büyük |
| Başarılı firmalar "The Arena of Glory Demo Day" sahnesine çıkıyor | Büyük oyunun Demo Day'i |
| Amfi etkinlik alanı: 150 m², 250 kişiye kadar | Demo Day mekânı |
| Maslak'ta 5 katlı, yaklaşık 4.200 m² bina | Rakiplerin kat numaraları |
| [Tesis](https://www.startgate.com/facility): sınırsız kahve, uyku kapsülü, oyun odası, teras | Mola kartının yazısı |

## Denge denemesi

Oyundaki gerçek kodla (`Assets/Scripts/Economy/`). Dikkatli oynayış 200, diğerleri 1500 oyun:

| Oynayış | Kazanma | Süre (ortanca) |
|---|---|---|
| Dikkatli, ekibe ve takvime bakan | %100 | ~250 sn |
| Aynısı, pazar kapalı | %100 | ~215 sn |
| Rastgele seçen ama kırmızı uyarılara uyan | ~%73 | ~875 sn |
| Rastgele seçen, uyarılara bakmayan | ~%28 | ~850 sn, çoğu üretimde batıyor |

- **Kırmızı uyarılar şart:** `Kalan para` ve `CampaignIsRisky` gösterilmezse acemi oyuncu nedenini anlamadan batar.
- Altı türün hepsiyle büyük oyun kazanılabiliyor.
- Dikkatli oyuncu genelde kasada birinci bitirir.
- Gerçek oyuncuyla denenmedi. Kolay gelirse ilk artırılacak sayı rakiplerin gücü.
