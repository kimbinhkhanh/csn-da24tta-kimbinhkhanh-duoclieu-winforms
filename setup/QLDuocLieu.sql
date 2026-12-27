/* =====================================================================
   ĐỀ TÀI : QUẢN LÝ DANH MỤC CÂY DƯỢC LIỆU
   CSDL   : QLDuocLieu   (SQL Server 2017 trở lên – chạy trên SSMS)
   Cách chạy: Mở file trong SSMS  ->  nhấn Execute (F5)
   Script sẽ xóa CSDL cũ (nếu có), tạo lại 14 bảng theo ERD,
   nhập dữ liệu mẫu (15 cây, 5 nhóm), tạo view và stored procedure.
   ===================================================================== */

USE master;
GO
IF DB_ID(N'QLDuocLieu') IS NOT NULL
BEGIN
    ALTER DATABASE QLDuocLieu SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLDuocLieu;
END
GO
CREATE DATABASE QLDuocLieu;
GO
USE QLDuocLieu;
GO

/* =====================================================================
   1. TẠO BẢNG
   ===================================================================== */

-- Nhóm cây dược liệu
CREATE TABLE NhomCayDuocLieu (
    MaNhom      VARCHAR(10)    NOT NULL CONSTRAINT PK_NhomCayDuocLieu PRIMARY KEY,
    TenNhom     NVARCHAR(100)  NOT NULL,
    MoTa        NVARCHAR(500)  NULL
);
GO

-- Cây dược liệu (Thuộc: mỗi cây thuộc đúng 1 nhóm)
CREATE TABLE CayDuocLieu (
    MaCay       VARCHAR(10)    NOT NULL CONSTRAINT PK_CayDuocLieu PRIMARY KEY,
    TenCay      NVARCHAR(100)  NOT NULL,
    TenKhoaHoc  NVARCHAR(150)  NULL,
    TenGoiKhac  NVARCHAR(200)  NULL,
    MoTa        NVARCHAR(1000) NULL,
    HinhAnh     NVARCHAR(255)  NULL,   -- chỉ lưu TÊN FILE ảnh, ảnh nằm trong thư mục Images của ứng dụng
    MaNhom      VARCHAR(10)    NOT NULL
        CONSTRAINT FK_Cay_Nhom REFERENCES NhomCayDuocLieu(MaNhom)
);
GO

-- Đặc điểm cây (Có: quan hệ 1-1 với cây)
CREATE TABLE DacDiemCay (
    MaDacDiem   VARCHAR(10)    NOT NULL CONSTRAINT PK_DacDiemCay PRIMARY KEY,
    MaCay       VARCHAR(10)    NOT NULL CONSTRAINT UQ_DacDiem_MaCay UNIQUE
        CONSTRAINT FK_DacDiem_Cay REFERENCES CayDuocLieu(MaCay) ON DELETE CASCADE ON UPDATE CASCADE,
    Than        NVARCHAR(300)  NULL,
    La          NVARCHAR(300)  NULL,
    Hoa         NVARCHAR(300)  NULL,
    Qua         NVARCHAR(300)  NULL,
    Re          NVARCHAR(300)  NULL,
    Canh        NVARCHAR(300)  NULL
);
GO

-- Giai đoạn phát triển (Trải qua: 1 cây có nhiều giai đoạn)
CREATE TABLE GiaiDoanPhatTrien (
    MaGiaiDoan       VARCHAR(10)   NOT NULL CONSTRAINT PK_GiaiDoanPhatTrien PRIMARY KEY,
    MaCay            VARCHAR(10)   NOT NULL
        CONSTRAINT FK_GiaiDoan_Cay REFERENCES CayDuocLieu(MaCay) ON DELETE CASCADE ON UPDATE CASCADE,
    TenGiaiDoan      NVARCHAR(100) NOT NULL,
    ThuTu            INT           NOT NULL CONSTRAINT CK_GiaiDoan_ThuTu CHECK (ThuTu > 0),
    ThoiGian         NVARCHAR(100) NULL,
    DieuKienChamSoc  NVARCHAR(500) NULL,
    MoTa             NVARCHAR(500) NULL
);
GO

-- Địa chỉ trồng
CREATE TABLE DiaChiTrong (
    MaDiaChi    VARCHAR(10)    NOT NULL CONSTRAINT PK_DiaChiTrong PRIMARY KEY,
    DiaChi      NVARCHAR(255)  NOT NULL
);
GO

-- Vụ trồng (Được trồng trong + Diễn ra tại)
CREATE TABLE VuTrong (
    MaVuTrong    VARCHAR(10)   NOT NULL CONSTRAINT PK_VuTrong PRIMARY KEY,
    MaCay        VARCHAR(10)   NOT NULL
        CONSTRAINT FK_VuTrong_Cay REFERENCES CayDuocLieu(MaCay) ON DELETE CASCADE ON UPDATE CASCADE,
    MaDiaChi     VARCHAR(10)   NOT NULL
        CONSTRAINT FK_VuTrong_DiaChi REFERENCES DiaChiTrong(MaDiaChi),
    NgayTrong    DATE          NOT NULL,
    NgayThuHoach DATE          NULL,
    QuyMo        NVARCHAR(50)  NULL,
    DienTich     DECIMAL(12,2) NOT NULL DEFAULT 0 CONSTRAINT CK_VuTrong_DienTich CHECK (DienTich >= 0),
    ChiPhi       DECIMAL(18,0) NOT NULL DEFAULT 0 CONSTRAINT CK_VuTrong_ChiPhi   CHECK (ChiPhi   >= 0),
    DoanhThu     DECIMAL(18,0) NOT NULL DEFAULT 0 CONSTRAINT CK_VuTrong_DoanhThu CHECK (DoanhThu >= 0),
    CONSTRAINT CK_VuTrong_Ngay CHECK (NgayThuHoach IS NULL OR NgayThuHoach >= NgayTrong)
);
GO

-- Giá thị trường (Có giá)
CREATE TABLE GiaThiTruong (
    MaGia        VARCHAR(10)   NOT NULL CONSTRAINT PK_GiaThiTruong PRIMARY KEY,
    MaCay        VARCHAR(10)   NOT NULL
        CONSTRAINT FK_Gia_Cay REFERENCES CayDuocLieu(MaCay) ON DELETE CASCADE ON UPDATE CASCADE,
    NgayCapNhat  DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    GiaBan       DECIMAL(18,0) NOT NULL CONSTRAINT CK_Gia_GiaBan CHECK (GiaBan >= 0)   -- đồng / kg
);
GO

