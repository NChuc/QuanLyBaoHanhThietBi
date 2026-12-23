CREATE DATABASE BaoHanh;
GO
USE BaoHanh;
GO

CREATE TABLE VaiTro (
    MaVaiTro INT PRIMARY KEY,
    KyHieuVaiTro VARCHAR(30) NOT NULL UNIQUE,
    TenVaiTro NVARCHAR(100) NOT NULL
);

CREATE TABLE NhanVien (
    MaNhanVien INT PRIMARY KEY,
    KyHieuNhanVien VARCHAR(20) NOT NULL UNIQUE,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15),
    Email VARCHAR(100),
    BoPhan NVARCHAR(50),
    TrangThaiLamViec NVARCHAR(30) DEFAULT N'DANG_LAM_VIEC'
        CHECK (TrangThaiLamViec IN (N'DANG_LAM_VIEC', N'NGHI_VIEC', N'TAM_NGHI'))
);

CREATE TABLE TaiKhoan (
    MaTaiKhoan INT PRIMARY KEY,
    MaNhanVien INT NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhauMaHoa VARCHAR(255) NOT NULL,
    MaVaiTro INT NOT NULL,
    BiKhoa BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaVaiTro) REFERENCES VaiTro(MaVaiTro)
);

CREATE TABLE ChinhSachBaoHanh (
    MaChinhSach INT PRIMARY KEY,
    KyHieuChinhSach VARCHAR(30) NOT NULL UNIQUE,
    TenChinhSach NVARCHAR(150) NOT NULL,
    ThoiHanThang INT NOT NULL CHECK (ThoiHanThang > 0)
);

CREATE TABLE ThietBiBaoHanh (
    MaThietBi INT PRIMARY KEY,
    SoSerial VARCHAR(50) NOT NULL UNIQUE,
    TenModel NVARCHAR(150) NOT NULL,
    ViTri NVARCHAR(150),
    TenKhachHang NVARCHAR(150) NOT NULL,
    SoDienThoaiKhach VARCHAR(15),
    MaChinhSach INT NOT NULL,
    NgayMua DATE NOT NULL,
    NgayHetHanBaoHanh DATE NOT NULL,
    TrangThaiBaoHanh VARCHAR(30) NOT NULL DEFAULT 'CON_BAO_HANH'
        CHECK (TrangThaiBaoHanh IN ('CON_BAO_HANH', 'HET_HAN', 'DUNG_BAO_HANH')),
    LyDoDungBaoHanh NVARCHAR(255),
    FOREIGN KEY (MaChinhSach) REFERENCES ChinhSachBaoHanh(MaChinhSach)
);

CREATE TABLE LichSuBaoHanh (
    MaLichSu INT PRIMARY KEY,
    MaThietBi INT NOT NULL,
    KyHieuPhieu VARCHAR(30) NOT NULL,
    NgaySuaChua DATE NOT NULL,
    TomTatLoi NVARCHAR(500),
    DuocMienPhiBaoHanh BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (MaThietBi) REFERENCES ThietBiBaoHanh(MaThietBi) ON DELETE CASCADE
);

CREATE TABLE LichBaoTriDinhKy (
    MaLichPM INT PRIMARY KEY,
    MaThietBi INT NOT NULL,
    ChuKyThang INT NOT NULL CHECK (ChuKyThang > 0),
    NgayBaoTriGanNhat DATE,
    NgayBaoTriTiepTheo DATE NOT NULL,
    NoiDungChecklist NVARCHAR(500),
    KyHieuKyThuatVien VARCHAR(20),
    TrangThaiLich VARCHAR(30) NOT NULL DEFAULT 'CHO_THUC_HIEN'
        CHECK (TrangThaiLich IN ('CHO_THUC_HIEN', 'DANG_THUC_HIEN', 'HOAN_THANH', 'QUA_HAN')),
    FOREIGN KEY (MaThietBi) REFERENCES ThietBiBaoHanh(MaThietBi) ON DELETE CASCADE
);

CREATE TABLE LinhKien (
    MaLinhKien INT PRIMARY KEY,
    KyHieuLinhKien VARCHAR(30) NOT NULL UNIQUE,
    TenLinhKien NVARCHAR(150) NOT NULL,
    DonViTinh NVARCHAR(30) NOT NULL,
    GiaNhap DECIMAL(18, 2) NOT NULL CHECK (GiaNhap >= 0),
    GiaBan DECIMAL(18, 2) NOT NULL CHECK (GiaBan >= 0),
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    TonToiThieu INT NOT NULL DEFAULT 0 CHECK (TonToiThieu >= 0)
);

