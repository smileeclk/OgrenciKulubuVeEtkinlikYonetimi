-- Ogrenci Kulubu ve Etkinlik Yonetimi
-- Veritabani kurulum betigi

CREATE TABLE IF NOT EXISTS Uyeler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    AdSoyad VARCHAR(100) NOT NULL,
    Bolum VARCHAR(100) NOT NULL,
    Aktif BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS Etkinlikler (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Ad VARCHAR(100) NOT NULL,
    Tarih DATETIME NOT NULL,
    Kontenjan INT NOT NULL,
    CHECK (Kontenjan > 0)
);

CREATE TABLE IF NOT EXISTS Basvurular (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UyeId INT NOT NULL,
    EtkinlikId INT NOT NULL,
    BasvuruTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

    FOREIGN KEY (UyeId) REFERENCES Uyeler(Id),
    FOREIGN KEY (EtkinlikId) REFERENCES Etkinlikler(Id),

    UNIQUE (UyeId, EtkinlikId)
);