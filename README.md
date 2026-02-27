# 🌍 Vitour & Horizon Tours - Full-Stack Tur Rezervasyon Sistemi

Vitour, modern bir kullanıcı arayüzü ile seyahat turlarını keşfetmeyi sağlayan; Horizon Tours ise bu operasyonun tüm finansal ve operasyonel yönetimini üstlenen kapsamlı bir Tur Yönetim Sistemidir.

## 🛠 Teknik Mimari ve Yetenekler

### 🤖 Yapay Zeka & Veri Analiti
* **AI Sentiment Analysis & Summarization:** Kullanıcı yorumları doğal dil işleme (NLP) prensipleriyle analiz edilir. Onlarca farklı yorumdan çıkarılan anahtar içgörüler, tur detay sayfasında dinamik bir "AI Müşteri Özeti" olarak sunulur.
* **Dinamik Dashboard:** Admin panelinde toplam gelir, aktif rezervasyonlar ve en çok tercih edilen rotalar gerçek zamanlı veri görselleştirme teknikleriyle sunulur.

### 🌐 Çoklu Dil & Lokalizasyon (i18n)
* Sistem, **Türkçe, İngilizce ve Fransızca** dillerini çekirdek seviyede destekler. 
* Sadece metinler değil; tarih formatları, para birimleri ve dile özgü içerik yönetimi admin panelinden dinamik olarak kontrol edilebilir.

### 📧 Kurumsal Bildirim Servisi
* **SMTP Entegrasyonu:** Rezervasyon onayları, sistem tarafından tetiklenen asenkron bir mail servisi ile kullanıcıya ulaştırılır. 
* **Özel Şablonlar:** Her rezervasyon için benzersiz bir kod (Örn: `VT-2026-XXXX`) üretilerek HTML tabanlı profesyonel e-posta çıktıları oluşturulur.

### 📊 Horizon Tours: Operasyonel Yönetim
* **Gelişmiş Raporlama:** Gelir özetleri ve tur listeleri; sunucu taraflı işlenerek anlık olarak **Excel (.xlsx)** ve **PDF** formatlarında dışa aktarılabilir.
* **Tur Planlama Engine:** Turlar gün bazlı alt başlıklara ayrılabilir (Örn: Roma -> Floransa -> Venedik geçişleri). Her gün için ayrı açıklama ve lokasyon verisi girilebilir.
* **İçerik Yönetimi (CMS):** Galeri yönetimi, yorum onay mekanizması ve popüler/yeni/sınırlı gibi dinamik etiketleme sistemi.

## 🎨 UI/UX Tasarım Kararları
* **Dark/Light Mode:** Admin panelinde kullanıcı tercihine bağlı tema desteği.
* **Responsive Tasarım:** Tüm platformlar için tam uyumlu (mobile-first) arayüz.
* **İnteraktif Rotalar:** Tur planı sekmesinde görselleştirilmiş zaman çizelgeleri ve harita entegrasyonları.

## 📸 Ekran Görüntüleri
| Tur Listesi | Tur Detayı | Tur Yorumları |
|---|---|--|
| <img width="1920" height="2477" alt="tur listesi sayfası" src="https://github.com/user-attachments/assets/f3475d90-376d-4ba6-b5ce-52edcd5ff27e" /> | <img width="1920" height="2927" alt="tur detay sayfası" src="https://github.com/user-attachments/assets/b9361554-d67e-4d18-8c3c-12c87f3df196" /> |<img width="1920" height="3807" alt="tur yorumları" src="https://github.com/user-attachments/assets/5872a1b2-93e2-4476-bf39-001a22654f1e" /> |

| Rezervasyon Yap | Rezervasyon Kodu | Mail Gönderme |
|---|---|--|
| https://github.com/user-attachments/assets/22cb8646-66a5-4050-bd28-f7e2bef30c82 | <img width="465" height="528" alt="rezervasyon kodu" src="https://github.com/user-attachments/assets/b763c69e-3cce-4e18-97bf-f31ebda1095b" /> | <img width="649" height="465" alt="mail" src="https://github.com/user-attachments/assets/fb7f52c7-4681-47dd-95e7-32bad9b17333" /> |

| Konum Bilgisi | Tur Planları | Tur Planları Listesi |
|---|---|--|
| <img width="1898" height="918" alt="konum bilgisi" src="https://github.com/user-attachments/assets/2580b082-521a-458a-b8ae-76bea6ddd036" /> | <img width="1894" height="910" alt="tur planları" src="https://github.com/user-attachments/assets/39f98313-5ca9-46e0-ae86-a12c3377d113" /> | <img width="1915" height="911" alt="tur planları listesi" src="https://github.com/user-attachments/assets/7229f530-61cc-4605-bd6f-ff80a346e129" /> |

| Dashboard | Tur Listesi | Rezervasyonlar |
|---|---|--|
| <img width="1899" height="909" alt="dashboard" src="https://github.com/user-attachments/assets/81ef0f55-50ea-4d0e-bf90-cc6543e67d68" /> | <img width="1892" height="912" alt="tur listesi" src="https://github.com/user-attachments/assets/a43a6de3-aa26-436a-b3d5-4cf23dace648" /> | <img width="1916" height="909" alt="rezervasyonlar" src="https://github.com/user-attachments/assets/29dadd15-0746-408b-a34e-6a35295767e6" /> |

| Yorumlar | Galeri | Ayarlar |
|---|---|--|
| <img width="1915" height="912" alt="yorumlar" src="https://github.com/user-attachments/assets/434ae17d-c6e6-4a78-ba79-9cfebc675a10" /> | <img width="1893" height="909" alt="galeri" src="https://github.com/user-attachments/assets/ee0fb32b-7e46-4399-91b5-513f50f546c7" /> | <img width="1904" height="905" alt="ayarlar" src="https://github.com/user-attachments/assets/036adc38-0630-4b75-aaca-edd9f9ed8231" /> |

| Raporlar | Gelir Özeti Raporu | Rezervasyon Raporu |
|---|---|--|
| <img width="1919" height="911" alt="raporlar" src="https://github.com/user-attachments/assets/37a0fb98-e336-4206-8131-8016a06d21ae" /> |<img width="925" height="522" alt="gelir özeti raporu" src="https://github.com/user-attachments/assets/b122db75-db6d-43d1-b7f6-3193a5590f89" /> | <img width="1396" height="545" alt="rezervasyon listesi raporu" src="https://github.com/user-attachments/assets/ff98aafd-ae13-4a92-9012-405922c53895" /> | 