-- Bộ phận dùng
CREATE TABLE BoPhanDung (
    MaBoPhan    VARCHAR(10)    NOT NULL CONSTRAINT PK_BoPhanDung PRIMARY KEY,
    TenBoPhan   NVARCHAR(100)  NOT NULL,
    MoTa        NVARCHAR(500)  NULL
);
GO

-- Bài thuốc
CREATE TABLE BaiThuoc (
    MaBaiThuoc  VARCHAR(10)    NOT NULL CONSTRAINT PK_BaiThuoc PRIMARY KEY,
    TenBaiThuoc NVARCHAR(150)  NOT NULL,
    CachDung    NVARCHAR(1000) NULL,
    LieuLuong   NVARCHAR(300)  NULL
);
GO

-- Thành phần (quan hệ 3 ngôi: Bài thuốc – Cây – Bộ phận dùng)
CREATE TABLE ThanhPhan (
    MaBaiThuoc  VARCHAR(10)   NOT NULL
        CONSTRAINT FK_ThanhPhan_BaiThuoc REFERENCES BaiThuoc(MaBaiThuoc) ON DELETE CASCADE ON UPDATE CASCADE,
    MaCay       VARCHAR(10)   NOT NULL
        CONSTRAINT FK_ThanhPhan_Cay REFERENCES CayDuocLieu(MaCay) ON DELETE CASCADE ON UPDATE CASCADE,
    MaBoPhan    VARCHAR(10)   NOT NULL
        CONSTRAINT FK_ThanhPhan_BoPhan REFERENCES BoPhanDung(MaBoPhan),
    KhoiLuong   DECIMAL(10,2) NOT NULL CONSTRAINT CK_ThanhPhan_KhoiLuong CHECK (KhoiLuong > 0),  -- gam
    CachBaoChe  NVARCHAR(300) NULL,
    CONSTRAINT PK_ThanhPhan PRIMARY KEY (MaBaiThuoc, MaCay, MaBoPhan)
);
GO

-- Bệnh
CREATE TABLE Benh (
    MaBenh      VARCHAR(10)    NOT NULL CONSTRAINT PK_Benh PRIMARY KEY,
    TenBenh     NVARCHAR(150)  NOT NULL,
    TrieuChung  NVARCHAR(500)  NULL,
    MoTa        NVARCHAR(500)  NULL
);
GO

-- Chữa (Bài thuốc – Bệnh)
CREATE TABLE Chua (
    MaBaiThuoc    VARCHAR(10)  NOT NULL
        CONSTRAINT FK_Chua_BaiThuoc REFERENCES BaiThuoc(MaBaiThuoc) ON DELETE CASCADE ON UPDATE CASCADE,
    MaBenh        VARCHAR(10)  NOT NULL
        CONSTRAINT FK_Chua_Benh REFERENCES Benh(MaBenh) ON DELETE CASCADE ON UPDATE CASCADE,
    MucDoHieuQua  NVARCHAR(20) NULL
        CONSTRAINT CK_Chua_MucDo CHECK (MucDoHieuQua IN (N'Cao', N'Trung bình', N'Thấp')),
    CONSTRAINT PK_Chua PRIMARY KEY (MaBaiThuoc, MaBenh)
);
GO

-- Tác dụng phụ
CREATE TABLE TacDungPhu (
    MaTDP       VARCHAR(10)    NOT NULL CONSTRAINT PK_TacDungPhu PRIMARY KEY,
    TenTDP      NVARCHAR(150)  NOT NULL,
    MoTa        NVARCHAR(500)  NULL,
    MucDo       NVARCHAR(20)   NULL
        CONSTRAINT CK_TDP_MucDo CHECK (MucDo IN (N'Nhẹ', N'Trung bình', N'Nặng'))
);
GO

-- Gây ra (Bài thuốc – Tác dụng phụ)
CREATE TABLE GayRa (
    MaBaiThuoc  VARCHAR(10) NOT NULL
        CONSTRAINT FK_GayRa_BaiThuoc REFERENCES BaiThuoc(MaBaiThuoc) ON DELETE CASCADE ON UPDATE CASCADE,
    MaTDP       VARCHAR(10) NOT NULL
        CONSTRAINT FK_GayRa_TDP REFERENCES TacDungPhu(MaTDP) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT PK_GayRa PRIMARY KEY (MaBaiThuoc, MaTDP)
);
GO

/* =====================================================================
   2. DỮ LIỆU MẪU
   ===================================================================== */

-- 2.1 Nhóm cây dược liệu (5 nhóm)
INSERT INTO NhomCayDuocLieu (MaNhom, TenNhom, MoTa) VALUES
('ND01', N'Hỗ trợ tiêu hóa',       N'Các cây giúp kích thích tiêu hóa, giảm đầy bụng, chống tiêu chảy'),
('ND02', N'Hỗ trợ hô hấp',         N'Các cây giúp giải cảm, giảm ho, thông mũi, làm dịu họng'),
('ND03', N'An thần truyền thống',  N'Các cây giúp an thần, dễ ngủ, giảm căng thẳng theo kinh nghiệm dân gian'),
('ND04', N'Hỗ trợ chức năng gan',  N'Các cây giúp mát gan, lợi mật, hỗ trợ giải độc gan'),
('ND05', N'Chăm sóc da',           N'Các cây giúp làm dịu da, kháng viêm, hỗ trợ trị mụn và làm lành tổn thương');
GO

-- 2.2 Cây dược liệu (15 cây – đúng mã cây / mã nhóm)
INSERT INTO CayDuocLieu (MaCay, TenCay, TenKhoaHoc, TenGoiKhac, MoTa, MaNhom) VALUES
('CD001', N'Gừng',          N'Zingiber officinale Roscoe',               N'Khương, Sinh khương, Can khương',
          N'Vị cay, tính ấm. Giúp ấm bụng, chống nôn, kích thích tiêu hóa, giải cảm lạnh.', 'ND01'),
('CD002', N'Nghệ vàng',     N'Curcuma longa L.',                          N'Khương hoàng, Uất kim',
          N'Vị cay đắng, tính ấm. Chứa curcumin, hỗ trợ dạ dày, kháng viêm, làm lành vết thương.', 'ND01'),
('CD003', N'Lá ổi',         N'Psidium guajava L.',                        N'Phan thạch lựu',
          N'Vị chát, tính bình. Lá và búp non có tác dụng cầm tiêu chảy, kháng khuẩn đường ruột.', 'ND01'),
