# Ekip: meslekler, işe alım, maaş, istekler

`01-MEKANIK.md` ve `05-PAZAR.md`'nin üstüne oturur. Değişen şey: "Programcı al" düğmesi yerine Software Inc. gibi **aday seçiyorsun**. Her çalışanın kendi becerisi, maaşı ve morali var.

**Emin için kısa yol:** önce [Bugün](#bugün), sonra [Kod](#kod-bugünlük-hâl). Gerisi tasarımın tamamı.

## Dört ana karar

1. **★2 çalışan bugünküyle aynı kalır:** saniyede 2 puan, yaklaşık 1 maaş. Rastgele adayların ortalaması da buna yakın (hız 1.9). Denge tabloları bozulmasın diye.
2. **İşe alma 300 kalır.** Arama ücretsiz, sadece listeyi yenilemek 50.
3. **İyi çalışan hızlandırır, puanı artırmaz.** Puan yine kod/tasarım dengesinden gelir.
4. **Zam ve ayrılma sadece çıkıştan sonra olur.** Üretimin ortasında kimse gitmez.

## Software Inc.'ten ne alıyoruz

| Orada nasıl | Bizde | Ne zaman |
|---|---|---|
| Aramaya ne kadar harcarsan o kadar çok aday gelir [1] | 3 aday, sonra bütçe seçimi | Bugün / sonra |
| Tasarımcı, programcı, sanatçı; ayrıca liderlik ve destek becerisi [3][8] | Programcı ve Tasarımcı, sonra 5 meslek daha | Bugün / sonra |
| Uzmanlıklar (2D, 3D, ses, ağ, sistem) yıldızla ölçülür [9] | Kişi başına tek beceri, ★1-3 | Bugün |
| Mülakatta kişilik görünür, gerisi tahmin edilir [7] | Beceri ve maaş baştan açık, gizli bilgi yok | Bugün |
| Herkesin iki kişilik özelliği var, ekip uyumunu bunlar belirler [4] | Tek özellik, basit uyum yüzdesi | Sonra |
| Maaş görüşmesi penceresi var, şikâyet sonucu istenen zam maaşın %25'ini geçmez [5] | Zam penceresi, tek istek en fazla %25 | Bugün |
| Yan haklar stresi, şikâyeti ve zam isteğini azaltır (oyuncu yorumu) [6] | İstek karşılanınca moral artar | Sonra |
| Kötü uyum işi bozar, çalışan ayrılmak isteyebilir; iyi lider bunu yumuşatır [4] | Düşük moral yavaşlatır, sonra ayrılır. Lider yok | Bugün |
| Şirketin ünü, aynı maaşa gelen adayın becerisini yükseltir [10] | Tanınırlık ★3 ihtimalini artırır | Sonra |
| Başlangıçtaki kurucunun maaşı yok [2] | Kurucu maaş almaz | Zaten var |

**Almadıklarımız:** vardiya, tatil, yaş, eğitim, hastalık, İK otomasyonu.

**Bizim eklememiz:** işe alırken "teklif, karşı teklif, ret". Okuduğumuz Software Inc. kaynaklarında maaş görüşmesi çalışanlar için geçiyor, adaylar için böyle bir adım bulamadık.

**Oradan çıkan ders:** wiki, iyi bir satıştan hemen sonra hızlı büyümenin oyunları erken bitirdiğini söylüyor [2]. Bizde de ekranda "bu kişiyle kalan para" yazmalı.

## Meslekler

Ücret katsayısı, programcı ile tasarımcının ortalamasına göredir. Hesabı [Maaş](#maaş) bölümünde.

| Meslek | Görevi | Neyi etkiler | ★2 maaş | Gömlek | Ne zaman |
|---|---|---|---|---|---|
| Kurucu | Her işe koşar, sunumu yapar | Kod ve tasarım, odağa göre | 0 | Sarı | Var |
| Programcı | Oyunu çalıştırır | Kod puanı | 1.05 | Mavi | **Bugün** |
| Tasarımcı | Kurallar, bölümler, hikâye | Tasarım puanı | 0.95 | Pembe | **Bugün** |
| Sanatçı (2D/3D) | Karakter, mekân, arayüz | Tasarım puanı. Grafik özelliği varsa +%25 hız | 0.90 | Turuncu | Sonra |
| Sesçi | Müzik, efekt, seslendirme | Tasarım puanı. Ses özelliği varsa +%25 hız | 0.95 | Yeşil | Sonra |
| Testçi | Hata bulur | %80'den sonra çalışır, iade oranını yarıya indirir | 0.80 | Mor | Sonra |
| Yapımcı | Planı ve ekibi yürütür | Toplantı kartı %8 yerine %12, ekip uyumu +%5 | 1.10 | Beyaz | Sonra |
| Pazarlamacı | Oyunu duyurur | Her kampanyaya +5 hype | 0.95 | Kırmızı | Sonra |

- Hiçbiri yeni model istemez, sadece `EmployeeFactory` içinde yeni gömlek ve ceket rengi.
- **Bugün `Role` listesine meslek eklemeyin.** Renk dizilerinde 3 satır var, dördüncü rol hata verir.
- Ofis 6 kişilik, yani hepsi aynı anda sığmaz. Seçim yapmak oyunun parçası.

## Görev yapısı

| Aşama | Kim ne yapar | Çıktı |
|---|---|---|
| Fikir (Tasarım Belgesi) | Kurucu ve tasarımcı: tür, özellik, kapsam | Oyunun planı |
| Prototip (%0-25) | Programcı: temel mekanik. Tasarımcı: ilk bölüm | Oynanan ilk hâl |
| Pre-Alpha (%25-50) | Sanatçı: görsel dil. Sesçi: ilk sesler | Fragmanlık görüntü |
| Toplantı | Yapımcı ya da kurucu: sıradaki öncelik | Sprint ya da mola |
| Alpha (%50-80) | Herkes: içerik ve sistemler | Baştan sona oynanan oyun |
| Beta (%80-100) | Testçi: hatalar. Programcı: düzeltme. Pazarlamacı: basın | Yayına hazır oyun |
| Demo Day ve çıkış | Kurucu: sunum. Pazarlamacı: duyuru | Puan ve gelir |

Aşama yüzdeleri `05-PAZAR.md`'deki kampanya anlarıyla aynı. Aşamalar bugün sadece yazı, her aşamada aynı üretim hesabı çalışır.

**Eksik meslek olursa:**

| Eksik | Ne olur |
|---|---|
| Programcı ya da tasarımcı | Kurucu odağıyla kapatır, üretim yavaşlar, oran kayarsa puan düşer (zaten böyle) |
| Sanatçı, sesçi | İşi tasarımcı normal hızda yapar, bonus yok |
| Testçi, yapımcı, pazarlamacı | Bugünkü sayılar geçerli, bonus yok |

Kural: **eksik meslek ceza değil, kaçan bonustur.** Yoksa 6 kişiyle büyük oyun çıkmaz.

**Gerçekte de böyle:** Küçük ekipte bir kişi birden çok rol üstlenebilir [12]. Yeni bağımsız stüdyolar çoğunlukla tasarımcısız başlar, sonra ihtiyaç duyar [13]. Programcı kendi hatasını zor bulur, testi başkasının yapması iyidir [11][12].

**Önerilen sıra (bizim yorumumuz):** Programcı → Tasarımcı → Sanatçı → türe göre ikinci programcı ya da tasarımcı → Testçi veya Pazarlamacı. Sesçi ve yapımcı en son.

## İşe alım akışı

```
Meslek seç -> 3 aday gelir -> karşılaştır -> teklif ver -> kabul / karşı teklif / ret -> masaya oturur
```

```
+-- Ekibe katıl ---------------------------- Ekip 2/6 | Para 612 --+
| Meslek: [Programcı] [Tasarımcı]    Bütçe: [0] [50] [150] (sonra) |
| +--------------------+--------------------+--------------------+ |
| |      (yüz)         |      (yüz)         |      (yüz)         | |
| | Zeynep Kaya        | Mert Polat         | Ece Demir          | |
| | Beceri  ** (2/sn)  | Beceri  * (1.6/sn) | Beceri *** (2.5/sn)| |
| | Maaş    1.10       | Maaş    0.80       | Maaş    1.45       | |
| | İstek   Kahve      | İstek   Mola       | İstek   İyi oyun   | |
| | Özellik (sonra)    | Özellik (sonra)    | Özellik (sonra)    | |
| | [   Seç   ]        | [   Seç   ]        | [   Seç   ]        | |
| +--------------------+--------------------+--------------------+ |
| Zeynep'e teklif:  [Düşük 1.00]  [İstediği 1.10]  [Cömert 1.25]   |
| İşe alma 300 | Kalan para 312 | Ekip maaşı 1.05 -> 2.15 / sn     |
|                                       [Yeni liste 50]  [Kapat]   |
+------------------------------------------------------------------+
```

1. **Meslek:** Tasarım Belgesi'nde eksik görünen rol önceden seçili gelir.
2. **Adaylar:** Üç kart. Liste her oyun çıkışında ücretsiz yenilenir, erken yenilemek 50.
3. **Karşılaştır:** En hızlı ve en ucuz aday yeşil yazılır. Altta kalan para ve yeni toplam maaş görünür.
4. **Teklif:**

| Teklif | Maaş | Sonuç | Başlangıç morali |
|---|---|---|---|
| Düşük | İstediğinin %90'ı | %50 kabul, %35 karşı teklif, %15 ret | 60 |
| İstediği | %100 | Kesin kabul | 70 |
| Cömert | %115 | Kesin kabul | 85 |

5. **Karşı teklif:** "1.10 olursa gelirim." Kabul et ya da vazgeç, ikinci tur yok. Ret gelirse kart kapanır, 300 kesilmez.
6. **Katılma:** 300 kesilir. Kişi kapıdan girer, koridordan yürür, boş masasına oturur ([Kişilerin davranışı](#kişilerin-davranışı)).

İşe alma ekranı `ProjeSec`'te açılır. Üretim sırasında da açılırsa zaman durmalı, yoksa oyuncu kart okurken maaş işler.

### İlk kişi ve sonrakiler

| | İlk kişi | Sonraki kişiler |
|---|---|---|
| Amaç | Tek başınalıktan çıkmak, küçük oyunu iki kat hızla bitirmek | Orta (3 kişi) ve Büyük (5 kişi) kilidini açmak |
| Adaylar | Üçünden en az biri ★2, şanssız başlangıç olmaz | Tamamen rastgele |
| Maaş beklentisi | Taban | Maaşlı her çalışan için **+%3** (6. kişide +%12) |
| Para | 500'ün 300'ü gider, 200 kalır | Proje maliyeti de düşünülmeli, "Kalan para" önemli |
| Ekip uyumu | Yok | Sonra: özellikler ekibi %90-110 arası etkiler |
| Yer | 5 boş masa | Masa doluysa düğme kapalı: "Ofis dolu 6/6" |
| Fazla kadro | Olmaz | Önerilen sayıyı aşan kişi yarı hızda çalışır, tam maaş alır |

## Rastgele aday

| Beceri | İhtimal | Hız çarpanı | Üretim/sn | Taban maaş |
|---|---|---|---|---|
| ★ | %45 | 0.80 | 1.6 | 0.75 |
| ★★ | %40 | 1.00 | 2.0 | 1.00 |
| ★★★ | %15 | 1.25 | 2.5 | 1.35 |

★3 puan başına biraz pahalı ama masa sayısı sınırlı ve hız zaman kazandırır. ★1 ucuz ama yavaş. Üçünün de yeri var.

**Tekrar etmeme:**

- `Roll` çağrısına **ekip + o an ekrandaki adaylar** verilir. Yoksa iki kartta aynı kişi çıkabilir.
- Görünüşü (`EmployeeLook`) sakla. Karttaki kişiyle masadaki kişi aynı olmalı.
- Ayrılan kişinin adı da listede kalır, hemen geri gelmez (sonra).
- `Roll` 50 denemede bulamazsa son denediğini verir, yani tekrar çok düşük ihtimalle mümkün.

**Özellikler (sonra).** Kişi başı bir tane. Software Inc.'teki gibi çoğu iki taraflı:

| Özellik | İyi yanı | Kötü yanı |
|---|---|---|
| Hızlı eller | Hız +%10 | Ekip enerjisi %5 daha hızlı düşer |
| Sakin | Ekip enerjisi %5 daha yavaş düşer | Hız -%5 |
| Takımcı | Uyum +%3 | Yok, daha nadir çıkar |
| Yalnız kurt | Hız +%10 | Uyum -%4 |
| Kahveci | Kahve makinesi varsa hız +%10 | Yoksa -%5 |
| Pazarlıkçı | Tecrübeli: en az ★2 | Zam isteği %10 yerine %15 |
| Sadık | Zammı 2 yerine 3 oyunda bir ister | Yok, daha nadir çıkar |
| Yeni mezun | Maaş -%15, 3 oyun sonra +1★ | ★1 başlar |

## Maaş

```
beklenti = tabanMaas(★) * meslekKatsayisi * (1 + 0.03 * maasliCalisan) * rastgele(0.95, 1.05)
           sonuç 0.05'e yuvarlanır
```

**Katsayı nereden geliyor?** GDC 2025 raporunda ABD ortalama yıllık ücretleri [14]:

| Alan | Ortalama | Oran | Oyunda |
|---|---|---|---|
| Programlama (test de bunun içinde) | $150K | 1.06 | Programcı 1.05 |
| Oyun tasarımı | $133K | 0.94 | Tasarımcı 0.95 |
| Görsel sanatlar | $124K | 0.88 | Sanatçı 0.90 |
| Ses | $132K | 0.93 | Sesçi 0.95 |
| İş ve pazarlama | $134K | 0.95 | Pazarlamacı 0.95 |
| Yönetim (yapımcı, ama üst yönetici de içinde) | $160K | 1.13 | Yapımcı 1.10 |

**Ölçekleme:** 1.00 = programcı ile tasarımcının ortalaması ($141.5K) = oyundaki saniyelik 1 maaş. Oranı aldık, tutarı almadık. Testçi için ayrı rakam yok, 0.80 bizim tahminimiz. Rakamlar ABD içindir, Türkiye'yi temsil etmez.

### Zam

- Kişi işe girişinden ya da son zammından **2 oyun** sonra zam ister.
- İstek **maaşın %10'u**, en az 0.10. Hiçbir istek mevcut maaşın %25'ini geçmez.
- Sonuç ekranından sonra **en fazla bir kişi** ister. En uzun bekleyen öne geçer.

| Cevap | Etki |
|---|---|
| Kabul | Maaş artar, moral +15, sayaç sıfırlanır |
| Reddet | Moral -35, bir sonraki oyundan sonra yine ister |
| Yarısını ver (sonra) | Yarım zam, moral değişmez |

### Moral ve ayrılma

Moral kişiye özel (0-100). **Enerji** ayrı kalır: ekibin tek çubuğu, üretim sırasında düşer. Moral sadece oyun çıkınca değişir.

| Moral | Etki |
|---|---|
| 85 ve üstü | Hız +%5 |
| 40-84 | Normal |
| 40 altı | Hız -%10, isim kırmızı: "Ayrılmayı düşünüyor" |
| 25 altı | Sonuç ekranından sonra ayrılır, masa boşalır |

- Puan 8 ve üstü: herkese +10. Puan 5 altı: herkese -10.
- Ayrılan için para ödenmez, yerine almak yine 300.
- Ekip 3 ya da 5 kişinin altına düşerse Orta/Büyük yeniden kilitlenir. Küçük oyun kurucuyla her zaman yapılabilir, oyun tıkanmaz.
- Oyuncunun işten çıkarması yine yok.

### İstekler

Her aday kartında bir istek yazar. Hepsi oyunda zaten olan şeylere bakar.

| İstek | Karşılanma |
|---|---|
| Kahve | Kahve makinesi alınmış |
| Mola | Son projede Mola kartı seçilmiş |
| İyi oyun | Son oyun 8 ve üstü |
| Sevdiği tür (sonra) | Son oyun o türde |
| Yol arkadaşı (sonra) | Aynı meslekten ikinci kişi var |

- **Karşılanırsa:** moral +15, kişi başına bir kez. Kartta yeşil tik.
- **Karşılanmazsa:** ilk 2 oyunda etkisi yok, sonra her oyunda -5.
- Kahve makinesi ya da enerji kesilirse (`04`'teki kesme sırası) o isteği listeden çıkarın, yoksa hep -5 olur.

## Hesap: iflas ettirir mi

**Tek kişi:** İkinci çalışan olarak ★2 programcı Zeynep: 1.00 x 1.05 x 1.03 = 1.08, yuvarlanınca **1.10**. İki oyun sonra zam ister: 0.10, yeni maaş **1.20**.

**En dar yer, ilk Orta oyuna gidiş.** Ekip ★2 programcı ve ★2 tasarımcı. Puan 8, kampanyasız, türde rakip yok, gelirler yuvarlak:

| Adım | Para |
|---|---|
| Başlangıç | 500 |
| Programcı al (-300) | 200 |
| Küçük oyun: 16 gün maaş -17, gelir +429 | 612 |
| Tasarımcı al (-300) | 312 |
| İkinci küçük oyun: maaş -22, gelir +429 | 719 |
| Orta RPG + Dallanan hikâye (-480) | 239 |
| 55 gün maaş (-114) | **125, batmadı** |

Aynı yol en pahalı ikiliyle (iki ★3, Cömert teklif) yaklaşık **75** ile biter. İkinci küçük oyunu atlayıp doğrudan Orta'ya geçilirse 312 para, maliyet ve maaşa **yetmez**. Panelin kırmızı uyarısı bu yüzden şart.

**En pahalı ekip, Büyük RPG** (Dallanan hikâye + Açık dünya, toplantısız):

| Ekip | Süre | Maaş/sn | Toplam maaş |
|---|---|---|---|
| Bugünkü sistem, 5 kişi | 140 gün | 5.00 | 700 |
| Hepsi ★ | 175 gün | 3.95 | 689 |
| Hepsi ★★★, Cömert teklif | 110 gün | 8.75 | 963 |

Fark en fazla 263. Oyunun 7 puandaki geliri 8700 (pazar çarpanı hariç).

**Simülasyon:** Gerçek ekonomi kodunun kopyasında, pazar açık. Dikkatli oyuncu 300, paraya bakmayan oyuncu 1000 oyun. "Düşük" teklif, istekler ve özellikler denenmedi.

| Oynayış | Dikkatli: kazanma | Ortanca süre | Paraya bakmayan: kazanma |
|---|---|---|---|
| Bugünkü sistem (herkes aynı) | %100 | 210 gün | %26 |
| En uygun adayı seçen, zammı veren | %100 | 178 gün | %24 |
| Rastgele aday, zammı veren | %100 | 209 gün | %24 |
| Hep en pahalı aday + Cömert teklif | %100 | 174 gün | %18 |
| En uygun aday, zammı hep reddeden | %100 | 189 gün | %22 |

- Yeni sistem dikkatli oyuncuyu batırmıyor, iyi seçim oyunu yaklaşık %15 kısaltıyor.
- Paraya bakmadan en pahalıyı almak riski artırıyor. İstediğimiz de bu.
- Oyun yaklaşık 5 proje sürdüğü için ayrılma seyrek (zammı hep reddeden dikkatli oyuncuda, baştan sona 5 oynayışta 1 kişi).
- Bu bot `01` ve `05`'teki denemelerin botu değil. Sayıları o tablolarla değil, kendi içinde karşılaştırın. Gerçek oyuncuyla denenmedi.

## Kişilerin davranışı

Yürüme serbest gezinti değil: herkesin bir **yeri** ve bir **işi** var, aşama değişince yeni yerine yürür.

| Ne zaman | Kim | Ne yapar |
|---|---|---|
| İşe alındı | Yeni kişi | Kapı → turnike → koridor → ofis kapısı → kendi masası, oturur. Birden çok kişi 1.2 sn arayla girer |
| Proje seçimi | Herkes | Masada oturur, arada konuşur, daha sık mola verir |
| Üretim | Herkes | Klavyede yazar, 8-20 saniyede bir arkasına yaslanıp düşünür |
| Üretim, kısa mola | Tek kişi | Kahve makinesine (yoksa tahtaya) yürür, 3-6 sn durur, döner. Enerji 45 altındaysa daha sık |
| Toplantı başladı | Herkes | Sırayla kalkar, toplantı masasına yürür, oturur, dönüşümlü konuşur |
| Kart seçildi | Herkes | Masasına döner, yazmaya başlar |
| Demo Day | Herkes | Kurucu sahnede konuşur, ekip amfide, jüri masada (kısa geçiş, yürüme yok) |
| Ayrıldı | O kişi | Masasından kalkar, kapıdan çıkar, kaybolur |

- Davranış sadece görüntüdür. Üretim, maaş ve enerji yürümeyi **beklemez**, denge değişmez.
- Aynı anda en fazla bir kişi molada, ofis boş görünmesin.
- **Hareketler:** bekleme, ayakta konuşma, yürüme, oturma, oturarak konuşma, yazma. Yazma bizim, diğerleri Quaternius Universal Animation Library (CC0).

| Dosya | İş |
|---|---|
| `Characters/PersonRig.cs` | Animasyonları yumuşak geçişle oynatır |
| `Characters/PersonBrain.cs` | Kişinin kararı ve yürümesi. `OfficePaths`: eşyaların etrafından dolaşan yol |
| `Game/OfficeView.cs` | Aşamaya göre herkesi yerine gönderir |
| `BlenderSource/build_rigged_people.py` | `Rig_*.fbx` ve `Anim_*.fbx` dosyalarını üretir |

Bilinen sınır: yollar elle konmuş noktalardan geçer. İnşaat modunda koridora eşya konursa kişi içinden geçer.

## Bugün

15:35'e kadar yetişecek en küçük hâl. Görev 4'ün **sadece işe alma maddesinin** yerine geçer. Boyut kilitleri, kazanma/kaybetme, Tekrar ve F1-F3 aynen kalır. Her adımın sonunda oyun çalışır, süre bitince dur.

- [ ] **Adım 1:** Kişi listesi, 3 aday kartı (isim, ★, maaş), "İstediği" fiyattan işe al, boş masada belirsin. Mevcut iki meslek.
- [ ] **Adım 2:** Düşük / Cömert teklif, karşı teklif, ret.
- [ ] **Adım 3:** Çıkıştan sonra zam penceresi, moral, ayrılma.
- [ ] **Adım 4 (vakit kalırsa):** Kahve, Mola, İyi oyun istekleri.

**Adım 1 yetmezse:** eski iki düğme kalsın, yanına rastgele isim yazılsın. Hiçbir sayı değişmez.
**Adım 4 yapılmazsa** kartta İstek satırını gösterme. Etkisi olmayan bilgi yanıltır.
Kartta yüz çizmek zorunlu değil, isim ve gömlek rengi yeter.

**Demo cümlesi:** "Üç aday geldi. Hızlı olan pahalı, ucuz olan yavaş. Hangisini alalım?"

## Sonra

1. Kahve içme, tahtaya yazma gibi özel hareketler
2. Özellikler ve ekip uyumu
3. Sanatçı ve Testçi, sonra diğer meslekler
4. Arama bütçesi: 0 / 50 / 150 → 3 / 4 / 5 aday, ★3 ihtimali %15 / %20 / %30
5. Tanınırlık her 10 puanda ★3 ihtimalini +%5 artırır
6. Yarım zam, "Sevdiği tür", "Yol arkadaşı", çalışanın zamanla ★ kazanması
7. Eşitlik: aynı meslekte %25'ten fazla maaş farkı varsa düşük alan zam ister

## Kod (bugünlük hâl)

> **Bu kod yazıldı ve test edildi, yeniden yazmayın.** Dosyalar: `Assets/Scripts/Economy/Employee.cs`, `GameState.cs`, `Assets/Scripts/Team/TeamLooks.cs`. Kullanımı `03-KOD.md`'de. Aşağıdaki taslaktan farkı: `HireProgrammer()` ve `HireDesigner()` duruyor, adayları `GameState` tutuyor, istekler de hesaplanıyor.

`GameState` saf C# kalsın: görünüşü (`EmployeeLook`) ekran tarafı saklar, `Employee.Id` ile eşler.

```csharp
// Employee.cs
using System;

namespace StartGate
{
    public enum Offer { Dusuk, Istedigi, Comert }
    public enum OfferReply { Kabul, KarsiTeklif, Ret }
    public enum Wish { Kahve, Mola, IyiOyun }

    public class Employee
    {
        public int Id, Desk;              // Desk: OfficeSpots.Desks sırası, 1-5
        public string Name;
        public Role Role;                 // Programci ya da Tasarimci
        public int Skill = 2;             // 1-3
        public float Wage = 1, Morale = 70;
        public int GamesSinceRaise;
        public Wish Wish;
        public bool WishDone;

        public float Speed => TeamConfig.SkillSpeed[Skill - 1]
            * (Morale >= 85 ? 1.05f : Morale < 40 ? 0.9f : 1f);
        public float RaiseAsk => Math.Min(Wage * TeamConfig.RaiseCap,
            Math.Max(TeamConfig.RaiseMin, TeamConfig.Round(Wage * TeamConfig.RaiseRate)));
        public bool WantsRaise => GamesSinceRaise >= TeamConfig.RaiseEvery;
        public bool WillLeave => Morale < TeamConfig.LeaveBelow;
    }

    public static class TeamConfig
    {
        public static readonly float[] SkillSpeed = { 0.80f, 1.00f, 1.25f };
        public static readonly float[] SkillWage = { 0.75f, 1.00f, 1.35f };
        public static readonly float[] SkillChance = { 0.45f, 0.40f, 0.15f };
        public const float ProgrammerWage = 1.05f, DesignerWage = 0.95f;
        public const float WagePerTeammate = 0.03f, WageSpread = 0.05f;
        public const int Candidates = 3, RerollCost = 50;

        // Sıra: Dusuk, Istedigi, Comert
        public static readonly float[] OfferRate = { 0.90f, 1.00f, 1.15f };
        public static readonly float[] OfferMorale = { 60, 70, 85 };
        public const float LowAccept = 0.50f, LowCounter = 0.35f;   // kalanı ret

        public const int RaiseEvery = 2;
        public const float RaiseRate = 0.10f, RaiseMin = 0.10f, RaiseCap = 0.25f;
        public const float RaiseYes = 15, RaiseNo = -35;
        public const float GoodGame = 10, BadGame = -10, LeaveBelow = 25;

        public static float Round(float v) => (float)Math.Round(v * 20) / 20;

        public static Employee Roll(Role role, int paidTeam, bool forceTwoStars, Random r)
        {
            double x = r.NextDouble();
            int skill = forceTwoStars ? 2 : x < SkillChance[0] ? 1 : x < SkillChance[0] + SkillChance[1] ? 2 : 3;
            float wage = SkillWage[skill - 1] * (role == Role.Programci ? ProgrammerWage : DesignerWage)
                * (1 + WagePerTeammate * paidTeam)
                * (1 + WageSpread * ((float)r.NextDouble() * 2 - 1));
            return new Employee { Role = role, Skill = skill, Wage = Round(wage), Wish = (Wish)r.Next(3) };
        }

        public static OfferReply Reply(Offer offer, Random r)
        {
            if (offer != Offer.Dusuk) return OfferReply.Kabul;
            double x = r.NextDouble();
            return x < LowAccept ? OfferReply.Kabul : x < LowAccept + LowCounter ? OfferReply.KarsiTeklif : OfferReply.Ret;
        }
    }
}
```

`forceTwoStars`: ekipte maaşlı kimse yokken ilk kart için `true`, diğerleri için `false`.

**`GameDesign.cs`:** sayı yerine kişi alan `Output`. Önce hızlılar sayılır, fazla kadro yarı hızda kalır. Dosyanın başına `using System.Linq;` ekle.

```csharp
public void Output(IEnumerable<Employee> team, out float code, out float design)
{
    code = GameConfig.WorkPerSecond * Effective(team, Role.Programci, RecommendedProgrammers);
    design = GameConfig.WorkPerSecond * Effective(team, Role.Tasarimci, RecommendedDesigners);
}

static float Effective(IEnumerable<Employee> team, Role role, int recommended) =>
    team.Where(e => e.Role == role).Select(e => e.Speed).OrderByDescending(s => s)
        .Select((s, i) => i < recommended ? s : s * GameConfig.OverstaffRate).Sum();
```

**`GameState.cs`:** dosyanın başına `using System.Linq;` ekle.

```csharp
public readonly List<Employee> Team = new List<Employee>();   // kurucu hariç
public int Programmers => Team.Count(e => e.Role == Role.Programci);
public int Designers => Team.Count(e => e.Role == Role.Tasarimci);
public float WagePerDay => Team.Sum(e => e.Wage);
int nextId = 1;

// Kabul ya da onaylanan karşı teklif sonrası. Karşı teklifte offer = Istedigi.
public bool Hire(Employee e, Offer offer)
{
    if (!CanHire) return false;
    Money -= GameConfig.HireCost;
    e.Wage = TeamConfig.Round(e.Wage * TeamConfig.OfferRate[(int)offer]);
    e.Morale = TeamConfig.OfferMorale[(int)offer];
    Join(e);
    return true;
}

void Join(Employee e)
{
    e.Id = nextId++;
    e.Desk = Enumerable.Range(1, GameConfig.MaxTeam - 1).First(d => Team.All(t => t.Desk != d));
    Team.Add(e);
}

// Continue() içinde, ProjeSec'e dönerken. Dönen kişi zam ister, null ise kimse istemiyor.
public Employee AfterRelease(float score)
{
    foreach (var e in Team)
    {
        e.GamesSinceRaise++;
        AddMorale(e, score >= 8 ? TeamConfig.GoodGame : score < 5 ? TeamConfig.BadGame : 0);
    }
    return Team.Where(e => e.WantsRaise).OrderByDescending(e => e.GamesSinceRaise).FirstOrDefault();
}

public void AnswerRaise(Employee e, bool yes)
{
    if (yes) { e.Wage += e.RaiseAsk; e.GamesSinceRaise = 0; }
    AddMorale(e, yes ? TeamConfig.RaiseYes : TeamConfig.RaiseNo);
}

// Her çıkıştan sonra çağır, zam isteyen olmasa da (varsa cevabından sonra). Dönenlerin karakterini sahneden kaldır.
public List<Employee> RemoveLeavers()
{
    var gone = Team.Where(e => e.WillLeave).ToList();
    Team.RemoveAll(e => e.WillLeave);
    return gone;
}

static void AddMorale(Employee e, float v) => e.Morale = Math.Max(0, Math.Min(100, e.Morale + v));
```

**Aynı dosyada değişecek yerler:**

- `Programmers` ve `Designers` alanları, eski `WagePerDay`, `HireProgrammer`, `HireDesigner` silinir.
- `Output(Programmers, Designers, ...)` geçen **üç yer** `Output(Team, ...)` olur: `Preview`, `Produce`, `MoneyAtFinish`.
- `CheatTeam` (F2) sayı artırmak yerine `Join(new Employee { Role = ..., Skill = 2 })` çağırır. İsim ve görünüşü ekran tarafı verir.
- `TeamSize` ve maaş hesapları kendiliğinden doğru çalışır.

**Ekran tarafı (`GameManager`):**

```csharp
readonly Dictionary<int, EmployeeLook> looks = new Dictionary<int, EmployeeLook>();
readonly System.Random rng = new System.Random();

public List<(Employee e, EmployeeLook look)> RollCandidates(Role role)
{
    var used = new List<EmployeeLook>(looks.Values);
    var list = new List<(Employee, EmployeeLook)>();
    for (int i = 0; i < TeamConfig.Candidates; i++)
    {
        var e = TeamConfig.Roll(role, state.Team.Count, state.Team.Count == 0 && i == 0, rng);
        var look = EmployeeFactory.Roll(role, used);
        used.Add(look);                       // aynı listede tekrar olmasın
        e.Name = look.name;
        list.Add((e, look));
    }
    return list;
}
// İşe alınınca: looks[e.Id] = look; sonra OfficeSpots.Desks[e.Desk] konumuna Spawn(look, slot, BodyPose.Sit)
```

`looks` içine kurucunun görünüşünü de `0` anahtarıyla koy, adaylar ona benzemesin.

## `01-MEKANIK.md`'de değişmesi gerekenler

| Yer | Şimdi | Olması gereken |
|---|---|---|
| Referans tablosu | "farklı yetenekler" alındı, "ekip liderleri" alınmadı | Aday listesi, teklif ve zam alındı. Lider yine yok |
| 1. bölüm sonu | "Sanatçı ayrı rol değil" | Bugün doğru. Sanatçı eklenince güncellenir |
| 2. Üretim | Programcı 2, Tasarımcı 2 | ★ ve morale göre: 1.6 / 2 / 2.5 |
| 2. Fazla kadro | Her fazla kişi yarı hızda | Aynı, ama en yavaşlar fazla sayılır |
| 2. Enerji | Tek ihtiyaç enerji | Enerji ekibin, moral kişinin |
| 3. Toplantı | "yürüme yok" | Artık yürünüyor: ekip masadan toplantıya, karttan sonra geri |
| 5. Büyüme | Kişi başı saniyede 1 maaş | Kişiye göre, ortalama yaklaşık 1 |
| 5. Büyüme | "İşten çıkarma yok" | Aynı, ama çalışan kendisi ayrılabilir |
| 5. Büyüme | Sıradaki masa | İlk **boş** masa (ayrılan olabilir) |
| Denge denemesi | Herkes aynı | Yeni sayılarla tekrarlanmalı |

Diğer dosyalar: `00-PLAN.md` "Karakter yürütme" yapılmayacaklar listesinde. `03-KOD.md` ekran tablosunda "Programcı al, Tasarımcı al" yerine "Ekibe katıl" olmalı. `05-PAZAR.md` "pazarlama için ayrı personel yok" diyor, Pazarlamacı bu yüzden sonrada.

## Doğrulayamadıklarımız

- Software Inc.'in maaş, moral ve ayrılma **formülleri** yayınlanmıyor. Buradaki bütün sayılar bizim.
- Kaynaklar farklı sürümlerden (2014'ten bugüne, çoğu Alpha dönemi). Bazı ayrıntılar bugünkü oyunda değişmiş olabilir.
- Aday ekranını oyunun içinde görmedik, wiki ve forum yazılarından çıkardık.
- Testçi maaşı ve küçük stüdyoda işe alma sırası için sayısal kaynak bulamadık.
- Türkiye'ye özel ücret verisi aranmadı.

## Kaynaklar

Software Inc.:

1. [Wiki: Quickstart Guide](https://softwareinc.coredumping.com/wiki/index.php/Quickstart_Guide)
2. [Wiki: Beginner's Tips](https://softwareinc.coredumping.com/wiki/index.php/Beginner%27s_Tips)
3. [Wiki: Teams](https://softwareinc.coredumping.com/wiki/index.php/Teams)
4. [Geliştirici blogu: kişilikler, 2014](https://softwareinc.coredumping.com/?p=466)
5. [Yama notları, Alpha 11 dönemi](https://store.steampowered.com/news/posts/?feed=steam_community_announcements&appids=362620&enddate=1614088925)
6. [Forum: yan haklar, stres, zam](https://steamcommunity.com/app/362620/discussions/0/3042732434760074176) (oyuncu görüşü)
7. [Forum: işe alım ve mülakat](https://steamcommunity.com/app/362620/discussions/0/594821545174207165)
8. [Forum: özellikler ve beceriler](https://steamcommunity.com/app/362620/discussions/0/4292566446032385734) (oyuncu görüşü)
9. [Forum: yıldızlı uzmanlıklar](https://steamcommunity.com/app/362620/discussions/0/603029004750983220) (oyuncu görüşü)
10. [Yama notları, Alpha 10 dönemi](https://store.steampowered.com/news/posts/?appgroupname=Software+Inc.&appids=362620&enddate=1539271216)

Oyun ekipleri ve ücretler:

11. [Game Developer: sağlam bir ekip kurmak](https://gamedeveloper.com/business/how-to-form-a-solid-development-team)
12. [Game Developer: rolleri birleştirmek](https://www.gamedeveloper.com/business/combining-game-development-project-roles-do-s-don-ts)
13. [GameAnalytics: bağımsız ekip için işe alım](https://www.gameanalytics.com/blog/hire-game-developer)
14. [GDC 2025 Game Industry Salary Report (PDF)](https://images.reg.techweb.com/Web/UBMTechweb/%7B4035aceb-a7d8-4c07-ac70-57e54f473744%7D_541450_GDC25_PDF_Game_Dev_Salary_Report.pdf) (ABD, 562 kişi, Temmuz 2025)
