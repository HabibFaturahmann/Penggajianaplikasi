CREATE DATABASE db_penggajian;
USE db_penggajian;

-- Table 1: User/Akses Login
CREATE TABLE user (
    username VARCHAR(50) PRIMARY KEY,
    password VARCHAR(50) NOT NULL,
    role VARCHAR(20) NOT NULL
);

-- Table 2: Master Jabatan
CREATE TABLE jabatan (
    kode_jabatan VARCHAR(10) PRIMARY KEY,
    nama_jabatan VARCHAR(50) NOT NULL,
    gaji_pokok INT NOT NULL
);

-- Table 3: Master Karyawan
CREATE TABLE karyawan (
    nik VARCHAR(10) PRIMARY KEY,
    nama VARCHAR(100) NOT NULL,
    jenis_kelamin VARCHAR(20) NOT NULL,
    alamat TEXT,
    no_telepon VARCHAR(20),
    kode_jabatan VARCHAR(10),
    FOREIGN KEY (kode_jabatan) REFERENCES jabatan(kode_jabatan)
);

-- Table 4: Transaksi Penggajian
CREATE TABLE penggajian (
    no_slip VARCHAR(20) PRIMARY KEY,
    tanggal DATE NOT NULL,
    nik VARCHAR(10) NOT NULL,
    tunjangan_transport INT DEFAULT 0,
    tunjangan_makan INT DEFAULT 0,
    lembur INT DEFAULT 0,
    potongan_alpha INT DEFAULT 0,
    total_pendapatan INT NOT NULL,
    gaji_bersih INT NOT NULL,
    FOREIGN KEY (nik) REFERENCES karyawan(nik)
);

-- Mengisi Data Awal Sesuai Soal
INSERT INTO user VALUES 
('admin', 'admin123', 'Admin'),
('hrd', 'hrd123', 'HRD');

INSERT INTO jabatan VALUES 
('JBT001', 'Manager', 8000000),
('JBT002', 'Supervisor', 6000000),
('JBT003', 'Staff', 4500000);

INSERT INTO karyawan VALUES 
('KRY001', 'Budi Santoso', 'Laki-laki', 'Jakarta', '0812345678', 'JBT001'),
('KRY002', 'Andi Wijaya', 'Laki-laki', 'Tangerang', '0812345679', 'JBT003'),
('KRY003', 'Siti Rahma', 'Perempuan', 'Bekasi', '0812345680', 'JBT002');