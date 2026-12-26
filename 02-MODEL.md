# Modeller ve oda

Kod bu isimlere, ölçülere ve pivotlara göre yazılıyor. Değişecekse önce Emin'e haber verin.

## Kurallar

- Birim metre, export öncesi scale/rotation uygulanmış
- Pivot: tabanın ortası, en alt noktada
- Her nesne ayrı **FBX**, dosya adı = nesne adı
- Düz renk materyal, low poly, doku yok
- Ön yüz Blender'da -Y. Unity'deki yönü ilk `Desk` export'uyla doğrulanacak

## Model listesi (yapım sırası)

| # | Ad | G x D x Y (m) | Adet | Oyundaki işi |
|---|---|---|---|---|
| 1 | `Desk` | 1.4 x 0.7 x 0.75 | 6 | Çalışma yeri, test export'u |
| 2 | `Room` | 10 x 7 x 3 | 1 | Zemin + arka duvar + sol duvar. Ön, sağ ve tavan açık |
| 3 | `Chair` | 0.6 x 0.6 x 1.0 | 12 | 6 masada, 6 toplantıda |
| 4 | `PC` | 0.6 x 0.3 x 0.5 | 6 | Monitör + klavye tek parça, masa üstüne konur |
| 5 | `Employee` | 0.5 x 0.6 x 1.3 | 6 | Oturur poz, rig yok, tişört materyali `Shirt` |
| 6 | `MeetingTable` | 1.1 x 2.4 x 0.75 | 1 | Toplantı ve Demo Day |
| 7 | `Screen` | 1.8 x 0.1 x 1.0 | 1 | Demo Day ekranı, duvarda |
| 8 | `CoffeeMachine` | 0.6 x 0.5 x 1.4 | 1 | Dolabıyla tek parça, satın alınınca görünür |
| 9 | `Sign` | 2.0 x 0.1 x 0.5 | 1 | StartGate tabelası |
| 10 | `Plant`, `Sofa`, `Whiteboard` | serbest | 1'er | Sadece dekor |

- **Olmazsa olmaz:** 1-7. **Kesilebilir:** sondan başa 10, 9, 8.
- Masa, sandalye, bilgisayar ve kahve makinesi hazır kütüphaneden de alınabilir. Vakti oda ve tabelaya ayırın, StartGate'i tanıtan onlar.
- `Shirt` rengi: kurucu sarı, programcı mavi, tasarımcı pembe.

## Referans oyunlarda ofisi ofis yapan şeyler

Startup Company incelemesinde sayılan eşyalar: masa, kanepe, bitki, kahve/atıştırmalık makinesi, beyaz tahta. Listemiz buna toplantı masası ve ekranı ekliyor. Modeller sıfırdan yapılacak, referans oyunların modelleri kopyalanmayacak.

## Oda planı (üstten, Unity koordinatı)

Odanın ortası (0, 0, 0). Arka duvar z = +3.5, sol duvar x = -5.

```
              arka duvar (z = +3.5)
   +--------------------------------------------+
   | [Kahve]      (Sign)              [Screen]  |
 s |                                            |
 o |  [4]     [5]     [6]            o +---+ o  |
 l |                                 o |TOP| o  |
   |                                 o +---+ o  |
   |  [1]     [2]     [3]                       |
   +--------------------------------------------+
      ÜRETİM ALANI              TOPLANTI / DEMO DAY
                                  kamera: sağ ön üst
```

| Nesne | x | y | z |
|---|---|---|---|
| Masa 1, 2, 3 | -3, -1, 1 | 0 | -1 |
| Masa 4, 5, 6 | -3, -1, 1 | 0 | 1.5 |
| Sandalye + çalışan | masayla aynı | 0 | masa z - 0.7 |
| `PC` | masayla aynı | 0.75 | masayla aynı |
| `MeetingTable` | 3.3 | 0 | 0.5 |
| Toplantı sandalyeleri | 2.4 ve 4.2 | 0 | -0.3, 0.5, 1.3 |
| `Screen` | 3.3 | 1.2 | 3.4 |
| `CoffeeMachine` | -4.5 | 0 | 3.1 |
| `Sign` | -1 | 2.2 | 3.4 |

- Masa 1 kurucunun. Yeni gelenler 2'den 6'ya oturur.
- Çalışanlar arka duvara bakar, monitör ekranları kameraya döner.
- Demo Day'de kurucu `Screen` önünde, (3.3, 0, 2.5) noktasında, sandalyesiyle birlikte. Ayakta poz yapılmayacak.

## Fotoğraflar gelince (Mustafa + Claude)

1. Fotoğrafları sohbete at: genel görünüm, duvarlar, tabela, ayırt edici eşya.
2. Blender'ı aç, MCP eklentisini bağla.
3. Oda oranı ve renkler fotoğraftan alınır, 14:10'da ölçüler sabitlenir. 10 x 7 şu an tahmin.
4. Claude sırayla modeller, her nesneden sonra ekran görüntüsüyle onay alınır.

Hedef birebir kopya değil, "burası StartGate" dedirten oda.
