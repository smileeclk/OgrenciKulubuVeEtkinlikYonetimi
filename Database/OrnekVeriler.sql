-- Ornek uye kayitlari

INSERT INTO Uyeler (AdSoyad, Bolum, Aktif)
VALUES
('Deniz Örnek', 'YBS', 1),
('Ege Örnek', 'İşletme', 0),
('Ada Örnek', 'YBS', 1),
('Mert Örnek', 'İktisat', 1),
('Selin Örnek', 'İşletme', 1);

-- Ornek etkinlik kayitlari

INSERT INTO Etkinlikler (Ad, Tarih, Kontenjan)
VALUES
('Yazılım Semineri', '2027-01-15 14:00:00', 20),
('Kariyer Günleri', '2027-01-20 13:00:00', 30),
('Python Atölyesi', '2027-01-25 10:00:00', 2);