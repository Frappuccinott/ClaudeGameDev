# Kod yapısı

**Motor:** Unity 6000.4.6f1, C#. İki bilgisayarda da aynı sürüm. Sıralı işler `04-GOREVLER-EMIN.md` içinde.

**Repo:** Unity projesi repo kökünde (`Assets/`, `Packages/`, `ProjectSettings/`).

## Oyun durumları

```
ProjeSec -> Uretim <-> Toplanti
               |
               v
            DemoDay -> Cikis -> Sonuc -> ProjeSec
                                  |
                                  v
                                Bitis  (kazanma; kaybetme maaş işlerken gelir)
```

## Dosyalar

| Dosya | İş |
|---|---|
| `GameConfig.cs` | `01-MEKANIK.md` ve `05-PAZAR.md` içindeki bütün sayılar. Başka yerde sayı yok |
| `GameState.cs` | **Tek para burada**, `BuildMode.Money` da bunu kullanmalı. Ekip, enerji, aktif proje, son tür. Saf C#, sahneye dokunmaz |
| `GameDesign.cs` | Tasarım Belgesi seçimi (ad, tür, boyut, özellikler, fiyat) ve `01-MEKANIK.md` 1. bölümdeki hesap. Saf C#. Panel de oyun da aynı hesabı kullanır |
| `ReleaseMarket.cs` | (Emin'in eşya marketiyle karışmasın diye bu ad) Takvim, 5 rakip, hype, pazar payı, `pazarCarpani` (`05-PAZAR.md`). Saf C# |
| `GameManager.cs` | Durum geçişleri, her karede üretim, enerji, maaş |
| `OfficeView.cs` | Kişileri masa / toplantı / Demo Day noktasına taşır |
| `GameUI.cs` | Bütün ekranlar |

## Ekonomi kodu hazır (`Assets/Scripts/Economy/`)

`GameConfig`, `GameDesign`, `ReleaseMarket` ve `GameState` yazıldı. Unity'ye bağlı değiller. **Emin'e kalan: `GameManager` ve ekranlar.** Formül yeniden yazılmaz, ekran sadece okur ve metot çağırır.

```csharp
using StartGate;
public class GameManager : MonoBehaviour
{
    public GameState State { get; private set; } = new GameState();
    void Update() => State.Tick(Time.deltaTime);   // sadece üretimde ilerler
}
```

| `State.Phase` | Ekran ne okur | Düğme ne çağırır |
|---|---|---|
| `ProjeSec` | `Preview(design)`: `Days`, `ScoreMin/Max`, `MoneyLeft`, `Problem`. `design`: `Cost`, `Interest`, `RecommendedProgrammers`, `Matches(f)` (yeşil) | `Start(design)`, `BuyCoffee()`. İşe alma: aşağıdaki bölüm |
| `Uretim` | `Project.Progress`, `Project.CodeRatio`, `Project.Design.IdealCodeRatio`, `Project.Hype`, `Energy` | `Focus = ...`, `RunCampaign(i)`. Açık mı: `CanRunCampaign(i)`, kırmızı mı: `CampaignIsRisky(i)` |
| `Toplanti` | | `ChooseMeeting(kart)` |
| `DemoDay` | `Project.Design.Name` | `Present(tarz)` |
| `Cikis` | `Project.Jury`, `Project.Score`, `PreviewRelease(secim)`: `Income`, `Wage`, `Available` | `Release(secim)` |
| `Sonuc` | `LastRelease`: `Share`, `Refund`, `Copies`, `Income` | Zam penceresi (aşağıda), sonra `Continue()` |
| `Kazandi`, `Batti` | `PlayerRank`, `Companies()` | `State = new GameState()` |

- Hep: `Money`, `WagePerDay`, `Date`, `Market.Upcoming()` (takvim), `Companies()` (tablo).
- `PhaseChanged` olayıyla kamera ve kişiler taşınır, `News` olayı Postası satırıdır.
- **Eşya marketi:** `BuildMode` kendi parası yerine `State.TrySpend(fiyat)`, vazgeçince `State.Refund(fiyat)` kullanır.
- `Present` çağrılınca `Phase` hemen `Cikis` olur: jüri puanlarını o ekranda sırayla aç, sonra çıkış düğmelerini göster.
- `F1` `CheatMoney()`, `F2` `CheatTeam()`, `F3` `SkipToEvent()`.
- Süre yetişmezse: `GameConfig.RivalsEnabled = false`, `GameConfig.CampaignsEnabled = false`.

## Oyun ekranları hazır (`Assets/Scripts/Game/`)

**En kısa yol: `Assets/Scenes/StartGate.unity` sahnesini aç, Play'e bas.** Market dahil oyun baştan sona oynanıyor. `Game.unity` aynı oyunun marketsiz hâli. Kullanım tabloları artık sadece başvuru için, ekranları yeniden yazma.

| Dosya | İş |
|---|---|
| `GameManager.cs` | Zaman, yeni oyun, `F1`/`F2`/`F3`. Boş nesneye eklenir, bina ve kamerayı kendisi kurar |
| `OfficeView.cs` | Kişileri masaya, toplantıya, Demo Day'e yerleştirir, kamerayı çevirir |
| `MainMenu.cs` | Giriş ekranı: logo, Oyuna gir, Ayarlar (müzik, ses düzeyi, tam ekran), Oyundan çık. Arkada `OfficeCamera.Orbit()` ile kamera binanın çevresinde döner. Açıkken `GameManager.InMenu` doğrudur, `LeaveMenu()` açılışı başlatır |
| `Arrival.cs` | Açılış: otobüs (`View/Bus.cs`) durağa gelir, kurucu iner, binaya girip masasına oturur, sonra oyun ekranları gelir. Oynarken `GameManager.Arriving` açıktır ve ekranlar gizlidir. Boşluk, Enter, Esc ya da Atla geçer |
| `GameUI.cs` | Bütün ekranlar, kodla kurulur. Sürüklenebilir pencereler; renkler dosyanın başında tek yerde |
| `Portraits.cs` | Çalışanın 3B modelinden yüz fotoğrafı: `Portraits.Of(look)` |

Build Settings'te ilk sahne `StartGate.unity`.

`GameManager` olan sahnede `HiringOffice` ve `GameFlow` kendini kurmaz: takvim, maaş ve işe alma `GameManager`'dadır. Diğer sahnelerde eskisi gibi çalışır.

Emin'in işlerinden buraya bağlananlar: adayların yaşı ve kişiliği (`CandidateGenerator` verir, `TeamLooks` kişiye yazar, dengeyi değiştirmez), müzik (`MusicPlayer`, düğmesi `GameUI`'de sağ üstte) ve market eşyalarının etkisi (`02-MODEL.md`, Market).