CREATE TABLE GiaoDichKho (
    MaGiaoDich INT PRIMARY KEY,
    MaLinhKien INT NOT NULL,
    LoaiGiaoDich VARCHAR(30) NOT NULL
        CHECK (LoaiGiaoDich IN ('NHAP_KHO', 'XUAT_SUA_CHUA', 'HOAN_TRA_KHO')),
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    MaChungTuThamChieu VARCHAR(50),
    KyHieuThuKho VARCHAR(20),
    NgayGiaoDich DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (MaLinhKien) REFERENCES LinhKien(MaLinhKien)
);

CREATE TABLE PhieuBaoTri (
    MaPhieu INT PRIMARY KEY,
    KyHieuPhieu VARCHAR(30) NOT NULL UNIQUE,
    LoaiPhieu VARCHAR(10) NOT NULL DEFAULT 'CM'
        CHECK (LoaiPhieu IN ('PM', 'CM')),
    SoSerial VARCHAR(50) NOT NULL,
    TenKhachHang NVARCHAR(150) NOT NULL,
    SoDienThoaiKhach VARCHAR(15),
    KyHieuNhanVienTiepNhan VARCHAR(20),
    KyHieuKyThuatVien VARCHAR(20),
    MucDoUuTien VARCHAR(20) NOT NULL DEFAULT 'TRUNG_BINH'
        CHECK (MucDoUuTien IN ('THAP', 'TRUNG_BINH', 'CAO', 'KHAN_CAP')),
    HanSLA DATETIME,
    TinhTrangNgoaiQuan NVARCHAR(255),
    MoTaLoiBanDau NVARCHAR(500),
    AnhDinhKem NVARCHAR(500),
    NhomLoi NVARCHAR(100),
    KetQuaKiemTra NVARCHAR(500),
    ThoiGianDungMayGio DECIMAL(10, 2) DEFAULT 0,
    DuocBaoHanh BIT NOT NULL DEFAULT 0,
    PhiCongSuaChua DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TongTienLinhKien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TongChiPhi DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TrangThaiPhieu VARCHAR(30) NOT NULL DEFAULT 'TIEP_NHAN'
        CHECK (TrangThaiPhieu IN ('TIEP_NHAN', 'DANG_KIEM_TRA', 'CHO_LINH_KIEN', 'DANG_SUA_CHUA', 'HOAN_THANH', 'DA_BAN_GIAO', 'HUY')),
    NgayTiepNhan DATETIME NOT NULL DEFAULT GETDATE(),
    NgayBanGiao DATETIME
);

CREATE TABLE DeXuatLinhKien (
    MaDeXuat INT PRIMARY KEY,
    MaPhieu INT NOT NULL,
    KyHieuLinhKien VARCHAR(30) NOT NULL,
    TenLinhKien NVARCHAR(150) NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18, 2) NOT NULL CHECK (DonGia >= 0),
    TrangThaiDeXuat VARCHAR(30) NOT NULL DEFAULT 'CHO_DUYET'
        CHECK (TrangThaiDeXuat IN ('CHO_DUYET', 'DA_XUAT_KHO', 'TU_CHOI')),
    KyHieuKyThuatVien VARCHAR(20),
    KyHieuThuKho VARCHAR(20),
    FOREIGN KEY (MaPhieu) REFERENCES PhieuBaoTri(MaPhieu) ON DELETE CASCADE
);

CREATE TABLE NhatKyTrangThaiPhieu (
    MaNhatKy INT PRIMARY KEY,
    MaPhieu INT NOT NULL,
    TrangThaiCu VARCHAR(30),
    TrangThaiMoi VARCHAR(30) NOT NULL,
    GhiChu NVARCHAR(255),
    KyHieuNhanVienCapNhat VARCHAR(20),
    ThoiGianCapNhat DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (MaPhieu) REFERENCES PhieuBaoTri(MaPhieu) ON DELETE CASCADE
);

