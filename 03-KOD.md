# Kod yapısı

**Motor:** Unity 6000.3.6f1, C#. İki bilgisayarda da aynı sürüm. Sıralı işler `04-GOREVLER-EMIN.md` içinde.

**Repo:** Unity projesi repo kökünde (`Assets/`, `Packages/`, `ProjectSettings/`).

## Oyun durumları

```
ProjeSec -> Uretim <-> Toplanti
               |
               v
            DemoDay -> ProjeSec
               |
               v
             Bitis  (kazanma; kaybetme maaş işlerken gelir)
```

## Dosyalar

| Dosya | İş |
|---|---|
| `GameConfig.cs` | `01-MEKANIK.md` içindeki bütün sayılar. Başka yerde sayı yok |
| `GameState.cs` | Para, ekip, enerji, aktif proje, son tür. Saf C#, sahneye dokunmaz |
| `GameManager.cs` | Durum geçişleri, her karede üretim, enerji, maaş |
| `OfficeView.cs` | Modelleri yerleştirir, kişileri masa / toplantı / Demo Day noktasına taşır |
| `GameUI.cs` | Bütün ekranlar |

## Model takma

- `OfficeView`, `Assets/Resources/Models/` içinden `02-MODEL.md`'deki adla yükler.
- Dosya yoksa aynı ölçüde renkli küp koyar. Model gelince kod değişmez.
- Her model boş bir üst nesnenin altında durur; yön düzeltmesi tek ayardır.
- Konumlar `02-MODEL.md`'deki tablodan alınır.

## Ekranlar

| Durum | Ekranda ne var |
|---|---|
| Hep | Para, saniyelik maaş, ekip sayısı, enerji çubuğu |
| ProjeSec | 3 boyut, 3 tür, Başla. Programcı al, Tasarımcı al, Kahve makinesi al |
| Uretim | İlerleme, kod/tasarım çubuğu + ideal nokta, kurucu odağı, işe alma |
| Toplanti | 3 kart |
| DemoDay | Güvenli / Cesur, sonra 3 jüri puanı, asıl puan, gelir, Devam |
| Bitis | Kazandın / Battın, Tekrar |

## Demo tuşları

- `F1`: +5000 para
- `F2`: ekibi 6 kişiye tamamla
- `F3`: sıradaki toplantıya veya Demo Day'e atla
