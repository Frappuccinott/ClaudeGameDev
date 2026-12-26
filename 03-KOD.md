# Kod yapısı

**Motor:** Unity 6000.4.6f1, C#. İki bilgisayarda da aynı sürüm. Sıralı işler `04-GOREVLER-EMIN.md` içinde.

**Repo:** Unity projesi repo kökünde (`Assets/`, `Packages/`, `ProjectSettings/`).

## Oyun durumları

```
ProjeSec -> Uretim <-> Toplanti
               |
               v
            DemoDay -> Cikis -> ProjeSec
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

## Hazır scriptler (Unity 6000.4.6f1'de denendi)

Modeller hazır, küp aşaması yok. `git pull` sonrası `Assets/Resources/Models/` yoksa modeller ve bu scriptler henüz gönderilmemiştir: onları bekleme, kod ve ekranlarla devam et.

| Script (`Assets/Scripts/`) | Kullanım |
|---|---|
| `View/LayoutSpawner.cs` | Boş nesneye ekle. Giriş katını, bina kabuğunu ve sokağı kurar |
| `View/OfficeCamera.cs` | Kameraya ekle. Tekerlek yakınlaştırır, sağ tuş kaydırır, Q/E döndürür. `ShowOffice()`, `ShowStage()` (amfi), `ShowCity()` (bina). Uzaklaşınca bina kapanır |
| `View/OfficeSpots.cs` | Masa, toplantı, sahne, jüri ve seyirci yerleri |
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
- **`Office` sahnesiyle birleştirme:** sahnedeki oda 10 x 7, model oda 8 x 8. Eski duvar ve zeminin görüntüsünü kapat, zemin collider'ı kalsın (modellerde collider yok). `OfficeGrid` 16 x 16 hücre olur, NavMesh yeniden bake edilir. Kamera için `CameraOrbit` ya da `OfficeCamera`, ikisinden biri: model odanın arka ve sol duvarı sabit, tam tur dönünce görüşü kapatır.

## Ekranlar

| Durum | Ekranda ne var |
|---|---|
| Hep | Takvim şeridi, Şirketler düğmesi, para, saniyelik maaş, ekip sayısı, enerji çubuğu |
| ProjeSec | Tasarım Belgesi: solda ad, tür, boyut, fiyat; ortada Ayrıntılar; sağda özellik kutuları; altta Geliştir. Programcı al, Tasarımcı al, Kahve makinesi al |
| Uretim | 3 kampanya düğmesi, hype, ilerleme, kod/tasarım çubuğu + ideal nokta, kurucu odağı, işe alma |
| Toplanti | 3 kart |
| DemoDay | Oyunun adı, Güvenli / Cesur, sonra 3 jüri puanı, asıl puan, satılan kopya, gelir, Devam |
| Cikis | Hemen / Söz verilen gün / Ertele, sonra pay, iade, gelir. Pazar yoksa atlanır |
| Bitis | Kazandın / Battın, şirket sıran, Tekrar |

## Demo tuşları

- `F1`: +5000 para
- `F2`: ekibi 6 kişiye tamamla
- `F3`: sıradaki toplantıya veya Demo Day'e atla