CREATE TABLE HoaDonBaoHanh (
    MaHoaDon INT PRIMARY KEY,
    KyHieuHoaDon VARCHAR(30) NOT NULL UNIQUE,
    KyHieuPhieu VARCHAR(30) NOT NULL,
    SoSerial VARCHAR(50) NOT NULL,
    TenKhachHang NVARCHAR(150) NOT NULL,
    SoDienThoaiKhach VARCHAR(15),
    DuocMienPhiBaoHanh BIT NOT NULL DEFAULT 0,
    TienLinhKien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TienCongSuaChua DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TienGiamTru DECIMAL(18, 2) NOT NULL DEFAULT 0,
    ThanhTien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    HinhThucThanhToan NVARCHAR(50),
    TrangThaiHoaDon VARCHAR(30) NOT NULL DEFAULT 'CHUA_THANH_TOAN'
        CHECK (TrangThaiHoaDon IN ('CHUA_THANH_TOAN', 'DA_THANH_TOAN', 'DA_HUY')),
    GhiChu NVARCHAR(255),
    KyHieuNhanVienLap VARCHAR(20),
    NgayLapHoaDon DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE ChiTietHoaDon (
    MaChiTiet INT PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    TenHangMuc NVARCHAR(200) NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18, 2) NOT NULL CHECK (DonGia >= 0),
    TongTien DECIMAL(18, 2) NOT NULL CHECK (TongTien >= 0),
    FOREIGN KEY (MaHoaDon) REFERENCES HoaDonBaoHanh(MaHoaDon) ON DELETE CASCADE
);
GO

INSERT INTO VaiTro VALUES
(1, 'ADMIN', N'Quản lý hệ thống'),
(2, 'TIEP_NHAN', N'Nhân viên tiếp nhận'),
(3, 'KY_THUAT', N'Kỹ thuật viên'),
(4, 'THU_KHO', N'Nhân viên kho'),
(5, 'KE_TOAN', N'Nhân viên thu ngân');

INSERT INTO NhanVien VALUES
(1, 'NV01', N'Nguyễn Minh Quân', '0901000001', 'quan@baohanh.vn', N'Quản lý', N'DANG_LAM_VIEC'),
(2, 'NV02', N'Trần Thị Lan', '0901000002', 'lan@baohanh.vn', N'Tiếp nhận', N'DANG_LAM_VIEC'),
(3, 'NV03', N'Lê Hoàng Nam', '0901000003', 'nam@baohanh.vn', N'Kỹ thuật', N'DANG_LAM_VIEC'),
(4, 'NV04', N'Phạm Quốc Huy', '0901000004', 'huy@baohanh.vn', N'Kho vật tư', N'DANG_LAM_VIEC'),
(5, 'NV05', N'Vũ Thu Hà', '0901000005', 'ha@baohanh.vn', N'Kế toán', N'DANG_LAM_VIEC');

INSERT INTO TaiKhoan VALUES
(1, 1, 'admin', 'HASH_ADMIN_123', 1, 0),
(2, 2, 'tiepnhan', 'HASH_TN_123', 2, 0),
(3, 3, 'kythuat', 'HASH_KT_123', 3, 0),
(4, 4, 'thukho', 'HASH_TK_123', 4, 0),
(5, 5, 'ketoan', 'HASH_KETOAN_123', 5, 0);

INSERT INTO ChinhSachBaoHanh VALUES
(1, 'CS-06', N'Bảo hành tiêu chuẩn 6 tháng', 6),
(2, 'CS-12', N'Bảo hành tiêu chuẩn 12 tháng', 12),
(3, 'CS-24', N'Bảo hành mở rộng 24 tháng', 24);

INSERT INTO ThietBiBaoHanh VALUES
(1, 'SN-LAP-2026001', N'Dell Latitude 5440', N'Tầng 2 - Phòng Kỹ thuật', N'Nguyễn Văn An', '0912345678', 2, '2026-01-15', '2027-01-15', 'CON_BAO_HANH', NULL),
(2, 'SN-PRN-2026002', N'HP LaserJet Pro M404', N'Tầng 1 - Phòng Kế toán', N'Trần Thị Bình', '0987654321', 3, '2025-11-10', '2027-11-10', 'CON_BAO_HANH', NULL),
(3, 'SN-PC-2025003', N'Lenovo ThinkCentre M70', N'Tầng 3 - Kho A', N'Lê Văn Cường', '0933444555', 1, '2025-02-01', '2025-08-01', 'HET_HAN', NULL);

INSERT INTO LichSuBaoHanh VALUES
(1, 1, 'PB-2026-001', '2026-06-20', N'Vệ sinh máy và tra keo tản nhiệt', 1),
(2, 2, 'PB-2026-002', '2026-09-12', N'Thay trục kéo giấy bị mòn', 1);

INSERT INTO LichBaoTriDinhKy VALUES
(1, 1, 6, '2026-06-20', '2026-12-20', N'Kiểm tra pin, quạt tản nhiệt, vệ sinh main', 'NV03', 'CHO_THUC_HIEN'),
(2, 2, 3, '2026-09-12', '2026-12-12', N'Vệ sinh đầu in, kiểm tra trống từ', 'NV03', 'QUA_HAN');

