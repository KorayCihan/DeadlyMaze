# Deadly Maze

Unity ile geliştirilmiş, üçüncü şahıs kameralı 3D labirent oyunu. Oyun her açıldığında labirent baştan ve farklı şekilde üretilir.

TRT Yeni Medya stajında ekip olarak geliştirdik.

## Özellikler

- **Her seferinde farklı labirent:** Recursive Backtracker (DFS + Stack) algoritmasıyla üretilir
- **3 farklı tema:** Oyun her açıldığında biri rastgele seçilir (`MazeThemeManager`)
- **Triplanar shader:** Duvarlardaki titreme ve görüntü bozulmalarını giderir
- **Performans:** 400'den fazla duvar `CombineMeshes` ile tek parçada birleştirilir
- Orman ortamı ve labirentin üstünde uçan yarasalar

## Teknolojiler

Unity · C# · URP · Shader Graph

## Çalıştırma

Projeyi indir, Unity Hub'da **Add → klasörü seç** ile ekle ve aç.