## Ekip kodu hazır (`Economy/Employee.cs`, `Team/TeamLooks.cs`)

Tasarımı `06-EKIP.md`'de. Kurallar `GameState` içinde, isim ve görünüş `TeamLooks` içinde. Ekrana kalan sadece kartlar.

```csharp
var looks = new TeamLooks(State);                 // State ile birlikte bir kez, Tekrar'da yeniden
State.Joined += e => looks.Spawn(e, Masa(e.Desk), BodyPose.Sit);   // Masa: OfficeSpots.Desks[e.Desk] konumundaki boş obje

State.OpenHiring(Role.Programci);                 // ekran açılınca ya da meslek sekmesi değişince
foreach (var c in State.Candidates)
{
    var look = looks.Of(c);                       // look.name, look.shirt, look.hairColor
    // karta: c.Skill (yıldız), c.WageFor(Offer.Istedigi), kalan para = State.Money - GameConfig.HireCost
}
State.MakeOffer(c, Offer.Istedigi);               // Kabul / KarsiTeklif / Ret / Olmaz
```

- **En az bu yeter:** 3 kart ve `MakeOffer(c, Offer.Istedigi)`. İkinci adım: Düşük ve Cömert düğmeleri.
- **Kart ekranı yetişmezse:** `HireProgrammer()` ve `HireDesigner()` ortalama birini alır, isim ve görünüş yine rastgele gelir.
- `RerollCandidates()` listeyi 50'ye yeniler. İşe alımdan ve her oyundan sonra yeni liste ücretsiz.
- İşe alma ekranı açıkken `Tick` çağırma, yoksa kart okurken maaş işler.
- **Zam (isteğe bağlı), `Sonuc` ekranında:** `var e = State.ReviewTeam();` null değilse sor, `State.AnswerRaise(e, evet)`. Sonra `State.RemoveLeavers()` dönenleri sahneden kaldır. Hiçbiri çağrılmazsa kimsenin morali değişmez, kimse ayrılmaz.
- Kartta `Wish` satırını sadece zam ekranı yapıldıysa göster (`TeamConfig.WishNames`).

