# Modeller

Hepsi hazır ve Unity 6000.4.6f1'de denendi. Kaynak: `BlenderSource/`. Görüntüler: `Docs/ofis.png`, `Docs/amfi.png`, `Docs/bina.png`.

## Üç ayrı grup

| Grup | Klasör (`Assets/Resources/`) | Yerleşim |
|---|---|---|
| **Giriş katı** (ofis, lobi, amfi) | `Models/` | `office_layout.json` |
| **Bina kabuğu ve sokak** | `Models/City/` | `city_layout.json` |
| **Çalışanlar** | `Models/Characters/` | Kod üretir (`EmployeeFactory`) |

**Giriş kattayız**, zemin y = 0, sokak y = -0.22. Üst katlar tek modeldir (`BuildingShell`): uzaktan bina kapalı görünür, yakınlaşınca `OfficeCamera` kabuğu gizler.

## Kurallar

- Unity'de dönüş 0, ölçek 1, pivot tabanda. Ön taraf **+Z**.
- Renkler FBX malzemesinde. Koddan sadece `Shirt`, `SG_Jacket`, `SG_Skin`, `SG_Hair`, `SG_Pants`, `SG_CarPaint` değişir.

## Giriş katı

| Bölüm | Modeller |
|---|---|
| Ofis (8 x 8 m) | `Room`, `Desk`, `Chair`, `PC`, `MeetingTable`, `Screen`, `Whiteboard`, `CoffeeMachine`, `PhoneBooth`, `Plant` |
| Lobi | `GroundFloor`, `RevolvingDoor`, `Reception`, `BookWall`, `YellowSofa` |
| **Amfi (konferans, Demo Day)** | `Amphitheater`, `Sign` (yosun duvar + resmî logo), `StageScreen` (mor LED), `JuryTable` |

Bütün kişi yerleri kodda hazır: `Assets/Scripts/View/OfficeSpots.cs` (`Desks`, `Meeting`, `Presenter`, `Jury`, `Audience`).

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

**Bilerek değiştirilen:** Gerçek teras binanın diğer cephesinde, tek açıdan görünsün diye çatıya alındı. Amfinin ofise göre yeri oyun görüşüne göre seçildi. Bina gerçeğinden biraz geniş.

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

**Neden Quaternius Universal Base Characters değil:** Ücretsiz (CC0) ve kaliteli, ama 6 karakterin hepsi iç çamaşırlı, modern kıyafet yok, ortalama 13 bin üçgen. Yazarın giysi paketi fantastik temalı. Bizim çalışanlar 2-3 bin üçgen ve ofisle aynı stilde. Paketin gövde + saç + ten mantığını aldık.

## Yeniden üretmek

Blender'da `BlenderSource/build_people_city.py` çalıştırılır, sonra `build_all()` ve `export_all(".../Assets/Resources/Models")`.