('CD004', N'Húng chanh',    N'Plectranthus amboinicus (Lour.) Spreng.',   N'Rau tần, Dương tử tô, Rau thơm lông',
          N'Vị cay chua, tính ấm, mùi thơm. Dùng chữa ho, viêm họng, cảm cúm.', 'ND02'),
('CD005', N'Bạc hà',        N'Mentha arvensis L.',                        N'Bạc hà nam, Húng cây',
          N'Vị cay, tính mát. Chứa menthol, giúp giải cảm, thông mũi, giảm ho.', 'ND02'),
('CD006', N'Tía tô',        N'Perilla frutescens (L.) Britton',           N'Tử tô, É tía',
          N'Vị cay, tính ấm. Giải cảm, tán hàn, giảm ho, chống nôn.', 'ND02'),
('CD007', N'Lạc tiên',      N'Passiflora foetida L.',                     N'Nhãn lồng, Chùm bao, Hồng tiên',
          N'Vị ngọt hơi đắng, tính mát. Giúp an thần, dễ ngủ, giảm hồi hộp.', 'ND03'),
('CD008', N'Tâm sen',       N'Nelumbo nucifera Gaertn.',                  N'Liên tâm, Liên tử tâm',
          N'Chồi mầm xanh trong hạt sen. Vị đắng, tính hàn. Thanh tâm, an thần, giảm mất ngủ.', 'ND03'),
('CD009', N'Vông nem',      N'Erythrina variegata L.',                    N'Hải đồng, Thích đồng',
          N'Lá vị đắng nhạt, tính bình. Lá non dùng an thần, gây ngủ, hạ huyết áp nhẹ.', 'ND03'),
('CD010', N'Atisô',         N'Cynara scolymus L.',                        N'Ác-ti-sô, Artichaut',
          N'Vị đắng, tính mát. Lợi mật, mát gan, hỗ trợ giảm mỡ máu.', 'ND04'),
('CD011', N'Nhân trần',     N'Adenosma caeruleum R. Br.',                 N'Chè cát, Hoắc hương núi',
          N'Vị đắng, hơi cay, tính mát. Thanh nhiệt, lợi mật, chữa vàng da.', 'ND04'),
('CD012', N'Diệp hạ châu',  N'Phyllanthus urinaria L.',                   N'Chó đẻ răng cưa, Cam kiềm',
          N'Vị đắng, tính mát. Hỗ trợ giải độc gan, hạ men gan, lợi tiểu.', 'ND04'),
('CD013', N'Nha đam',       N'Aloe vera (L.) Burm.f.',                    N'Lô hội, Long tu',
          N'Gel lá vị đắng, tính hàn. Làm dịu da, dưỡng ẩm, hỗ trợ làm lành bỏng nhẹ.', 'ND05'),
('CD014', N'Chè xanh',      N'Camellia sinensis (L.) Kuntze',             N'Trà, Chè tươi',
          N'Vị đắng chát, tính mát. Kháng khuẩn, chống oxy hóa, dùng tắm rửa trị mẩn ngứa.', 'ND05'),
('CD015', N'Kim ngân',      N'Lonicera japonica Thunb.',                  N'Nhẫn đông, Kim ngân hoa, Song hoa',
          N'Vị ngọt, tính hàn. Thanh nhiệt giải độc, trị mụn nhọt, mẩn ngứa.', 'ND05');
GO

-- Gán tên file ảnh cho 15 cây (file ảnh đặt trong thư mục Images)
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD001_gung.jpg'         WHERE MaCay = 'CD001';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD002_nghe_vang.jpg'    WHERE MaCay = 'CD002';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD003_la_oi.jpg'        WHERE MaCay = 'CD003';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD004_hung_chanh.jpg'   WHERE MaCay = 'CD004';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD005_bac_ha.jpg'       WHERE MaCay = 'CD005';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD006_tia_to.jpg'       WHERE MaCay = 'CD006';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD007_lac_tien.jpg'     WHERE MaCay = 'CD007';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD008_tam_sen.jpg'      WHERE MaCay = 'CD008';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD009_vong_nem.jpg'     WHERE MaCay = 'CD009';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD010_atiso.jpg'        WHERE MaCay = 'CD010';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD011_nhan_tran.jpg'    WHERE MaCay = 'CD011';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD012_diep_ha_chau.jpg' WHERE MaCay = 'CD012';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD013_nha_dam.jpg'      WHERE MaCay = 'CD013';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD014_che_xanh.jpg'     WHERE MaCay = 'CD014';
UPDATE CayDuocLieu SET HinhAnh = N'ImagesCD015_kim_ngan.jpg'     WHERE MaCay = 'CD015';
GO

-- 2.3 Đặc điểm cây (Thân, Lá, Hoa, Quả, Rễ, Cành)
INSERT INTO DacDiemCay (MaDacDiem, MaCay, Than, La, Hoa, Qua, Re, Canh) VALUES
('DD001','CD001', N'Thân giả cao 0,6–1 m do bẹ lá ôm nhau; thân rễ (củ) nạc, phân nhánh', N'Hình mác, mọc so le, không cuống, có mùi thơm',
                  N'Cụm hoa hình bông mọc từ gốc, màu vàng lục, môi tím', N'Quả nang, ít gặp', N'Thân rễ ruột vàng nhạt, vị cay nồng', N'Không phân cành'),
('DD002','CD002', N'Thân giả cao 0,6–1 m do bẹ lá tạo thành', N'To, hình trái xoan thuôn, hai mặt nhẵn, có bẹ',
                  N'Cụm hoa hình trụ, lá bắc màu lục nhạt pha hồng', N'Quả nang, hiếm khi có', N'Thân rễ ruột vàng cam, mùi thơm đặc trưng', N'Không phân cành'),
('DD003','CD003', N'Thân gỗ nhỏ cao 3–10 m, vỏ nhẵn bong từng mảng', N'Mọc đối, hình bầu dục, gân nổi rõ mặt dưới, vò có mùi thơm',
                  N'Màu trắng, mọc đơn độc hoặc 2–3 hoa ở nách lá', N'Quả mọng hình cầu hoặc hình lê, nhiều hạt', N'Rễ cọc ăn sâu', N'Cành non có 4 cạnh, phủ lông mịn'),
