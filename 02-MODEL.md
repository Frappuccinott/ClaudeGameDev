# Modeller

Hepsi hazır ve Unity 6000.4.6f1'de denendi. Kaynak: `BlenderSource/`. Görüntüler: `Docs/kat.png` (bütün giriş katı), `Docs/ofis.png`, `Docs/amfi.png`, `Docs/bina.png`.

## Üç ayrı grup

| Grup | Klasör (`Assets/Resources/`) | Yerleşim |
|---|---|---|
| **Giriş katı** (ofis, lobi, amfi) | `Models/` | `office_layout.json` |
| **Bina kabuğu ve sokak** | `Models/City/` | `city_layout.json` |
| **Çalışanlar** | `Models/Characters/` | Kod üretir (`EmployeeFactory`) |

**Giriş kattayız**, zemin y = 0, sokak y = -0.22. Üst katlar tek modeldir (`BuildingShell`): uzaktan bina kapalı görünür, yakınlaştıkça `OfficeCamera` kabuğu çatıdan aşağı açar.

## Kurallar

- Unity'de dönüş 0, ölçek 1, pivot tabanda. Ön taraf **+Z**.
- Renkler FBX malzemesinde. Koddan sadece `Shirt`, `SG_Jacket`, `SG_Skin`, `SG_Hair`, `SG_Pants`, `SG_CarPaint` değişir.

## Giriş katı

Sıra, StartGate videolarındaki gibi: **döner kapı → turnikeler → camlı koridor (iki yanda ofisler) → amfi**.

```
 y=13  +-------------------------------------+
       | yosun   amfi basamakları     mor    |
       | logo    (L biçimli)          ekran  |
       |         kolon      jüri             |
 y=4.2 +----------------+-----+--------------+
       |                |  k  |   ofis 2     |
       |   BİZİM OFİS   |  o  +--------------+
       |     8 x 8      |  r  |   ofis 1     |
 y=-4.2+----------------+-----+--------------+
       | banko  kitaplar turnike  mor duvar  |
 y=-8  +---------------- kapı ---------------+
      x=-4.2          4.2   7.2           12.6
```

| Bölüm | Modeller |
|---|---|
| Bizim ofis (8 x 8 m) | `Room`, `Desk`, `Chair`, `PC`, `MeetingTable`, `Screen`, `Whiteboard`, `CoffeeMachine`, `PhoneBooth`, `Plant` |
| Lobi | `RevolvingDoor`, `Turnstiles`, `Reception`, `BookWall`, `YellowSofa` |
| Koridor ve karşı ofisler | `GroundFloor` (zemin, camlar, mor kavisli duvar), `TeamOffice` (2 adet), `RollBanner` |
| **Amfi (konferans, Demo Day)**, 17 x 9 m | `Amphitheater`, `Sign` (yosun duvar + resmî logo), `StageScreen` (mor LED), `JuryTable` |

Bütün kişi yerleri kodda hazır: `Assets/Scripts/View/OfficeSpots.cs` (`Desks`, `Meeting`, `Presenter`, `Jury`, `Audience`, kapıdan amfiye `Walk`).

## Market

Sahne: `Assets/Scenes/StartGate.unity`. Oyun **tek masa, plastik sandalye ve en eski bilgisayarla** başlar. İşe alınana masa gelmez: masa, sandalye ve bilgisayarı oyuncu marketten alıp koyar. Görüntüler: `Docs/market.png`, `Docs/market-seviyeler.png`.

Software Inc.'teki gibi [yükseltme sırası](https://softwareinc.coredumping.com/wiki/index.php/Furniture_Modding) var. Şekiller oyunun [Steam görüntülerine](https://store.steampowered.com/app/362620/Software_Inc) bakılarak kendimiz çizildi (`BlenderSource/shop_models.py`).

| Grup | Başlangıç | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| Bilgisayar | Eski `OldPC` | 90'lar 100 `NinetiesPC` | Dizüstü 180 `Laptop` | Modern 280 `PC` | Holo 600 `HoloPC` |
| Sandalye | Plastik `CheapChair` | Ofis 60 `Chair` | Ergonomik 140 `ErgoChair` | Yönetici 240 `ExecChair` | |
| Masa | Ahşap `OldDesk` | Çalışma 120 `Desk` | Modern 260 `ModernDesk` | | |

**Bütün modeller `StartGate.unity` içinde kayıtlı**, Play'e basmadan görünür. Market modelleri lobide ve karşı ofislerde de duruyor. `office_layout.json` değişince `StartGate` nesnesindeki `LayoutSpawner` menüsünden "Yerleşimi sahneye yaz" seçilip sahne kaydedilir. Kahve makinesi satın alınana kadar gizlidir.

Dekor: Bitki 30, Işık 60, Dolap 80, Su Sebili 90, Kanepe 150, Otomat 300, Sunucu Dolabı 350, Atari Makinesi 400.

