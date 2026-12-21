# Bank System

Konsolda çalışan basit bir banka hesabı uygulaması. C# öğrenirken encapsulation (get/set, private alanlar) pratiği yapmak için yazdım.

## Ne yapıyor

Program açılınca önce hesap oluşturuyorsun: isim soyisim, TC kimlik no ve 4 haneli PIN giriliyor. Sonra menüden şunları yapabiliyorsun:

- Para yatırma
- Para çekme (bakiye yetmiyorsa çekilmiyor)
- Hesap bilgilerini görüntüleme
- Çıkış

## Kurallar

- **İsim / soyisim:** En az 3 karakter, rakam içeremez. Gösterilirken ilk harf büyük yapılıyor
- **TC kimlik no:** 11 haneli ve sadece rakam olmalı. Bilgiler gösterilirken sadece son 4 hanesi görünüyor (`*******1234`)
- **PIN:** 4 haneli olmalı, `1111` gibi aynı rakamın tekrarı kabul edilmiyor. PIN'in getter'ı yok, dışarıdan okunamıyor
- **Bakiye:** Dışarıdan okunabiliyor ama değiştirilemiyor. Sadece para yatırma ve çekme metotlarıyla değişiyor

## Çalıştırma

Visual Studio ile `.sln` dosyasını açıp çalıştırman yeterli (.NET Framework 4.7.2, konsol uygulaması).