('DD004','CD004', N'Thân thảo mọng nước, cao 20–50 cm, phủ lông', N'Dày, mọng nước, mép khía tai bèo, mùi thơm như chanh',
                  N'Nhỏ, màu tím nhạt, mọc thành chùm ở ngọn', N'Quả bế tư nhỏ', N'Rễ chùm', N'Phân nhiều nhánh, dễ giâm cành'),
('DD005','CD005', N'Thân thảo, tiết diện vuông, cao 30–60 cm', N'Mọc đối, hình trứng, mép răng cưa, mùi thơm mát',
                  N'Nhỏ, màu tím hồng, mọc vòng ở kẽ lá', N'Quả bế nhỏ, ít khi gặp', N'Thân rễ bò lan, rễ chùm', N'Nhánh mọc đối'),
('DD006','CD006', N'Thân thảo cao 0,5–1 m, thân vuông có lông', N'Mọc đối, mép khía răng, mặt dưới màu tím',
                  N'Nhỏ, màu trắng hoặc tím, mọc thành chùm', N'Quả bế tư nhỏ hình cầu', N'Rễ cọc', N'Phân cành, có lông'),
('DD007','CD007', N'Dây leo thân mềm, phủ lông', N'Mọc so le, chia 3 thùy, có lông',
                  N'Màu trắng pha tím, có tràng phụ dạng sợi', N'Hình trứng, bọc trong lá bắc dạng lưới, chín màu vàng', N'Rễ chùm', N'Có tua cuốn để leo'),
('DD008','CD008', N'Thân rễ (ngó sen) mọc trong bùn', N'Hình khiên tròn, nổi trên mặt nước, cuống dài có gai nhỏ',
                  N'To, màu hồng hoặc trắng, nhiều cánh, thơm', N'Gương sen chứa nhiều hạt; tâm sen là chồi mầm xanh trong hạt', N'Rễ bất định mọc ở mấu ngó sen', N'Không có cành'),
('DD009','CD009', N'Thân gỗ cao 10–20 m, có gai ngắn', N'Lá kép 3 lá chét hình tam giác',
                  N'Màu đỏ tươi, mọc thành chùm', N'Quả đậu, thắt lại giữa các hạt', N'Rễ cọc', N'Cành có gai hình nón'),
('DD010','CD010', N'Thân thảo lớn cao 1–1,2 m, có rãnh dọc', N'To, xẻ thùy sâu, mặt dưới phủ lông trắng',
                  N'Cụm hoa đầu to, lá bắc dày, hoa màu tím', N'Quả bế có mào lông', N'Rễ cọc', N'Ít phân cành'),
('DD011','CD011', N'Thân thảo cao 30–60 cm, có lông, toàn cây thơm', N'Mọc đối, hình trứng, mép khía răng',
                  N'Màu xanh tím, mọc ở kẽ lá và đầu cành', N'Quả nang, nhiều hạt nhỏ', N'Rễ chùm', N'Thân và cành phủ lông mịn'),
('DD012','CD012', N'Thân thảo cao 20–40 cm, màu đỏ nhạt', N'Nhỏ, mọc so le xếp 2 dãy như lá kép lông chim',
                  N'Rất nhỏ, đơn tính, mọc ở kẽ lá', N'Quả nang nhỏ hình cầu nằm dưới lá, mặt sần', N'Rễ cọc nhỏ', N'Cành nhỏ mang lá'),
('DD013','CD013', N'Thân ngắn, gần như không có thân', N'Dày, mọng nước, hình mũi mác, mép có gai, chứa gel trong suốt',
                  N'Màu vàng cam, mọc trên cán hoa dài', N'Quả nang', N'Rễ chùm', N'Không có cành'),
('DD014','CD014', N'Cây bụi hoặc gỗ nhỏ, thường xanh', N'Mọc so le, hình bầu dục, mép răng cưa',
                  N'Màu trắng, nhị vàng, thơm nhẹ', N'Quả nang có 3 ô', N'Rễ cọc ăn sâu', N'Phân cành nhiều'),
('DD015','CD015', N'Dây leo bằng thân quấn', N'Mọc đối, hình trứng, có lông',
                  N'Mọc thành đôi ở kẽ lá, mới nở màu trắng sau chuyển vàng, thơm', N'Quả mọng hình cầu, màu đen', N'Rễ chùm', N'Cành non có lông mịn');
GO

