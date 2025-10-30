# 🏡 SmartHome Hub: C# ile Akıllı Ev Yönetim Sistemi

[![C#](https://img.shields.io/badge/Language-C%23-blue.svg)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![.NET](https://img.shields.io/badge/.NET-v8.0-purple.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## 🌟 Proje Tanıtımı

Bu proje, C# ve .NET kullanarak geliştirilmiş **üç katmanlı mimariye** sahip bir akıllı ev yönetim merkezinin (SmartHome Hub) temel iskeletini simüle etmektedir. Amacı, gerçek dünya IoT çözümlerinde kullanılan **ayrık servis yapısını**, **cihaz modellemesini** ve **olay tabanlı iletişimi** göstermektir.

Proje, fiziksel cihazlar yerine basit C# sınıfları ve simülasyon servisleri kullanarak cihaz kontrolü ve durum takibini nasıl yöneteceğimizi gösterir.

## 🛠️ Teknolojiler ve Mimarî

### Mimarî Prensibi: Katman Ayrımı

| Klasör | Sorumluluk | Örnek Dosyalar |
| :--- | :--- | :--- |
| **`Interfaces`** | Servisler için sözleşmeler ve bağımlılık enjeksiyonu prensipleri. | `IIoTCommunicationService.cs` |
| **`Models`** | Akıllı cihazların veri yapısı ve özellikleri. | `SmartDevice.cs`, `Thermostat.cs` |
| **`Services`** | Harici sistemlerle (MQTT/API) iletişim, iş mantığı ve simülasyon. | `MqttSimulatorService.cs` |
| **`Program.cs`** | Uygulamanın başlangıç noktası, servislerin kurulması ve demo senaryolarının çalıştırılması. | |

### Kullanılan Teknolojiler

* **Programlama Dili:** C#
* **Platform:** .NET (Versiyon: [Projenizin .NET versiyonunu buraya yazın, örn: .NET 8])
* **Geliştirme Ortamı:** Visual Studio
* **İletişim Simülasyonu:** Olaylar (Events) ve Servis Katmanı kullanılarak MQTT/API iletişimi taklit edilmiştir.

## ⚙️ Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

1.  **Depoyu Klonlayın:**
    ```bash
    git clone [GitHub Repo Adresinizi Buraya Yapıştırın]
    ```
2.  **Visual Studio'da Açın:**
    * `SmartHome` klasörüne gidin ve `SmartHome.sln` dosyasını Visual Studio'da açın.
3.  **Çalıştırın:**
    * Çözüm yüklendikten sonra, **F5** tuşuna basın veya Visual Studio'daki yeşil "Başlat" butonuna tıklayın.

### Demo Senaryosu Çıktısı

Uygulama çalıştığında, aşağıdaki adımların simülasyonunu göreceksiniz:

1.  **MQTT İstemcisi Başlatılır.**
2.  **Sistem Uyarıları Dinlenmeye Başlar** (Event Subscription).
3.  **Cihaz Sorgulama** (Termostat Durumu okunur).
4.  **Komut Gönderme** (Örnek bir cihaza komut gönderilir).
5.  **Otomasyon Uyarısı** (`MqttSimulatorService` bir alarm durumu simüle eder ve Hub buna tepki verir).
6.  **Cihaz Modeli Kullanımı** (Termostat oluşturulur ve sıcaklığı ayarlanır).

## 🤝 Katkıda Bulunma

Proje geliştirilmeye açıktır. Her türlü öneri, hata düzeltmesi veya yeni özellik (örneğin gerçek MQTT entegrasyonu, ek cihaz modelleri) katkısı kabul edilir. Lütfen bir **Pull Request** göndermeden önce mevcut mimariyi korumaya dikkat edin.

## 📜 Lisans

Bu proje, **MIT Lisansı** altında lisanslanmıştır. Detaylar için `LICENSE` dosyasına bakınız.