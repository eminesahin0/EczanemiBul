# EczanemiBul 🏥

**Veri Yapıları ve Algoritmalar Final Projesi**  
Kullanıcıların konumlarına en yakın eczaneleri, nöbetçi eczaneleri ve aradıkları ilaçların stok durumunu hızlıca bulabilmeleri için **C# / ASP.NET Core Razor Pages** ile geliştirilmiş web uygulamasıdır.

---

## 🚀 Temel Özellikler

* **Eczane ve Nöbetçi Arama:** Eczane adına göre kısmi arama ve nöbetçi eczane filtreleme.
* **İlaç Stok Sorgulama:** Aranan ilacın hangi eczanelerde stokta olduğunu listeleme.
* **Konuma Göre En Yakın Eczaneler:** Haversine formülü ile mesafe hesaplama, yürüyüş/araç/toplu taşıma süreleri ve yazılı yol tarifi.
* **En Kısa Rota Hesaplama:** Eczaneler arası komşuluk grafı üzerinde Dijkstra algoritması ile en kısa düğüm yolunu bulma.
* **Arama Geçmişi ve Geri Alma (Undo):** Yapılan aramaları geçmişte tutma ve son aramayı geri alma.
* **JSON / CSV Veri Aktarımı:** Eczane listesini JSON veya CSV formatında dışa aktarma ve yeni veri seti yükleme.

---

## 🧠 Kullanılan Veri Yapıları ve Algoritmalar

* **AVL Ağacı (`AvlAgaci`):** Eczane isimlerini dengeli bir arama ağacında saklamak, eklemek, silmek ve aramak için (LL, RR, LR, RL döndürmeleri dahil).
* **MergeSort & Binary Search:** İlaç listesini alfabetik olarak sıralamak (`MergeSort`) ve sıralı listede hızlı ilaç araması yapmak (`BinarySearch`) için.
* **QuickSort:** Kullanıcının konumuna göre hesaplanan eczane mesafelerini en yakından en uzağa sıralamak için.
* **Graf (Komşuluk Listesi) & Dijkstra:** Eczaneleri düğüm, aralarındaki mesafeleri ağırlıklı kenar olarak modelleyip en kısa düğüm yolunu hesaplamak için.
* **Stack (`Stack<string>`):** Arama geçmişini LIFO mantığıyla tutmak ve "Son Aramayı Geri Al" (Undo) işlemini gerçekleştirmek için.
* **Queue (`Queue<string>`):** Arama ve nöbetçi filtreleme taleplerini FIFO sırasıyla işlemek için.

---

## 📊 Zaman ve Uzay Karmaşıklığı Analizi

| Veri Yapısı / Algoritma | Operasyon / Metot | En İyi (Best) | Ortalama (Average) | En Kötü (Worst) | Uzay (Space) |
| :--- | :--- | :---: | :---: | :---: | :---: |
| **AVL Ağacı** | `Ekle` (Insert) | $O(\log n)$ | $O(\log n)$ | $O(\log n)$ | $O(\log n)$ |
| **AVL Ağacı** | `Ara` (Exact Search) | $O(1)$ | $O(\log n)$ | $O(\log n)$ | $O(1)$ |
| **AVL Ağacı** | `KismiAra` (In-order) | $O(n)$ | $O(n)$ | $O(n)$ | $O(n)$ |
| **AVL Ağacı** | `Sil` (Delete) | $O(\log n)$ | $O(\log n)$ | $O(\log n)$ | $O(\log n)$ |
| **Stack** | `Push` / `Pop` / `Peek` | $O(1)$ | $O(1)$ | $O(1)$* | $O(1)$ |
| **Queue** | `Enqueue` / `Dequeue` | $O(1)$ | $O(1)$ | $O(1)$* | $O(1)$ |
| **MergeSort** | `MergeSort` + `Merge` | $O(n \log n)$ | $O(n \log n)$ | $O(n \log n)$ | $O(n)$ |
| **QuickSort** | `QuickSort` | $O(n \log n)$ | $O(n \log n)$ | $O(n^2)$ | $O(\log n)$ |
| **Binary Search** | `BinarySearch` | $O(1)$ | $O(\log n)$ | $O(\log n)$ | $O(1)$ |
| **Graf + Dijkstra** | `DijkstraRotaHesapla` | $O(V^2)$ | $O(V^2)$ | $O(V^2)$ | $O(V + E)$ |
| **Dosya I/O** | JSON / CSV Okuma-Yazma | $O(n)$ | $O(n)$ | $O(n)$ | $O(n)$ |

*\*Not: Dinamik dizi yeniden boyutlandırma (resize) anında amortize $O(1)$'dir. Veri yapılarının bellekteki toplam yer kaplaması $O(n)$'dir.*

---

## 💻 Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/eminesahin0/EczanemiBul.git](https://github.com/KULLANICI_ADIN/EczanemiBul.git)
