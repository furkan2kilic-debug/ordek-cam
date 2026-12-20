<p align="center">
  <img src="docs/logo.png" width="128" alt="Ördek Cam logosu">
</p>

<h1 align="center">Ördek Cam</h1>

<p align="center">
  Saydam pencereler ve sürüklerken jöle gibi sallanma, başka programların içine kod eklemeden
</p>

<p align="center">
  <img src="https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white" alt="Platform">
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4" alt=".NET Framework 4.8">
  <img src="https://img.shields.io/badge/lisans-MIT-2ea44f" alt="MIT lisansı">
  <img src="https://img.shields.io/badge/diller-T%C3%BCrk%C3%A7e%20%7C%20English-orange" alt="Türkçe | English">
</p>

<p align="center">
  <a href="README.md">🇬🇧 English</a> · <b>Türkçe</b>
</p>

---

Ördek Cam, [Ördek Dock](https://github.com/furkan2kilic-debug/ordek-dock), [Ördek Live Wallpaper](https://github.com/furkan2kilic-debug/ordek-live-wallpaper) ve [Ördek Baloncuk](https://github.com/furkan2kilic-debug/ordek-baloncuk) ailesinden küçük bir tepsi uygulaması.

## Özellikler

- **Saydam pencereler.** Bütün normal pencereler seçtiğin opaklığı alır (%60–95). İstersen kullandığın pencere tam opak kalır.
- **Jöle pencereler.** Bir pencereyi başlığından tutup sürükle: tuttuğun nokta fareyi izler, uzak köşeler geriden gelip sallanır, bırakınca pencere yerine oturur. Üç yumuşaklık seviyesi var.
- **Kod ekleme yok.** Saydamlık, Windows'un kendi katmanlı pencere ayarıyla dışarıdan verilir. Jöle için Ördek Cam pencerenin bir görüntüsünü alır, sürükleme süresince gerçek pencereyi gizler ve görüntüyü yaylı bir ağ üzerinde çizer. Explorer'a ya da başka bir programa yama yapılmaz.
- **Videolar net kalır.** Video oynatıcı pencereleri ve YouTube, Netflix, Twitch gibi sitelerin açık olduğu tarayıcı pencereleri tam opak kalır (tepsiden açılıp kapanır, varsayılan açık).
- **Her ekran ölçeğinde doğru boyut.** Jöle, ölçeği kendi çizim katmanından okur; pencereler %125, %150 ve diğer ölçeklerde küçülmez.
- **Oyunlar için güvenli.** Tam ekran pencerelere hiç dokunulmaz. `cs2.exe`, `valorant.exe`, Steam, OBS ve diğer Ördek uygulamaları varsayılan olarak hariçtir; **Hariç tutulan programlar…** listesine kendi programlarını ekleyebilirsin.
- **Her şey geri gelir.** Çıkınca bütün pencereler eski haline döner. Ördek Cam bir gün çökerse, bir sonraki açılışta değiştirdiği pencereleri düzeltir.
- Türkçe ve İngilizce arayüz.

## Kurulum

1. [Son sürümden](https://github.com/furkan2kilic-debug/ordek-cam/releases/latest) **`OrdekCam-v1.0.1-win-x64.zip`** dosyasını indir.
2. Zip'i kalıcı bir klasöre çıkar, örneğin `C:\Programlar\Ordek Cam`.
3. `OrdekCam.exe`'yi çalıştır. Tepside bir ördek belirir.

Windows 10 ya da 11 ve .NET Framework 4.8 gerekir (Windows'ta hazır gelir).

## Kullanım

| | |
|---|---|
| **Tepsideki ördeğe sol tık** | Saydamlığı aç / kapat |
| **Sağ tık** | Opaklık, "öndeki pencere tam görünsün", jöle aç / kapat, jöle yumuşaklığı, hariç tutulan programlar, Windows ile başlat, dil, çıkış |

### Windows ile başlatma ve Görev Yöneticisi

Windows 11, Görev Yöneticisi'ni yönetici olarak çalıştırır ve normal bir programın yönetici penceresini değiştirmesine izin vermez. Bu yüzden **Bilgisayar açılınca başlat**, oturum açılınca Ördek Cam'i UAC sorusu olmadan yönetici olarak başlatan bir Görev Zamanlayıcı görevi oluşturur. Görevi oluşturmak için Ördek Cam'in bir kez yönetici olarak çalışması gerekir (`OrdekCam.exe`'ye sağ tık → *Yönetici olarak çalıştır*, sonra seçeneği işaretle).

## Sınırlar

- **Başlat menüsü:** Windows, Başlat menüsüne dışarıdan verilen saydamlığı yok sayar; cam görünümü ancak kod ekleyerek yapılabilir, bu uygulama bunu yapmaz.
- **WPF programları** kendi pencerelerinden saydamlık ayarını siler, bu yüzden opak kalırlar. Jöleyi yine alırlar: Ördek Cam onları boş bir pencere bölgesiyle gizler.
- Kendi saydam pencerelerini çizen programlara dokunulmaz.

## Kaynaktan derleme

Windows'un kendi C# derleyicisi yeterli, Visual Studio gerekmez:

```powershell
powershell -ExecutionPolicy Bypass -File derle.ps1
```

`derle.ps1`, `sozluk.tsv` dosyasından (Türkçe⇥İngilizce çiftleri) `Dil.cs` dosyasını da üretir.

Kendi kendini test: `OrdekCam.exe`'yi boş bir klasöre kopyala ve `OrdekCam.exe --test sonuc` çalıştır. Kendi deneme pencerelerini açar, yalnız onlara dokunur ve `sonuc.txt` ile ekran görüntüleri yazar.

## Lisans

[MIT](LICENSE)
