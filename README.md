# Xây dựng ứng dụng quản lý danh mục cây dược liệu

Đồ án cơ sở ngành, Khoa Công nghệ Thông tin, Trường Kỹ thuật và Công nghệ.

## Giới thiệu

Ứng dụng desktop chạy trên Windows, giúp lưu trữ, tra cứu và thống kê thông tin về cây dược liệu: đặc điểm, giai đoạn phát triển, vụ trồng, giá thị trường, bài thuốc, bệnh và tác dụng phụ.

Dữ liệu mẫu có sẵn 15 cây dược liệu thuộc 5 nhóm: hỗ trợ tiêu hóa, hỗ trợ hô hấp, an thần truyền thống, hỗ trợ chức năng gan và chăm sóc da.

## Chức năng chính

- **Tổng quan:** đếm số nhóm, cây, bài thuốc, bệnh, vụ trồng; xem số cây theo nhóm và tổng lợi nhuận các vụ đã thu hoạch.
- **Tra cứu:** tìm bài thuốc theo bệnh, hoặc xem đầy đủ thông tin của một cây kèm hình ảnh.
- **Danh mục cây:** nhóm cây, cây dược liệu, đặc điểm, giai đoạn phát triển, giá thị trường.
- **Canh tác:** địa chỉ trồng, vụ trồng.
- **Bài thuốc và bệnh:** bài thuốc, bộ phận dùng, thành phần, bệnh, bài thuốc chữa bệnh, tác dụng phụ, bài thuốc gây tác dụng phụ.

Mỗi danh mục đều có thêm, sửa, xóa và tìm kiếm.

Phím tắt: `Ctrl+S` lưu, `Ctrl+F` tìm, `Esc` nhập mới, `F5` tải lại.

## Công nghệ sử dụng

- C#, .NET 8, Windows Forms
- Microsoft SQL Server 2017 trở lên
- ADO.NET với thư viện Microsoft.Data.SqlClient 5.2.2

## Cấu trúc thư mục

```
├── setup/
│   └── QLDuocLieu.sql        Script tạo cơ sở dữ liệu và dữ liệu mẫu
├── src/QuanLyDuocLieu/
│   ├── QuanLyDuocLieu.csproj Tệp dự án
│   ├── Program.cs            Điểm khởi chạy, kiểm tra kết nối
│   ├── CSDL.cs               Chuỗi kết nối và các hàm truy vấn
│   ├── TienIch.cs            Hàm dùng chung
│   ├── GiaoDien.cs           Màu sắc, thông báo, xử lý ảnh
│   ├── Forms/                17 form của ứng dụng
│   └── Images/               Ảnh của 15 cây dược liệu
├── progress-report/          Báo cáo tiến độ
└── thesis/
    ├── doc/                  Báo cáo dạng Word
    ├── pdf/                  Báo cáo dạng PDF
    └── abs/                  Poster
```

## Cài đặt và chạy

### Yêu cầu

- Windows 10 hoặc Windows 11
- SQL Server 2017 trở lên (bản Express, tên phiên bản `SQLEXPRESS`) và SQL Server Management Studio (SSMS)
- Visual Studio 2022 có cài gói **.NET desktop development** (.NET 8)

### Các bước

1. Tải mã nguồn về máy:

   ```bash
   git clone https://github.com/kimbinhkhanh/csn-da24tta-kimbinhkhanh-duoclieu-winforms.git
   ```

2. Mở SSMS, kết nối vào `.\SQLEXPRESS` bằng Windows Authentication.
3. Mở tệp `setup/QLDuocLieu.sql` rồi nhấn **Execute (F5)** để tạo cơ sở dữ liệu `QLDuocLieu`.

   > **Lưu ý:** nếu cơ sở dữ liệu `QLDuocLieu` đã tồn tại, script sẽ xóa và tạo lại từ đầu.

4. Mở `src/QuanLyDuocLieu/QuanLyDuocLieu.csproj` bằng Visual Studio rồi nhấn **F5**.

### Lỗi thường gặp

- **Không kết nối được cơ sở dữ liệu:** kiểm tra dịch vụ SQL Server (SQLEXPRESS) đang chạy và đã chạy tệp `QLDuocLieu.sql`. Nếu máy dùng tên server khác, sửa hằng số `Server` trong tệp `CSDL.cs`.
- **Không hiển thị ảnh cây:** kiểm tra thư mục `Images` có đủ ảnh và tên tệp trùng với cột `HinhAnh` trong bảng `CayDuocLieu`.

## Tác giả

- Sinh viên: Kim Bình Khánh
- MSSV: 110124092
- Lớp: DA24TTA
- Email: binhkhanh572@gmail.com
- Điện thoại: DIEN_SO_DIEN_THOAI
- Giảng viên hướng dẫn: TS. Nguyễn Trần Diễm Hạnh