- **Filtre:** üstteki sekmeler (Hepsi, Bilgisayar, Masa, Sandalye, Dekor) grubu, "Param yetenler" ise o an alınabilenleri gösterir. Yeni eşyanın sekmesi `ShopModels` içindeki gruptan gelir.
- **Satın alınca** market kapanır, kamera ofise döner, ızgara açılır ve eşyanın kendi modeli imleçle gezer. Sol tık bırakır, R / sağ tık döndürür, Esc parayı geri verir. Konamayan yerde model kırmızıdır.
- **Düzenle** tuşu (Ofis grubu): tıklanan eşya ele alınır, aynı tuşlarla taşınıp döndürülür. Masa, sandalyesi ve bilgisayarıyla birlikte taşınır. Toplantı masası gibi hazır oda eşyaları taşınmaz.
- **Çalışma yeri** = masa + sandalye + bilgisayar (`Furniture.IsWorkplace`). Sandalye masanın önüne, bilgisayar üstüne oturur. `Workplaces` boş yerleri sırayla dağıtır. Yeri olmayan ayakta bekler ve çalışmaz (`Employee.HasWorkplace`), altta kırmızı uyarı çıkar.
- Yeni alınan daha iyi eşya eskisinin üstüne bırakılırsa onun yerine geçer.
- **Sahne farkı:** GameManager olan sahnede (`StartGate`) `GameFlow` ve `HiringOffice` kurulmaz, takvim ve işe alma GameManager'dadır. `Office` sahnesinde eskisi gibi çalışırlar.
- **Para** `GameManager.Instance.State` üzerinden harcanır. GameManager olmayan sahnede (`Office`) market kendi 500'üyle denenir.
- **Yeni eşya eklemek:** `ShopModels.Items` ve `FurnitureCatalog.Items` içine aynı ad ve fiyatla birer satır.
- Fiyatlar öneri, ekonomiyle dengelenmedi.
- **Etkileri** `GameConfig`'te, hesabı `GameState.SetGear` ve `AddDecor` içinde. Yalnızca GameManager olan sahnede işler:
  - Bilgisayar: o masadaki kişi seviye başına %3 hızlanır (Holo %12). Kurucuda da çalışır.
  - Sandalye ve masa: enerji tüketimi seviye başına %3 azalır, dolu masaların ortalaması alınır.
  - Dekor: her oyundan sonra farklı eşya başına herkese +1 moral, en çok +5. Aynı eşyanın ikincisi sayılmaz.
  - Etki masada oturana işler. Ayrılanın masası boşalır, sıradaki oturur.

## Gerçek binadan alınanlar

| Gerçekte | Modelde |
|---|---|
| Koyu gri panel çerçeve içinde dev cam cephe | 12 x 6 bölmeli, gökyüzü yansımalı cam, biri açık kanat |
| Döner kapı, aşağı daralan koyu saçak, beyaz logo | Aynı |
| Çatıda mor vurgulu beyaz üç boyutlu STARTGATE harfleri | Aynı |
| Camdan görünen beyaz banko, renkli dev kitaplar, sarı koltuk | Aynı, içeride de var |
| 216 m² teras: cam korkuluk, ahşap masa, koyu şemsiye, ikinci tabela | Çatıda |
| Amfi: L biçimli ahşap basamak, turuncu oturma, siyah sehpa, kırmızı perde, mor ekran, halka ışıklı kolon | Aynı, 4 basamak |
| Solda yuvarlak kule, sağda beyaz panelli bina, arkada gri blok | Aynı, bina görünsün diye geride |

**Bilerek değiştirilen:** Oyun kamerası içeriyi görsün diye koridorun camları 1 metrede kesik, tavan yok. Koridor gerçeğinden kısa. Bizim odanın koridorun solunda olması ve mor ekranın köşede durması tahmin. Gerçek teras binanın diğer cephesinde, tek açıdan görünsün diye çatıda.

Kaynaklar: [startgate.com etkinlik sayfası](https://www.startgate.com/event), [StartGate TEKMER](https://tekmer.startgate.com/tr), [Lexen Yapı proje sayfası](https://www.lexenyapi.com/projeler/startgate-plaza/).

## Çalışanlar: rastgele görünüş

**Kural:** renk tonu rolü anlatır (sarı kurucu, mavi programcı, pembe tasarımcı), geri kalan her şey kişiyi anlatır.

| Parça | Seçenek |
|---|---|
| Gövde | 2 beden x 3 kıyafet (kapüşonlu, tişört, ceket), oturur ve ayakta |
| Saç | 9 model (her beden için 5), 8 renk |
| Ten | 5 ton |
| Aksesuar | Gözlük, kulaklık, sakal |
| Pantolon | 4 renk |

Ekipte aynı isim ve aynı saç + kıyafet ikilisi tekrar etmez (2000 rastgele ekipte denendi, tekrar 0).

**Çalışanlar artık Quaternius Universal Base Characters'tan geliyor** (ücretsiz Standard sürüm, CC0, [quaternius.com](https://quaternius.com)). Parçalar `Assets/Resources/Models/People/` içinde.

- Kit iç çamaşırlı geliyor. Kazak, tişört, ceket, pantolon, ayakkabı, gözlük ve kulaklığı biz ekledik, erkek gövdeyi biraz incelttik.
- 2 gövde, 3 kıyafet, 5 saç, sakal, 5 ten, 8 saç rengi. Oturur ve ayakta poz.
- Kişi başı yaklaşık 16-20 bin üçgen. Kemikli sürümler (`Rig_*`, `Anim_*`) yürür, oturur ve klavyede yazar.
- İlk yaptığımız köşeli karakterler duruyor. Geri dönmek için `EmployeeFactory.UseQuaternius = false`.
- Yeniden üretmek: `blender -b --python BlenderSource/build_quaternius_people.py -- <kit klasörü> <Models/People klasörü>`

## Yeniden üretmek

Blender'da `BlenderSource/build_people_city.py` çalıştırılır, sonra `build_all()` ve `export_all(".../Assets/Resources/Models")`.