-- 2.4 Giai đoạn phát triển (3 giai đoạn / cây)
INSERT INTO GiaiDoanPhatTrien (MaGiaiDoan, MaCay, TenGiaiDoan, ThuTu, ThoiGian, DieuKienChamSoc, MoTa) VALUES
('GD001','CD001',N'Nảy mầm',1,N'0–1 tháng',N'Đất tơi xốp, giữ ẩm, phủ rơm',N'Mầm nhú từ mắt củ giống'),
('GD002','CD001',N'Sinh trưởng thân lá',2,N'2–7 tháng',N'Tưới đủ ẩm, vun gốc, bón thúc kali',N'Ra nhiều nhánh, củ phình to'),
('GD003','CD001',N'Thu hoạch',3,N'8–10 tháng',N'Ngừng tưới 2 tuần trước thu hoạch',N'Lá vàng úa, đào lấy củ'),
('GD004','CD002',N'Nảy mầm',1,N'0–1 tháng',N'Đất thoát nước tốt, giữ ẩm',N'Mầm mọc từ củ giống'),
('GD005','CD002',N'Sinh trưởng',2,N'2–8 tháng',N'Làm cỏ, vun gốc, bón phân chuồng',N'Bộ lá phát triển mạnh, củ hình thành'),
('GD006','CD002',N'Thu hoạch',3,N'9–10 tháng',N'Chọn ngày khô ráo',N'Lá héo vàng, đào lấy củ'),
('GD007','CD003',N'Cây con',1,N'0–6 tháng',N'Tưới thường xuyên, che nắng gắt',N'Cây ra lá non, bén rễ'),
('GD008','CD003',N'Kiến thiết cơ bản',2,N'6–18 tháng',N'Tỉa cành tạo tán, bón phân định kỳ',N'Tán lá phát triển'),
('GD009','CD003',N'Thu hái lá',3,N'Từ tháng 18',N'Hái búp và lá bánh tẻ',N'Thu hái quanh năm'),
('GD010','CD004',N'Giâm cành',1,N'0–2 tuần',N'Đất ẩm, nơi râm mát',N'Cành ra rễ'),
('GD011','CD004',N'Sinh trưởng',2,N'2 tuần–2 tháng',N'Tưới vừa phải, tránh úng',N'Ra nhiều nhánh lá'),
('GD012','CD004',N'Thu hái',3,N'Từ tháng 2',N'Hái lá bánh tẻ',N'Có thể thu hái liên tục'),
('GD013','CD005',N'Trồng thân ngầm',1,N'0–3 tuần',N'Đất ẩm, nhiều mùn',N'Thân ngầm nảy chồi'),
('GD014','CD005',N'Sinh trưởng',2,N'1–3 tháng',N'Tưới đủ nước, bón đạm nhẹ',N'Phát triển thân lá'),
('GD015','CD005',N'Thu hoạch',3,N'3–4 tháng',N'Cắt khi cây sắp ra hoa',N'Hàm lượng tinh dầu cao nhất'),
('GD016','CD006',N'Gieo hạt',1,N'0–2 tuần',N'Đất tơi, giữ ẩm',N'Hạt nảy mầm'),
('GD017','CD006',N'Sinh trưởng',2,N'2 tuần–2 tháng',N'Tưới đều, làm cỏ',N'Phát triển lá'),
('GD018','CD006',N'Thu hái',3,N'2–4 tháng',N'Thu lá trước khi ra hoa',N'Hái lá, cành non'),
('GD019','CD007',N'Gieo hạt',1,N'0–1 tháng',N'Đất ẩm, ánh sáng nhẹ',N'Cây con mọc'),
('GD020','CD007',N'Leo giàn',2,N'1–3 tháng',N'Làm giàn, tưới ẩm',N'Dây leo phát triển'),
('GD021','CD007',N'Thu hoạch',3,N'3–5 tháng',N'Cắt phần trên mặt đất',N'Phơi khô làm thuốc'),
('GD022','CD008',N'Trồng ngó',1,N'0–1 tháng',N'Ruộng bùn, mực nước 20–30 cm',N'Ngó sen ra lá'),
('GD023','CD008',N'Ra hoa',2,N'2–4 tháng',N'Giữ mực nước ổn định',N'Hoa nở rộ'),
('GD024','CD008',N'Thu hạt lấy tâm',3,N'4–6 tháng',N'Thu gương sen già',N'Tách hạt lấy tâm sen'),
('GD025','CD009',N'Cây con',1,N'0–6 tháng',N'Tưới ẩm, che bóng',N'Cây bén rễ'),
('GD026','CD009',N'Phát triển tán',2,N'6–24 tháng',N'Tỉa cành, bón phân',N'Tán lá rộng'),
('GD027','CD009',N'Thu hái lá',3,N'Từ năm 2',N'Hái lá bánh tẻ',N'Thu lá làm thuốc'),
('GD028','CD010',N'Ươm cây con',1,N'0–2 tháng',N'Khí hậu mát 15–20°C',N'Cây con 4–5 lá'),
('GD029','CD010',N'Sinh trưởng',2,N'2–6 tháng',N'Bón phân, tưới đủ ẩm',N'Phát triển lá lớn'),
('GD030','CD010',N'Ra hoa – thu hoạch',3,N'6–10 tháng',N'Thu hoa khi chưa nở',N'Thu lá, hoa, thân, rễ'),
('GD031','CD011',N'Gieo hạt',1,N'0–1 tháng',N'Đất cát pha, giữ ẩm',N'Hạt nảy mầm'),
('GD032','CD011',N'Sinh trưởng',2,N'1–3 tháng',N'Làm cỏ, tưới vừa',N'Phát triển thân lá'),
('GD033','CD011',N'Thu hoạch',3,N'3–4 tháng',N'Cắt khi cây ra hoa',N'Phơi âm can'),
('GD034','CD012',N'Gieo hạt',1,N'0–3 tuần',N'Đất ẩm, nắng nhẹ',N'Cây con mọc'),
('GD035','CD012',N'Sinh trưởng',2,N'3 tuần–2 tháng',N'Tưới ẩm, làm cỏ',N'Ra hoa, kết quả'),
('GD036','CD012',N'Thu hoạch',3,N'2–3 tháng',N'Nhổ cả cây',N'Phơi khô toàn cây'),
('GD037','CD013',N'Trồng chồi',1,N'0–1 tháng',N'Đất cát, thoát nước tốt',N'Chồi bén rễ'),
('GD038','CD013',N'Sinh trưởng',2,N'1–6 tháng',N'Tưới ít, nhiều nắng',N'Lá dày lên'),
('GD039','CD013',N'Thu hoạch lá',3,N'Từ tháng 6',N'Cắt lá già ở gốc',N'Thu định kỳ'),
('GD040','CD014',N'Ươm cành',1,N'0–6 tháng',N'Che bóng, giữ ẩm',N'Cành ra rễ'),
('GD041','CD014',N'Kiến thiết cơ bản',2,N'6–36 tháng',N'Đốn tạo tán, bón phân',N'Hình thành tán chè'),
('GD042','CD014',N'Kinh doanh – hái búp',3,N'Từ năm thứ 3',N'Hái 1 tôm 2 lá',N'Thu hoạch nhiều lứa/năm'),
('GD043','CD015',N'Giâm cành',1,N'0–1 tháng',N'Đất ẩm, nơi râm',N'Cành ra rễ'),
('GD044','CD015',N'Leo giàn',2,N'1–12 tháng',N'Làm giàn, tỉa cành',N'Dây phát triển mạnh'),
('GD045','CD015',N'Thu hái hoa',3,N'Từ năm 2',N'Hái hoa sắp nở, sáng sớm',N'Phơi âm can giữ màu');
GO

-- 2.5 Địa chỉ trồng
INSERT INTO DiaChiTrong (MaDiaChi, DiaChi) VALUES
('DC001', N'Đà Lạt - Lâm Đồng'),
('DC002', N'Sa Pa - Lào Cai'),
('DC003', N'Văn Giang - Hưng Yên'),
('DC004', N'Tân Cương - Thái Nguyên'),
('DC005', N'Phan Rang - Khánh Hòa (Ninh Thuận cũ)'),
('DC006', N'Củ Chi - TP. Hồ Chí Minh'),
('DC007', N'Tháp Mười - Đồng Tháp'),
('DC008', N'Nghĩa Trai - Hưng Yên');
GO

