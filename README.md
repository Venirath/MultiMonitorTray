# MultiMonitorTray

Windows 11'de ikincil monitörlerin görev çubuğunda gerçek sistem tepsisinin
canlı bir görüntüsünü gösterir ve tıklamaları gerçek simgelere yönlendirir.

## Nasıl çalışır

Windows, sistem tepsisi simgelerini açık bir API ile dışarı vermez (ikonlar
explorer.exe içinde özel olarak çizilir). Bu yüzden program:

1. Birincil ekrandaki gerçek tepsi penceresini bulur
   (`Shell_TrayWnd` → `TrayNotifyWnd` → `SysPager` → `ToolbarWindow32`).
2. `PrintWindow` ile bu alanın anlık görüntüsünü periyodik olarak yakalar
   (varsayılan: 250ms) ve her ikincil ekranın görev çubuğu üzerine yerleştirdiği
   küçük bir pencerede gösterir.
3. Bu pencereye tıklandığında, tıklanan konumu gerçek tepsi alanındaki karşılık
   gelen koordinata çevirir, imleci oraya taşıyıp tıklamayı simüle eder, sonra
   imleci eski konumuna geri getirir.

## Derleme ve çalıştırma

Windows üzerinde .NET 8 SDK gerekir.

```
cd MultiMonitorTray
dotnet build -c Release
dotnet bin\Release\net8.0-windows\MultiMonitorTray.exe
```

veya doğrudan:

```
dotnet run
```

## Bilinen sınırlamalar

- **Kırılgan iç yapıya bağımlı**: Kullanılan pencere sınıfı isimleri
  belgelenmemiştir (undocumented). Yıllardır sabit kalmışlardır ama bir
  Windows güncellemesi bunları değiştirebilir.
- **Taşan (overflow) simgeler yansıtılmaz**: Sadece tepside görünür durumdaki
  simgeler yakalanır; "^" oku ile açılan gizli simgeler listesi dahil değildir.
- **Konumlandırma yaklaşık**: `OffsetFromRight` ve `MirrorWidth` sabitleri
  (`TrayMirrorForm.cs` içinde), saat/tarih alanının genişliğine göre elle
  ayarlanmalıdır; farklı yerel ayarlarda (locale) saat metninin genişliği
  değişir.
- **Araç ipuçları (tooltip) ve hover efektleri yoktur**: Bu sadece bir bit eşlem
  (bitmap) yansımasıdır, gerçek kontrol değildir.
- **Tıklama gecikmesi**: İmleç kısa süreliğine gerçek tepsiye taşınıp geri
  getirilir; bu sırada görünür bir sıçrama olabilir.
- Program yönetici (admin) yetkisi gerektirmez; explorer.exe ile aynı
  ayrıcalık seviyesinde çalışması yeterlidir.

## İyileştirme fikirleri

- Yenileme aralığını (`Interval`) ayarlanabilir yapmak.
- Sağ tık menüsünün (context menu) doğru konumda açılması için ekstra
  gecikme/deneme eklemek.
- Sistem tepsisi saat alanının genişliğini otomatik tespit edip
  `OffsetFromRight` değerini dinamik hesaplamak.
- Explorer yeniden başladığında (`_trayHandle` geçersiz olduğunda) otomatik
  yeniden bağlanma zaten mevcut; bunu bir olay/log ile görünür kılmak.
