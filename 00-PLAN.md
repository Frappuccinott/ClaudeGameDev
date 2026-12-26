# StartGate Studio (geçici ad)

**Tek cümle:** StartGate'teki odanda tek başına başlarsın, proje başlatır, ekibini toplantıya çağırır, Demo Day'de jüriye çıkarsın.

**Döngü:** Proje seç → üretim → toplantı → üretim → **Demo Day** → para → ekip büyür → daha büyük proje

**Demo anı:** Bütün ekip toplantı masasında, kurucu ekranın önünde, üç jüri puanı tek tek açılıyor.

## Kim ne yapıyor

| Rol | Dosya | İş |
|---|---|---|
| Emin | `04-GOREVLER-EMIN.md` | Unity: mekanik, UI, sahne |
| Mustafa | `02-MODEL.md` | Fotoğraflar, Blender onayı, FBX'leri Emin'e iletmek |
| Claude (Mustafa'nın bilgisayarı) | `02-MODEL.md` | Fotoğraflara bakıp Blender'da modellemek |

Kod modelleri beklemez: ilk sürüm küplerle çalışır, modeller aynı isimle sonra takılır.

## Git düzeni

- Emin: `Assets/Scripts/`, `Assets/Scenes/`, `Packages/`, `ProjectSettings/`
- Mustafa + Claude: `Assets/Resources/Models/` (FBX) ve `BlenderSource/` (.blend)
- Unity sahnesine sadece Emin dokunur, sahne dosyaları birleştirilemez.
- Her görev bitince commit + push, başlamadan önce `git pull`.
- Repo herkese açık: API anahtarı veya kişisel fotoğraf konmaz.

## Saatler (26 Aralık, bitiş 16:00)

| Saat | Emin | Mustafa + Claude |
|---|---|---|
| 14:00-14:10 | `01` ve `04`'ü oku, itiraz et | Fotoğrafları at, Blender'ı aç, oda ölçüsünü onayla |
| 14:10-14:25 | Görev 1: küplerle sahne | `Desk` test export'u, sonra `Room` |
| 14:25-14:50 | Görev 2: proje ve üretim | `Chair`, `PC`, `Employee` |
| 14:50-15:10 | Görev 3 ve 4: Demo Day, ekip | `MeetingTable`, `Screen`, `CoffeeMachine` |
| 15:10-15:20 | Görev 5: toplantı | `Sign`, dekor |
| 15:20-15:35 | Görev 6: modelleri tak | Birlikte |
| 15:35 | **ÖZELLİK DONDURMA** | **Yeni model yok** |
| 15:35-15:50 | Hata düzeltme, build | Demo metni, yedek ekran kaydı |
| 15:50-16:00 | Prova | Prova |

**Kontrol noktası 14:50:** Proje küplerle başlayıp bitmiyorsa kahve makinesi ve enerji iptal. Toplantı ve Demo Day kalır.

## Yapılmayacaklar

Karakter yürütme, serbest eşya yerleştirme, birden fazla oda, kayıt sistemi, araştırma ağacı, rakip stüdyolar, ana menü, serbest kamera.

## Vakit kalırsa (sondan kesilir)

1. Puan üretilince "+1" yazıları
2. Demo Day'de ses ve konfeti
3. Oyuna isim verme
4. Claude API ile jüri yorumu (anahtar build'e gömülmez)

## Demo (yaklaşık 1 dakika)

1. "Bu oda gerçek: şu an içindeyiz."
2. Küçük bir proje başlat, `F3` ile hızlandır, toplantıyı göster.
3. Demo Day'e çık, jüri puanlarını aç.
4. `F1` + `F2` ile dolu ofise geç, büyük projeyle kazan.
