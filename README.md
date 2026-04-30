# Raycast Interaction System Guide

Bu doküman, Raycast Interaction System'in (Işın Tabanlı Etkileşim Sistemi) nasıl kurulduğunu, oyun içine nasıl entegre edileceğini ve mekaniklerin nasıl çalıştığını açıklar.

## Mimarinin Özeti

- **Modüler Yapı:**
  - `RayScanner` (MonoBehaviour): Kameranın tam merkezinden ileriye doğru görünmez bir vektör (Ray) gönderir ve çarptığı ilk objenin uzaysal verisini (`RaycastHit`) anlık olarak okur.
- **UI Blokaj Çözümü:** 
  - Görünmez Canvas/UI panellerinin ışını engellemesi (Raycast Blocking) problemi, LayerMask optimizasyonu kullanılarak tamamen çözülmüş ve ışının gereksiz arayüz hesaplamalarını atlaması sağlanmıştır.
- **Birlikte Çalışabilirlik:** 
  - Sistem; kapı açma, nesne toplama veya bulmaca çözme gibi diğer mekanik scriptlerine temiz bir "hedef obje" verisi göndermek üzere bağımsız çalışacak şekilde tasarlanmıştır.

## Kurulum Adımları

1. **Kamera Kurulumu**
  - Hiyerarşide (Hierarchy) oyuncunun bakış açısını temsil eden `Main Camera` objesini seçin.
  - Üzerine `RayScanner.cs` scriptini sürükleyip bırakın.

2. **Menzil ve Katman Entegrasyonu**
  - Script içindeki `Ray Distance` (Menzil) değişkenini tasarımınıza göre ayarlayın (FPS için önerilen: 3 birim).
  - `Interactable Layer` (Katman Maskesi) ayarından, sadece etkileşime girilecek objelerin bulunduğu katmanı seçin ki ışın UI veya duvar gibi gereksiz yerlere takılmasın.

3. **Denek Objesinin Hazırlığı**
  - Sahnede etkileşime girmek istediğiniz objeyi (örneğin bir silah veya kapı) seçin.
  - Üzerine mutlaka bir fiziksel çarpışma kutusu (`BoxCollider`, `MeshCollider` vb.) ekleyin.
  - Objenin Layer (Katman) ayarını, 2. adımda belirlediğiniz etkileşim katmanı ile eşleştirin.

## Kontroller ve Oynanış Kombinasyonları

- **Kamera Bakışı (Crosshair Odaklama):** Kameranın merkez noktası (crosshair) etkileşimli bir objenin üzerine geldiğinde sistem objeyi otomatik olarak algılar ve hafızaya alır.
- **[E] veya Fare Sol Tık (Etkileşim):** Hedeflenen obje kapsama alanındaysa (Ray Distance), objenin özel etkileşim fonksiyonunu (örneğin kapı açma, nesne alma) tetikler.

## Sık Sorulanlar

- **Işın objeyi görmüyor/algılamıyor:** Objenin üzerinde bir Collider olduğundan ve Inspector'dan doğru Layer (Katman) atamasının yapıldığından emin olun.
- **UI ekranındayken arkadaki objeler tıklanıyor/algılanıyor:** LayerMask ayarınızda "UI" veya "Default" katmanının seçili olmadığına dikkat edin; sadece etkileşimli objelerin katmanı seçili olmalıdır.
- **Etkileşim çok uzaktan çalışıyor:** Script içindeki `Ray Distance` değerini düşürerek menzili kendi harita ölçeğinize göre daraltın.

---
**Geliştirici:** Kazım Anıl Sözen
**Dijital Oyun Tasarımı - 3. Sınıf**