## Hazır scriptler (Unity 6000.4.6f1'de denendi)

Modeller hazır, küp aşaması yok. `git pull` sonrası `Assets/Resources/Models/` yoksa modeller ve bu scriptler henüz gönderilmemiştir: onları bekleme, kod ve ekranlarla devam et.

| Script (`Assets/Scripts/`) | Kullanım |
|---|---|
| `View/LayoutSpawner.cs` | Boş nesneye ekle. Giriş katını, bina kabuğunu ve sokağı kurar |
| `View/OfficeCamera.cs` | Kameraya ekle. Sol tuşla sürükleme döndürür ve eğer (tam tur), sağ ya da orta tuşla sürükleme bütün sokakta kaydırır, tekerlek yakınlaştırır, Q/E döndürür. `ShowOffice()`, `ShowFloor()` (bütün giriş katı), `ShowStage()` (amfi), `ShowCity()` (bina). Yakınlaştıkça kabuk çatıdan aşağı eriyerek açılır, uzaklaşınca ya da sokağa bakınca kapanır. Kamera dışarıdayken kapıdan biri girerse `FollowInside()` ile onu izleyip içeri girer |
| `View/InteriorWalls.cs` | Giriş katının duvarları. Kameranın önünde kalan duvar yere iner, ötekiler yükselir. Duvarları `Room` ve `GroundFloor` modellerinden ayırır (ikisinde Read/Write açık olmalı), ön ve sağ duvarı kendisi kurar |
| `Resources/Shaders/Dissolve.shader` | Kabuğun ve komşu binaların noktalı geçişle kaybolması |
| `View/OfficeSpots.cs` | Masa, toplantı, sahne, jüri ve seyirci yerleri; `Walk`: kapıdan amfiye yürüyüş yolu |
| `View/RevolvingDoor.cs` | Döner kapı. `LayoutSpawner` ekler; yürüyen kişi iki kanadın arasından geçer, kapı onunla döner |
| `Characters/EmployeeFactory.cs` | Rastgele isim ve görünüş |

```csharp
using StartGate;
var look = EmployeeFactory.Roll(Role.Programci, ekip);          // ekip: List<EmployeeLook>
var go   = EmployeeFactory.Spawn(look, masaYeri, BodyPose.Sit); // masaYeri: Transform
```

- `EmployeeLook` nesnesini sakla: kişi toplantıya geçince aynı görünür.
- Demo Day'de kurucu için `BodyPose.Stand`.
- Kahve makinesi alınana kadar `Office` altındaki `CoffeeMachine` nesnesini kapat.
- Konumlar `OfficeSpots` içinde.
- **`Office` sahnesiyle birleştirme:** sahnedeki oda 10 x 7, model oda 8 x 8. Eski duvar ve zeminin görüntüsünü kapat, zemin collider'ı kalsın (modellerde collider yok). `OfficeGrid` 16 x 16 hücre olur, NavMesh yeniden bake edilir. Kamera için `CameraOrbit` ya da `OfficeCamera`, ikisinden biri.

## Ekranlar

| Durum | Ekranda ne var |
|---|---|
| Hep | Takvim şeridi, Şirketler düğmesi, para, saniyelik maaş, ekip sayısı, enerji çubuğu |
| ProjeSec | Tasarım Belgesi, kapalı başlar, alttaki Proje grubunda Belge tuşu açar ve kapatır: solda ad, tür, boyut, fiyat; ortada Ayrıntılar; sağda özellik kutuları; altta Geliştir. Programcı al, Tasarımcı al, Kahve makinesi al |
| Uretim | Süreç penceresi, açık başlar, başlıktaki eksi alta alır, alttaki Süreç tuşu geri açar: 3 kampanya düğmesi, hype, ilerleme, kod/tasarım çubuğu + ideal nokta, kurucu odağı, işe alma |
| Toplanti | 3 kart |
| DemoDay | Oyunun adı, Güvenli / Cesur, sonra 3 jüri puanı, asıl puan, satılan kopya, gelir, Devam |
| Cikis | Hemen / Söz verilen gün / Ertele, sonra pay, iade, gelir. Pazar yoksa atlanır |
| Bitis | Kazandın / Battın, şirket sıran, Tekrar |

## Demo tuşları

- `F1`: +5000 para
- `F2`: ekibi 6 kişiye tamamla
- `F3`: sıradaki toplantıya veya Demo Day'e atla