-- 2.6 Vụ trồng
INSERT INTO VuTrong (MaVuTrong, MaCay, MaDiaChi, NgayTrong, NgayThuHoach, QuyMo, DienTich, ChiPhi, DoanhThu) VALUES
('VT001','CD001','DC006','2025-02-10','2025-11-20',N'Trang trại',    3000, 45000000, 90000000),
('VT002','CD002','DC008','2025-03-01','2025-12-15',N'Hộ gia đình',   1500, 20000000, 42000000),
('VT003','CD003','DC003','2024-05-01','2025-10-01',N'Hộ gia đình',   1000, 15000000, 28000000),
('VT004','CD004','DC006','2025-06-01','2025-09-01',N'Hộ gia đình',    300,  3000000,  8000000),
('VT005','CD005','DC002','2025-04-01','2025-07-15',N'Hợp tác xã',    2000, 25000000, 55000000),
('VT006','CD006','DC003','2025-05-10','2025-08-20',N'Hộ gia đình',    500,  5000000, 12000000),
('VT007','CD007','DC006','2025-03-15','2025-08-01',N'Hộ gia đình',    800,  8000000, 18000000),
('VT008','CD008','DC007','2025-01-20','2025-07-10',N'Hợp tác xã',   10000, 80000000,190000000),
('VT009','CD009','DC008','2024-03-01','2025-09-01',N'Hộ gia đình',    600,  6000000, 14000000),
('VT010','CD010','DC001','2025-01-05','2025-10-10',N'Trang trại',    5000,120000000,210000000),
('VT011','CD011','DC008','2025-02-15','2025-06-10',N'Hợp tác xã',    2500, 22000000, 48000000),
('VT012','CD012','DC006','2025-04-20','2025-07-20',N'Hộ gia đình',   1200, 10000000, 24000000),
('VT013','CD013','DC005','2025-01-10','2025-09-30',N'Trang trại',    8000, 60000000,135000000),
('VT014','CD014','DC004','2023-02-01','2025-11-30',N'Doanh nghiệp', 20000,250000000,480000000),
('VT015','CD015','DC002','2024-08-01','2025-08-30',N'Hợp tác xã',    3000, 40000000, 95000000),
('VT016','CD010','DC001','2026-01-05', NULL,       N'Trang trại',    5000,125000000,        0),
('VT017','CD001','DC003','2026-02-15', NULL,       N'Hộ gia đình',   1000, 16000000,        0);
GO

-- 2.7 Giá thị trường (đồng / kg)
INSERT INTO GiaThiTruong (MaGia, MaCay, NgayCapNhat, GiaBan) VALUES
('MG001','CD001','2026-06-01', 35000),
('MG002','CD002','2026-06-01', 60000),
('MG003','CD003','2026-06-01', 50000),
('MG004','CD004','2026-06-01', 40000),
('MG005','CD005','2026-06-01',120000),
('MG006','CD006','2026-06-01', 80000),
('MG007','CD007','2026-06-01', 45000),
('MG008','CD008','2026-06-01',350000),
('MG009','CD009','2026-06-01', 60000),
('MG010','CD010','2026-06-01',150000),
('MG011','CD011','2026-06-01', 70000),
('MG012','CD012','2026-06-01', 55000),
('MG013','CD013','2026-06-01',  8000),
('MG014','CD014','2026-06-01', 30000),
('MG015','CD015','2026-06-01',400000),
('MG016','CD001','2026-11-01', 38000),
('MG017','CD008','2026-11-01',370000),
('MG018','CD010','2026-11-01',145000),
('MG019','CD015','2026-11-01',420000),
('MG020','CD014','2026-11-01', 32000);
GO

-- 2.8 Bộ phận dùng
INSERT INTO BoPhanDung (MaBoPhan, TenBoPhan, MoTa) VALUES
('BP001', N'Thân rễ (củ)',             N'Phần thân phình to dưới mặt đất'),
('BP002', N'Lá',                        N'Lá bánh tẻ hoặc búp non'),
('BP003', N'Hoa',                       N'Hoa hoặc nụ hoa'),
('BP004', N'Quả',                       N'Quả chín hoặc quả non'),
('BP005', N'Toàn cây',                  N'Phần trên mặt đất (thân, cành, lá)'),
('BP006', N'Vỏ thân',                   N'Vỏ của thân hoặc cành'),
('BP007', N'Tâm (chồi mầm hạt)',        N'Chồi mầm màu xanh nằm giữa hạt sen'),
('BP008', N'Gel lá',                    N'Phần thịt lá trong suốt, mọng nước');
GO

-- 2.9 Bài thuốc
INSERT INTO BaiThuoc (MaBaiThuoc, TenBaiThuoc, CachDung, LieuLuong) VALUES
('BT001', N'Trà gừng mật ong',              N'Hãm gừng thái lát với nước sôi 10 phút, thêm 1 thìa mật ong, uống ấm sau ăn', N'2 lần/ngày'),
('BT002', N'Nghệ mật ong',                  N'Trộn tinh bột nghệ với mật ong, uống trước bữa ăn 30 phút',                  N'1 thìa cà phê x 2 lần/ngày'),
('BT003', N'Nước sắc lá ổi – gừng',          N'Sao vàng lá ổi, sắc cùng gừng nướng với 300 ml nước còn 100 ml',             N'Chia 2 lần uống trong ngày'),
('BT004', N'Húng chanh hấp đường phèn',     N'Thái nhỏ lá húng chanh, hấp cách thủy với đường phèn 15 phút, lấy nước uống',  N'1 thìa cà phê x 3 lần/ngày'),
('BT005', N'Nồi xông giải cảm',             N'Đun sôi các loại lá, trùm khăn xông hơi 10–15 phút rồi lau khô người',       N'1 lần/ngày, tối đa 3 ngày'),
('BT006', N'Trà an thần lạc tiên',          N'Sắc lạc tiên, lá vông và tâm sen với 500 ml nước còn 200 ml, uống buổi tối',  N'1 thang/ngày'),
('BT007', N'Trà tâm sen',                   N'Hãm tâm sen với nước sôi 10 phút, uống trước khi ngủ 30 phút',               N'3–5 g/ngày'),
('BT008', N'Trà atisô',                     N'Sắc hoặc hãm lá atisô với nước sôi, uống thay nước trong ngày',               N'10–20 g/ngày'),
('BT009', N'Thuốc sắc nhân trần – diệp hạ châu', N'Sắc với 600 ml nước còn 200 ml, chia uống sau ăn',                      N'1 thang/ngày, 2–4 tuần'),
('BT010', N'Gel nha đam đắp da',            N'Gọt vỏ, rửa sạch nhựa vàng, lấy gel đắp lên vùng da tổn thương 15–20 phút',  N'2–3 lần/ngày'),
('BT011', N'Nước lá chè xanh tắm rửa',      N'Đun sôi lá chè xanh, để ấm dùng tắm hoặc rửa vùng da mẩn ngứa',               N'1 lần/ngày'),
('BT012', N'Trà kim ngân hoa',              N'Hãm hoa kim ngân với nước sôi 10 phút, uống thay trà',                        N'10–15 g/ngày'),
('BT013', N'Thuốc mát gan tổng hợp',        N'Sắc atisô, nhân trần, diệp hạ châu với 800 ml nước còn 250 ml',               N'1 thang/ngày, chia 2 lần');
GO