INSERT INTO LinhKien VALUES
(1, 'LK-PIN-01', N'Pin Dell 4-Cell 54Wh', N'Cái', 650000, 950000, 15, 5),
(2, 'LK-SSD-01', N'SSD NVMe 512GB', N'Cái', 850000, 1250000, 8, 3),
(3, 'LK-TRK-01', N'Trục kéo giấy HP M404', N'Bộ', 180000, 320000, 2, 4);

INSERT INTO GiaoDichKho VALUES
(1, 1, 'NHAP_KHO', 20, 'PN-2026-01', 'NV04', '2026-01-10 08:30:00'),
(2, 1, 'XUAT_SUA_CHUA', 5, 'PB-2026-001', 'NV04', '2026-06-20 10:15:00'),
(3, 3, 'NHAP_KHO', 5, 'PN-2026-02', 'NV04', '2026-05-05 09:00:00');

INSERT INTO PhieuBaoTri VALUES
(1, 'PB-2026-001', 'CM', 'SN-LAP-2026001', N'Nguyễn Văn An', '0912345678', 'NV02', 'NV03', 'CAO', '2026-12-24 17:00:00', N'Trầy nhẹ mặt A', N'Máy sập nguồn liên tục', '/images/pb001.jpg', N'Nguồn / Pin', N'Pin chai nặng, cần thay mới', 4.5, 1, 0, 950000, 950000, 'DANG_SUA_CHUA', '2026-12-22 09:00:00', NULL),
(2, 'PB-2026-002', 'PM', 'SN-PRN-2026002', N'Trần Thị Bình', '0987654321', 'NV02', 'NV03', 'TRUNG_BINH', '2026-12-26 17:00:00', N'Bình thường', N'Bảo trì định kỳ 3 tháng', '/images/pb002.jpg', N'Bảo dưỡng', N'Đang chờ linh kiện trục kéo', 1.0, 0, 150000, 320000, 470000, 'CHO_LINH_KIEN', '2026-12-23 08:30:00', NULL);

INSERT INTO DeXuatLinhKien VALUES
(1, 1, 'LK-PIN-01', N'Pin Dell 4-Cell 54Wh', 1, 950000, 'DA_XUAT_KHO', 'NV03', 'NV04'),
(2, 2, 'LK-TRK-01', N'Trục kéo giấy HP M404', 1, 320000, 'CHO_DUYET', 'NV03', NULL);

INSERT INTO NhatKyTrangThaiPhieu VALUES
(1, 1, NULL, 'TIEP_NHAN', N'Tiếp nhận máy từ khách', 'NV02', '2026-12-22 09:00:00'),
(2, 1, 'TIEP_NHAN', 'DANG_KIEM_TRA', N'Chuyển kỹ thuật kiểm tra nguồn', 'NV03', '2026-12-22 10:00:00'),
(3, 1, 'DANG_KIEM_TRA', 'DANG_SUA_CHUA', N'Đã nhận pin từ kho và tiến hành thay', 'NV03', '2026-12-23 09:30:00');

INSERT INTO HoaDonBaoHanh VALUES
(1, 'HD-2026-001', 'PB-2026-001', 'SN-LAP-2026001', N'Nguyễn Văn An', '0912345678', 1, 950000, 0, 950000, 0, N'Chuyển khoản', 'DA_THANH_TOAN', N'Miễn phí theo chính sách bảo hành', 'NV05', '2026-12-23 14:00:00'),
(2, 'HD-2026-002', 'PB-2026-002', 'SN-PRN-2026002', N'Trần Thị Bình', '0987654321', 0, 320000, 150000, 0, 470000, N'Tiền mặt', 'CHUA_THANH_TOAN', N'Thu phí bảo trì và thay trục kéo', 'NV05', '2026-12-23 15:30:00');

INSERT INTO ChiTietHoaDon VALUES
(1, 1, N'Pin Dell 4-Cell 54Wh', 1, 950000, 950000),
(2, 2, N'Trục kéo giấy HP M404', 1, 320000, 320000),
(3, 2, N'Công bảo trì định kỳ', 1, 150000, 150000);
GO

SELECT * FROM VaiTro;
SELECT * FROM NhanVien;
SELECT * FROM TaiKhoan;
SELECT * FROM ChinhSachBaoHanh;
SELECT * FROM ThietBiBaoHanh;
SELECT * FROM LichSuBaoHanh;
SELECT * FROM LichBaoTriDinhKy;
SELECT * FROM LinhKien;
SELECT * FROM GiaoDichKho;
SELECT * FROM PhieuBaoTri;
SELECT * FROM DeXuatLinhKien;
SELECT * FROM NhatKyTrangThaiPhieu;
SELECT * FROM HoaDonBaoHanh;
SELECT * FROM ChiTietHoaDon;
GO