<div align="center">

# 🧱 Deadly Maze

**Her açılışta yeniden üretilen, tuzaklarla dolu üçüncü şahıs 3D labirent oyunu**

![Unity](https://img.shields.io/badge/Unity-6000.5-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![URP](https://img.shields.io/badge/Render-URP-blue)

<img src="docs/images/kapak.jpg" width="820" alt="Deadly Maze oyun içi görüntü">

</div>

---

## 🎮 Oyun Hakkında

Deadly Maze'de amaç süre bitmeden labirentin çıkışını bulmak. Ama labirent her oyunda **algoritmayla baştan üretilir**: aynı haritayla iki kez karşılaşmazsın. Yolda seni testereler, ok atan tuzaklar ve kapanan kapılar bekliyor.

- ⏱️ **3 dakika süre:** Son 30 saniyede sayaç nabız gibi atmaya başlar, bip sesleri gittikçe hızlanır
- 🗺️ **Mini harita:** Sağ üst köşeden konumunu takip edebilirsin
- ☠️ **Tuzaklar:** Dönen testereler, ok atan duvarlar ve oyuncuyu sıkıştıran kayar kapılar
- 🎚️ **3 zorluk seviyesi:** Kolay (6×6), Orta (10×10), Zor (16×16)
- 🎨 **3 farklı tema:** Her oyunda duvar, zemin ve gökyüzü değişir
- 🦇 **Atmosfer:** Labirenti çevreleyen orman ve üstünde uçan yarasa sürüleri

<table>
  <tr>
    <td><img src="docs/images/oynanis-1.jpg" alt="Oynanış"></td>
    <td><img src="docs/images/tuzaklar.jpg" alt="Ok tuzakları"></td>
    <td><img src="docs/images/atmosfer.jpg" alt="Gün batımı teması"></td>
  </tr>
  <tr>
    <td align="center"><sub>Gece teması</sub></td>
    <td align="center"><sub>Ok tuzakları</sub></td>
    <td align="center"><sub>Gün batımı ve yarasalar</sub></td>
  </tr>
</table>

---

## 🧠 Labirent Nasıl Üretiliyor?

Labirent, **Recursive Backtracker** algoritmasıyla üretilir. Bu algoritma **DFS (Derinlik Öncelikli Arama)** mantığıyla çalışır. Recursive çağrı yerine açık bir **`Stack`** kullanılır, böylece büyük labirentlerde stack overflow riski olmaz.

<table>
<tr>
<td width="55%">

```mermaid
flowchart TD
    A[Tüm hücreler duvarlarla kapalı] --> B[Başlangıç hücresini Stack'e ekle]
    B --> C{Stack boş mu?}
    C -- Evet --> G[Giriş ve çıkışı belirle ✅]
    C -- Hayır --> D{Gidilmemiş komşu var mı?}
    D -- Hayır --> E[Pop: bir önceki hücreye geri dön]
    E --> C
    D -- Evet --> F[Rastgele komşu seç,<br/>aradaki duvarı yık, Push]
    F --> C
```

</td>
<td width="45%">
<img src="docs/images/labirent-ustten.jpg" alt="Üretilmiş labirentin üstten görünümü">
<p align="center"><sub>Kodla üretilmiş bir labirentin üstten görünümü</sub></p>
</td>
</tr>
</table>

Sonuç her zaman bir **"perfect maze"** olur: her hücreye ulaşılabilir ve iki nokta arasında tek bir yol vardır. Graf teorisi açısından bakınca, grid üzerinde rastgele bir **yayılan ağaç (spanning tree)** üretilmiş olur. `SolvabilityValidator` girişten çıkışa giden yolu bulur. Tuzaklar ve kapılar bu yolun üzerine yerleştirilir, böylece oyuncu onlardan kaçamaz.

<details>
<summary>📄 Algoritmanın kodu</summary>
<br>
<img src="docs/images/algoritma-kodu.jpg" alt="MazeGenerator.Generate kodu" width="620">
</details>

---

## 🎨 Dinamik Tema Sistemi

Labirent her seferinde değişse bile görünüm hep aynı olursa oyuncu aynı yerde dolaşıyormuş hissine kapılır. Bunu önlemek için `MazeThemeManager` yazıldı. Oyun açılırken (`Awake()` içinde) üç temadan birini seçer, sonra gökyüzü, duvar ve zemin materyallerini uygular.

Seçim tamamen rastgele değildir. Ana temanın gelme ihtimali **ağırlıklı** tutulur ve `FirstThemeChancePercent` ayarından değiştirilebilir.

<img src="docs/images/temalar.jpg" alt="Üç farklı tema ve Inspector görünümü" width="720">

---

## 🛠️ Çözülen Teknik Problemler

### Duvarlarda titreme ve doku bozulması → Triplanar Shader

Kamera hareket ettikçe duvarlarda titreme oluşuyordu, dokular da esniyordu. Sorunun kaynağı materyal ve shader uyumsuzluğuydu. Shader Graph ile bir **Triplanar Wall Shader** yazıldı. Bu shader dokuyu nesnenin UV haritası yerine dünyanın X, Y ve Z eksenlerinden yansıtır, böylece esneme ortadan kalkar.

<table>
<tr>
<td><img src="docs/images/triplanar-once-sonra.jpg" alt="Triplanar öncesi ve sonrası"></td>
<td><img src="docs/images/shader-graph.jpg" alt="Shader Graph"></td>
</tr>
<tr>
<td align="center"><sub>Üstte: bozuk doku · Altta: Triplanar sonrası</sub></td>
<td align="center"><sub>Triplanar Wall Shader (Shader Graph)</sub></td>
</tr>
</table>

### Pembe görünen materyaller → URP dönüşümü

Dışarıdan eklenen materyaller, URP ile uyumlu olmadıkları için pembe görünüyordu. Shader ayarları **Universal Render Pipeline/Lit** yapısına çevrilerek kullanılabilir hale getirildi.

### 400+ duvar objesi → `CombineMeshes`

Labirent üretilirken her duvar ayrı bir obje olarak oluşuyordu. Bu da çok sayıda çizim çağrısına (draw call) yol açıyordu. Tüm duvarların `MeshFilter` bileşenleri toplandı ve `CombineMeshes` ile **tek bir mesh**'te birleştirildi.

| | Öncesi | Sonrası |
|---|---|---|
| Duvar objesi | 400+ adet | 1 adet |
| Çizim çağrısı | Her duvar için ayrı | Tek çizim |
| Oynanış | Ani FPS düşüşleri | Akıcı |

### Fizik ve çarpışmalar

Karakterin duvarlardan geçmemesi için Unity'nin fizik motoru **PhysX** kullanıldı. Sabit duvarların her karede yeniden hesaplanmaması için bir çarpışma matrisi kuruldu. Birleştirilmiş duvara da tek bir `MeshCollider` eklendi.

<img src="docs/images/colliderlar.jpg" alt="Çarpışma sınırları" width="640">

---

## 🌲 Atmosfer

Labirentin etrafına `MazeForestGenerator` ile prosedürel bir orman yerleştirildi. Üstünde de `BatSwarmManager` ile yarasa sürüleri uçuyor.

<img src="docs/images/orman.jpg" alt="Labirenti çevreleyen orman" width="640">

---

## 📁 Proje Yapısı

```
Assets/_Project/Scripts/
├── Maze/       MazeGenerator, MazeBuilder, MazeThemeManager, MazeForestGenerator, SolvabilityValidator
├── Traps/      SawTrap, ArrowTrap ve yerleştiricileri
├── Doors/      SlidingDoor, DoorPlacer
├── Player/     ThirdPersonController
├── Cameras/    ThirdPersonCameraController, IntroCameraSequence
├── UI/         MazeTimer, MinimapController
├── Managers/   GameStateManager (ölüm, süre bitimi, çıkış)
└── Bat/        BatSwarmManager
```

---

## 🚀 Çalıştırma

1. [Unity Hub](https://unity.com/download) ve **Unity 6000.5.5f1** sürümünü kur.
2. Repoyu indir. Büyük dosyalar Git LFS ile tutulduğu için en sağlıklı yol GitHub Desktop ile klonlamak.
3. Unity Hub'da **Add → Add project from disk** ile klasörü seç.
4. İlk açılışta Unity gerekli dosyaları oluşturur, biraz bekle.
5. `Assets/_Project/Scenes/Main/Main.unity` sahnesini aç ve **Play**'e bas.

---

## 👥 Ekip

Bu proje, **TRT Yeni Medya Dairesi** stajında 3 kişilik bir ekip tarafından geliştirildi. Ekipte her üye kendi branch'inde çalıştı.

**Benim katkılarım:** dinamik tema sistemi (`MazeThemeManager`), duvar, zemin ve gökyüzü materyalleri, URP dönüşümü, Triplanar Wall Shader, orman ve yarasa atmosferi ile performans optimizasyonu çalışmaları.

**Teknolojiler:** Unity 6 · C# · Universal Render Pipeline · Shader Graph · PhysX · Input System · Git LFS
