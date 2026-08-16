# MessageFlow

MessageFlow, WhatsApp mesajlarını anında göndermek veya ileri bir tarih ve saate planlamak için geliştirilmiş bir mesaj yönetim uygulamasıdır.

Kişilerinizi kaydedebilir, mesajlarınızı planlayabilir, görsel ve PDF gibi dosyalar ekleyebilir, gönderim geçmişini görüntüleyebilir ve mesaj durumlarını tek bir panel üzerinden takip edebilirsiniz.

---

## MessageFlow

![MessageFlow Landing Page](docs/landing.png)

### Öne Çıkan Özellikler

- WhatsApp mesajlarını anında gönderme
- İleri tarih ve saate mesaj planlama
- Kişi ekleme, düzenleme ve silme
- Telefon numarası ile doğrudan mesaj gönderme
- PNG, JPG, PDF ve belge gönderimi
- Planlanan mesajları düzenleme ve iptal etme
- Mesajları planlanan zamanı beklemeden gönderme
- Mesaj geçmişini görüntüleme
- Gönderildi, teslim edildi ve başarısız durumlarını takip etme
- Gönderim bildirimleri
- Responsive mobil tasarım
- WhatsApp Cloud API entegrasyonu

---

## Dashboard

Mesajların genel durumunu tek ekrandan takip edebilirsiniz.

![MessageFlow Dashboard](docs/dashboard.png)

Dashboard üzerinden:

- Planlanan mesaj sayısı
- Bugünkü mesajlar
- Gönderilen mesajlar
- Başarısız mesajlar
- Yaklaşan mesajlar
- Son gönderilen mesajlar

görüntülenebilir.

---

## Yeni Mesaj

Kayıtlı bir kişi seçerek veya doğrudan telefon numarası girerek mesaj oluşturabilirsiniz.

![Yeni Mesaj](docs/new-message.png)

Mesajlar:

- Anında gönderilebilir
- İleri tarih ve saate planlanabilir
- Görsel veya belge ile birlikte gönderilebilir

---

## Planlanan Mesajlar

Planlanan mesajlar tek ekrandan görüntülenebilir ve yönetilebilir.

![Planlanan Mesajlar](docs/scheduled.png)

Planlanan bir mesaj:

- Düzenlenebilir
- İptal edilebilir
- Planlanan zamanı beklemeden gönderilebilir

---

## Mesaj Geçmişi

Gönderim geçmişi kişi, telefon numarası, mesaj, tarih, dosya ve durum bilgileriyle görüntülenebilir.

![Mesaj Geçmişi](docs/history.png)

Mesaj durumları:

- Gönderildi
- Teslim Edildi
- Başarısız
- İptal Edildi

---

## Kişi Yönetimi

Kişiler uygulama içerisinden eklenebilir, düzenlenebilir ve silinebilir.

![Kişiler](docs/contact.png)

### Yeni Kişi

![Yeni Kişi](docs/add-contact.png)

---

## Bildirimler

Mesaj gönderim sonuçları uygulama içerisindeki bildirim alanından takip edilebilir.

![Bildirimler](docs/notifications.png)

---

## Mobil Görünüm

MessageFlow masaüstü, tablet ve mobil cihazlarla uyumlu responsive bir arayüze sahiptir.

![MessageFlow Mobil](docs/mobile.png)

---

## WhatsApp Gönderim Testi

MessageFlow, WhatsApp Cloud API ile gerçek mesaj gönderimi yapabilmektedir.

Metin mesajlarının yanı sıra PDF ve görsel dosyaları da WhatsApp üzerinden gönderilebilir.

![WhatsApp Gönderim Testi](docs/whatsapp-test.jpeg)

---

## Ayarlar

Profil, WhatsApp bağlantısı ve uygulama tercihleri Ayarlar ekranından yönetilebilir.

![Ayarlar](docs/settings.png)

---

## V1

MessageFlow V1 kapsamında:

- Mesaj oluşturma
- Anında gönderim
- Mesaj planlama
- Dosya gönderimi
- Kişi yönetimi
- Mesaj geçmişi
- Durum takibi
- Bildirimler
- WhatsApp Cloud API entegrasyonu
- Responsive arayüz
- Landing page

özellikleri tamamlanmıştır.

---

## Gelecek Planları — V2

MessageFlow V2 için planlanan geliştirmeler:

- Kullanıcı kayıt ve giriş sistemi
- Kullanıcıya özel mesaj ve kişi verileri
- Her kullanıcının kendi WhatsApp Business hesabını bağlayabilmesi
- Çoklu kullanıcı yapısı
- Gelişmiş bildirim ve mesaj takibi
- SaaS kullanımına uygun yapı

---

## Kullanılan Teknolojiler

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server
- WhatsApp Cloud API
- HTML
- CSS
- Bootstrap
- JavaScript

---

## Güvenlik

WhatsApp API erişim bilgileri ve doğrulama tokenları repository içerisinde tutulmamaktadır.

Gizli bilgiler development ortamında User Secrets üzerinden yönetilmektedir.

---

## Proje Durumu

**MessageFlow V1 — Tamamlandı **

V2 geliştirmeleri sonraki aşamada devam edecektir.