-- 2.10 Thành phần bài thuốc (Bài thuốc – Cây – Bộ phận dùng)
INSERT INTO ThanhPhan (MaBaiThuoc, MaCay, MaBoPhan, KhoiLuong, CachBaoChe) VALUES
('BT001','CD001','BP001', 10, N'Gừng tươi rửa sạch, thái lát mỏng'),
('BT002','CD002','BP001', 20, N'Nghệ tươi giã, lọc lấy tinh bột, phơi khô'),
('BT003','CD003','BP002', 20, N'Lá ổi non rửa sạch, sao vàng'),
('BT003','CD001','BP001',  5, N'Gừng tươi nướng cháy vỏ, thái lát'),
('BT004','CD004','BP002', 15, N'Lá rửa sạch, thái nhỏ'),
('BT005','CD006','BP002', 30, N'Lá tươi rửa sạch'),
('BT005','CD005','BP002', 20, N'Lá tươi rửa sạch'),
('BT005','CD004','BP002', 20, N'Lá tươi rửa sạch'),
('BT005','CD001','BP001', 10, N'Gừng tươi đập dập'),
('BT006','CD007','BP005', 20, N'Phơi khô, sao qua'),
('BT006','CD009','BP002', 15, N'Lá non phơi khô, sao vàng'),
('BT006','CD008','BP007',  5, N'Tâm sen phơi khô'),
('BT007','CD008','BP007',  3, N'Tâm sen phơi khô, sao thơm'),
('BT008','CD010','BP002', 15, N'Lá thái nhỏ, sấy khô'),
('BT009','CD011','BP005', 20, N'Phơi âm can'),
('BT009','CD012','BP005', 20, N'Phơi khô toàn cây'),
('BT010','CD013','BP008', 30, N'Lấy gel lá tươi, rửa sạch nhựa vàng'),
('BT011','CD014','BP002',100, N'Lá chè tươi vò nát'),
('BT012','CD015','BP003', 12, N'Hoa phơi âm can'),
('BT013','CD010','BP002', 15, N'Lá sấy khô'),
('BT013','CD011','BP005', 15, N'Phơi âm can'),
('BT013','CD012','BP005', 15, N'Phơi khô toàn cây');
GO

-- 2.11 Bệnh
INSERT INTO Benh (MaBenh, TenBenh, TrieuChung, MoTa) VALUES
('BE001', N'Đầy bụng, khó tiêu',     N'Chướng bụng, ợ hơi, ăn không ngon',         N'Rối loạn tiêu hóa chức năng thường gặp'),
('BE002', N'Tiêu chảy',              N'Đi ngoài phân lỏng nhiều lần, đau bụng',    N'Thường do nhiễm khuẩn hoặc ăn uống không hợp vệ sinh'),
('BE003', N'Cảm lạnh',               N'Sổ mũi, hắt hơi, ớn lạnh, nhức đầu',        N'Do nhiễm lạnh, thay đổi thời tiết'),
('BE004', N'Ho, viêm họng',          N'Ho khan hoặc ho có đờm, rát họng',          N'Viêm đường hô hấp trên'),
('BE005', N'Mất ngủ',                N'Khó vào giấc, ngủ không sâu, hay tỉnh giấc', N'Rối loạn giấc ngủ'),
('BE006', N'Căng thẳng, lo âu',      N'Hồi hộp, bồn chồn, khó tập trung',          N'Suy nhược thần kinh nhẹ'),
('BE007', N'Gan nhiễm mỡ',           N'Mệt mỏi, đầy bụng, men gan tăng nhẹ',       N'Tích tụ mỡ trong tế bào gan'),
('BE008', N'Viêm gan, vàng da',      N'Vàng da, vàng mắt, nước tiểu sẫm màu',      N'Tổn thương gan gây ứ mật'),
('BE009', N'Mụn nhọt, mẩn ngứa',     N'Nổi mụn, mẩn đỏ, ngứa ngáy',                N'Viêm da do nhiệt độc'),
('BE010', N'Bỏng nhẹ, khô da',       N'Da đỏ rát, bong tróc, khô ráp',             N'Tổn thương da nông, độ 1'),
('BE011', N'Viêm loét dạ dày',       N'Đau thượng vị, ợ chua, buồn nôn',           N'Tổn thương niêm mạc dạ dày');
GO

-- 2.12 Chữa (Bài thuốc – Bệnh)
INSERT INTO Chua (MaBaiThuoc, MaBenh, MucDoHieuQua) VALUES
('BT001','BE001',N'Trung bình'), ('BT001','BE003',N'Cao'),
('BT002','BE011',N'Cao'),        ('BT002','BE001',N'Trung bình'),
('BT003','BE002',N'Cao'),
('BT004','BE004',N'Cao'),
('BT005','BE003',N'Cao'),
('BT006','BE005',N'Cao'),        ('BT006','BE006',N'Trung bình'),
('BT007','BE005',N'Trung bình'), ('BT007','BE006',N'Cao'),
('BT008','BE007',N'Trung bình'),
('BT009','BE008',N'Cao'),        ('BT009','BE007',N'Trung bình'),
('BT010','BE010',N'Cao'),        ('BT010','BE009',N'Trung bình'),
('BT011','BE009',N'Trung bình'),
('BT012','BE009',N'Cao'),        ('BT012','BE004',N'Trung bình'),
('BT013','BE007',N'Cao'),        ('BT013','BE008',N'Trung bình');
GO

-- 2.13 Tác dụng phụ
INSERT INTO TacDungPhu (MaTDP, TenTDP, MoTa, MucDo) VALUES
('TDP001', N'Nóng trong, nhiệt miệng',     N'Dùng nhiều vị cay ấm gây nóng, lở miệng',            N'Nhẹ'),
('TDP002', N'Cồn cào, kích ứng dạ dày',    N'Dùng lúc đói hoặc liều cao gây khó chịu dạ dày',     N'Trung bình'),
('TDP003', N'Hạ huyết áp, chóng mặt',      N'Người huyết áp thấp cần thận trọng',                N'Trung bình'),
('TDP004', N'Buồn ngủ ban ngày',           N'Uể oải, giảm tỉnh táo khi dùng liều cao',           N'Nhẹ'),
('TDP005', N'Đi ngoài phân lỏng',          N'Tác dụng nhuận, lợi mật gây đi ngoài',              N'Nhẹ'),
('TDP006', N'Dị ứng, kích ứng da',         N'Mẩn đỏ, ngứa ở người có cơ địa nhạy cảm',          N'Nhẹ'),
('TDP007', N'Lạnh bụng, mệt mỏi',          N'Thuốc tính hàn dùng kéo dài gây lạnh bụng',         N'Trung bình'),
('TDP008', N'Táo bón',                     N'Vị chát dùng quá liều gây táo bón',                 N'Nhẹ'),
('TDP009', N'Ra nhiều mồ hôi, mất nước',   N'Xông quá lâu gây mất nước, choáng',                 N'Trung bình');
GO

-- 2.14 Gây ra (Bài thuốc – Tác dụng phụ)
INSERT INTO GayRa (MaBaiThuoc, MaTDP) VALUES
('BT001','TDP001'), ('BT001','TDP002'),
('BT002','TDP002'),
('BT003','TDP008'),
('BT005','TDP001'), ('BT005','TDP009'),
('BT006','TDP003'), ('BT006','TDP004'),
('BT007','TDP003'), ('BT007','TDP004'),
('BT008','TDP005'),
('BT009','TDP007'),
('BT010','TDP006'),
('BT011','TDP006'),
('BT012','TDP007'),
('BT013','TDP005'), ('BT013','TDP007');
GO

/* =====================================================================
   3. VIEW & STORED PROCEDURE (dùng cho màn hình Tra cứu / Tổng quan)
   ===================================================================== */

-- Thông tin đầy đủ của cây (nhóm + đặc điểm + giá mới nhất)
CREATE VIEW vw_CayDuocLieu_ChiTiet AS
SELECT c.MaCay, c.TenCay, c.TenKhoaHoc, c.TenGoiKhac, c.MoTa, c.HinhAnh,
       n.MaNhom, n.TenNhom,
       d.Than, d.La, d.Hoa, d.Qua, d.Re, d.Canh,
       (SELECT TOP 1 g.GiaBan FROM GiaThiTruong g
         WHERE g.MaCay = c.MaCay ORDER BY g.NgayCapNhat DESC) AS GiaMoiNhat
FROM CayDuocLieu c
JOIN NhomCayDuocLieu n ON n.MaNhom = c.MaNhom
LEFT JOIN DacDiemCay d ON d.MaCay = c.MaCay;
GO

-- Hiệu quả kinh tế từng vụ trồng
CREATE VIEW vw_HieuQuaVuTrong AS
SELECT v.MaVuTrong, c.TenCay, dc.DiaChi, v.NgayTrong, v.NgayThuHoach, v.QuyMo,
       v.DienTich, v.ChiPhi, v.DoanhThu, (v.DoanhThu - v.ChiPhi) AS LoiNhuan
FROM VuTrong v
JOIN CayDuocLieu c  ON c.MaCay = v.MaCay
JOIN DiaChiTrong dc ON dc.MaDiaChi = v.MaDiaChi;
GO

-- Tra cứu bài thuốc theo bệnh
CREATE PROCEDURE sp_TraCuuTheoBenh @MaBenh VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT bt.MaBaiThuoc  AS [Mã BT],
           bt.TenBaiThuoc AS [Bài thuốc],
           ch.MucDoHieuQua AS [Hiệu quả],
           (SELECT STRING_AGG(c.TenCay + N' (' + bp.TenBoPhan + N', ' + FORMAT(tp.KhoiLuong, '0.##') + N' g)', N'; ')
              FROM ThanhPhan tp
              JOIN CayDuocLieu c ON c.MaCay = tp.MaCay
              JOIN BoPhanDung bp ON bp.MaBoPhan = tp.MaBoPhan
             WHERE tp.MaBaiThuoc = bt.MaBaiThuoc) AS [Thành phần],
           bt.CachDung  AS [Cách dùng],
           bt.LieuLuong AS [Liều lượng],
           ISNULL((SELECT STRING_AGG(t.TenTDP, N'; ')
                     FROM GayRa g JOIN TacDungPhu t ON t.MaTDP = g.MaTDP
                    WHERE g.MaBaiThuoc = bt.MaBaiThuoc), N'Chưa ghi nhận') AS [Tác dụng phụ]
    FROM Chua ch
    JOIN BaiThuoc bt ON bt.MaBaiThuoc = ch.MaBaiThuoc
    WHERE ch.MaBenh = @MaBenh
    ORDER BY CASE ch.MucDoHieuQua WHEN N'Cao' THEN 1 WHEN N'Trung bình' THEN 2 ELSE 3 END;
END
GO

-- Tra cứu các bài thuốc có sử dụng 1 cây
CREATE PROCEDURE sp_TraCuuTheoCay @MaCay VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT bt.MaBaiThuoc  AS [Mã BT],
           bt.TenBaiThuoc AS [Bài thuốc],
           bp.TenBoPhan   AS [Bộ phận dùng],
           tp.KhoiLuong   AS [Khối lượng (g)],
           tp.CachBaoChe  AS [Cách bào chế],
           (SELECT STRING_AGG(b.TenBenh, N'; ')
              FROM Chua ch JOIN Benh b ON b.MaBenh = ch.MaBenh
             WHERE ch.MaBaiThuoc = bt.MaBaiThuoc) AS [Chữa bệnh]
    FROM ThanhPhan tp
    JOIN BaiThuoc bt   ON bt.MaBaiThuoc = tp.MaBaiThuoc
    JOIN BoPhanDung bp ON bp.MaBoPhan = tp.MaBoPhan
    WHERE tp.MaCay = @MaCay;
END
GO

/* =====================================================================
   4. KIỂM TRA NHANH
   ===================================================================== */
SELECT c.MaCay AS [Mã cây], c.TenCay AS [Tên cây], c.MaNhom AS [Mã nhóm], n.TenNhom AS [Tên nhóm]
FROM CayDuocLieu c JOIN NhomCayDuocLieu n ON n.MaNhom = c.MaNhom
ORDER BY c.MaCay;
GO
