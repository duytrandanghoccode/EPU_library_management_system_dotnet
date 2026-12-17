# HỆ THỐNG QUẢN LÝ THƯ VIỆN EPU

Báo cáo kết thúc môn **Lập trình .NET** — Ứng dụng desktop C# WinForms (.NET Framework 4.7.2) theo kiến trúc 3 lớp, CSDL MySQL.

## 1. Giới thiệu đề tài

Ứng dụng hỗ trợ số hóa và vận hành nghiệp vụ quản lý thư viện tại Trường Đại học Điện lực (EPU):

- **Hệ thống & Kho sách:** đăng nhập, phân quyền Quản trị viên / Thủ thư, quản lý danh mục thể loại, nhà xuất bản và kho đầu sách.
- **Độc giả & Mượn – Trả sách:** quản lý hồ sơ độc giả, kiểm tra và gia hạn thẻ thư viện, lập phiếu mượn (tự động kiểm tra hạn thẻ, trừ tồn kho trong transaction) và xử lý trả sách (cộng lại tồn kho, tính số ngày mượn và cảnh báo quá hạn).
- **Nhân sự, Vi phạm & Báo cáo:** quản lý tài khoản nhân viên, lập biên bản xử lý vi phạm (quá hạn, hư hỏng, mất sách) và thống kê số liệu mượn trả.

| Thành phần | Lựa chọn |
|---|---|
| Ngôn ngữ / Framework | C# WinForms (.NET Framework 4.7.2) |
| CSDL | MySQL 8.0 (thư viện `MySql.Data`) |
| Kiến trúc | 3 lớp: DTO – DAL – BUS – GUI |
| Truy cập dữ liệu | ADO.NET, câu lệnh SQL có tham số (`MySqlParameter`), `MySqlTransaction` |
| IDE | Visual Studio 2019 / 2022 |

- **Báo cáo chi tiết (PDF):** [Xem báo cáo dự án](BaoCao_QuanLyThuVien_EPU.pdf)
- **Slide thuyết trình (PDF):** [Xem slide báo cáo](slide_bao_cao.pdf)

## 2. Thành viên nhóm

- **Trường:** Đại học Điện lực (EPU) — Khoa Công nghệ thông tin
- **Môn:** Lập trình .NET

| STT | Họ và tên | Mã sinh viên | Phụ trách |
|---|---|---|---|
| 1 | Trần Đình Duy | 24810320299 | Hệ thống & Kho sách (Màn hình 1, 2, 3) |
| 2 | Nguyễn Hữu Trường | 24810320290 | Độc giả & Mượn – Trả sách (Màn hình 4, 5, 6) |
| 3 | Nguyễn Văn An | 24810320020 | Nhân sự, Vi phạm & Báo cáo (Màn hình 7, 8, 9) |

## 3. Phân công công việc

### Trần Đình Duy — Hệ thống & Kho sách

- **Màn hình 1 – Đăng nhập & phân quyền:** bảng `TaiKhoan`, xác thực tài khoản đăng nhập, lưu phiên làm việc và điều hướng màn hình chính.
- **Màn hình 2 – Quản lý Thể loại & Nhà xuất bản:** bảng `TheLoai`, `NhaXuatBan`, thêm / sửa / xóa danh mục cơ sở.
- **Màn hình 3 – Quản lý Sách:** bảng `Sach`, load dữ liệu Thể loại/NXB lên `ComboBox`, thêm / sửa / xóa, tìm kiếm và quản lý số lượng tồn kho (`SoLuong`).
- **Việc chung:** khởi tạo Solution, cấu trúc thư mục 3 lớp và luồng điều hướng mở đầu.
- **Đầu ra:** `frmLogin`, `frmDanhMuc`, `frmSach` (3 Form độc lập cho Màn hình 1, 2, 3).

### Nguyễn Hữu Trường — Độc giả & Mượn – Trả sách

- **Màn hình 4 – Quản lý Độc giả:** bảng `DocGia`, thêm / sửa / xóa độc giả, tự động đồng bộ trạng thái thẻ (`Hoạt động` / `Hết hạn`) theo ngày hiện tại và hỗ trợ gia hạn thẻ nhanh (+1 năm).
- **Màn hình 5 – Lập Phiếu Mượn:** bảng `PhieuMuon`, `ChiTietPhieuMuon`; chọn nhiều sách vào giỏ mượn, kiểm tra điều kiện thẻ còn hạn và tồn kho (hỗ trợ sửa/xóa trực tiếp số lượng trên giỏ), lưu phiếu kèm trừ `SoLuong` trong bảng `Sach` bằng `MySqlTransaction` (tự động `Rollback` nếu thẻ hết hạn hoặc kho không đủ sách).
- **Màn hình 6 – Quản lý Trả Sách:** hiển thị danh sách phiếu đang mượn và chi tiết từng cuốn sách trong phiếu; tự động tính số ngày đã mượn, cảnh báo đỏ nếu quá hạn trả, ghi nhận tình trạng sách khi trả (`Bình thường`, `Hư hỏng nhẹ`, `Mất sách`) và cộng lại số lượng vào kho trong transaction.
- **Việc chung:** hoàn thiện script CSDL dùng chung (`Database/QuanLyThuVienDB.sql`) và tài liệu dự án (`README.md`).
- **Đầu ra:** `frmMuonTraSach` (giao diện 3 Tab tích hợp Màn hình 4, 5, 6).

### Nguyễn Văn An — Nhân sự, Vi phạm & Báo cáo

- **Màn hình 7 – Quản lý Nhân viên:** bảng `NhanVien`, thêm / sửa / xóa tài khoản thủ thư, phân quyền đăng nhập (tự động đồng bộ sang bảng `TaiKhoan` qua Trigger).
- **Màn hình 8 – Xử lý Vi phạm:** bảng `ViPham`, kế thừa dữ liệu phiếu trả quá hạn/hư hỏng từ Màn hình 6 để lập phiếu phạt và theo dõi nộp phạt.
- **Màn hình 9 – Báo cáo Thống kê:** truy vấn tổng hợp (`JOIN` / `COUNT` / `SUM`) thống kê sách mượn nhiều nhất, tình hình mượn trả và hiển thị bảng dữ liệu thống kê.
- **Đầu ra:** `frmQuanLyNhanVien`, `frmXuLyViPham`, `frmBaoCaoThongKe` (3 Form độc lập cho Màn hình 7, 8, 9).

## 4. Các file từng người đã làm

Đường dẫn tính từ thư mục `QuanLyThuVien/`.

### Trần Đình Duy

| Lớp | File | Nội dung |
|---|---|---|
| DAL | `DAL/TaiKhoanDAL.cs` | Truy vấn xác thực đăng nhập tài khoản từ bảng `TaiKhoan` |
| DAL | `DAL/TheLoaiDAL.cs` | Thêm / sửa / xóa / lấy danh sách thể loại sách |
| DAL | `DAL/SachDAL.cs` | Truy vấn quản lý thông tin đầu sách và số lượng tồn |
| GUI | `GUI/frmLogin.cs`, `GUI/frmDanhMuc.cs`, `GUI/frmSach.cs` | Giao diện đăng nhập hệ thống, quản lý thể loại/NXB và quản lý danh mục sách |
| Chung | `QuanLyThuVien.slnx`, `QuanLyThuVien.csproj`, `App.config`, `Program.cs`, `.gitignore` | Khởi tạo solution, project và cấu hình gói NuGet |

### Nguyễn Hữu Trường

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/MuonTraDTO.cs` | Chứa `DocGiaDTO` (hồ sơ độc giả, hạn thẻ) và `ChiTietMuonDTO` (thông tin sách trong giỏ mượn) |
| DAL | `DAL/MuonTraDAL.cs` | Xử lý CRUD bảng `DocGia`; tự động cập nhật trạng thái thẻ; thực thi `LapPhieuMuon` và `XacNhanTraSach` an toàn qua `MySqlTransaction` |
| BUS | `BUS/MuonTraBUS.cs` | Trung gian kiểm tra nghiệp vụ và điều phối dữ liệu giữa `frmMuonTraSach` và `MuonTraDAL` |
| GUI | `GUI/frmMuonTraSach.cs`, `GUI/frmMuonTraSach.Designer.cs`, `GUI/frmMuonTraSach.resx` | Giao diện 3 Tab (`TabControl`): Quản lý Độc giả, Lập Phiếu Mượn (giỏ sách + lịch sử phiếu) và Quản lý Trả Sách (tính ngày mượn + cảnh báo quá hạn) |
| CSDL | `Database/QuanLyThuVienDB.sql` *(ở thư mục gốc)* | Toàn bộ script khởi tạo CSDL `QuanLyThuVien` (9 bảng + 3 Trigger đồng bộ + dữ liệu mẫu kiểm thử) |
| Chung | `README.md`, `images/` *(ở thư mục gốc)* | Tài liệu hướng dẫn dự án và bộ ảnh minh họa kết quả các màn hình chức năng |

### Nguyễn Văn An

| Lớp | File | Nội dung |
|---|---|---|
| DTO | `DTO/NhanVienDTO.cs`, `DTO/ViPhamDTO.cs`, `DTO/ThongKeDTO.cs` | Chứa các đối tượng truyền dữ liệu hồ sơ nhân viên, biên bản vi phạm/tiền phạt và chỉ số báo cáo thống kê |
| DAL | `DAL/NhanVienDAL.cs`, `DAL/ViPhamDAL.cs`, `DAL/ThongKeDAL.cs` | Truy vấn CRUD bảng `NhanVien`, `ViPham`; tính toán số ngày quá hạn và truy vấn tổng hợp (`JOIN` / `SUM` / `GROUP BY`) phục vụ thống kê |
| BUS | `BUS/NhanVienBUS.cs`, `BUS/ViPhamBUS.cs`, `BUS/ThongKeBUS.cs` | Kiểm tra dữ liệu đầu vào, áp dụng định mức tính tiền phạt quá hạn và điều phối nghiệp vụ lên tầng giao diện |
| GUI | `GUI/frmQuanLyNhanVien.cs`, `GUI/frmXuLyViPham.cs`, `GUI/frmBaoCaoThongKe.cs` *(kèm `.Designer.cs`, `.resx`)* | Giao diện Màn hình 7 (Quản lý Nhân viên), Màn hình 8 (Xử lý Vi phạm & Thu phạt) và Màn hình 9 (Báo cáo Thống kê tổng hợp) |

## 5. Cấu trúc thư mục dự án

```text
EPU_library_management_system_dotnet/
├── Database/
│   └── QuanLyThuVienDB.sql
├── images/
│   ├── 01_main_screen.png
│   ├── 02_crud_screen.png
│   ├── 03_transaction_screen.png
│   ├── 04_report_screen.png
│   └── 05_error_handling.png
├── QuanLyThuVien/
│   ├── BUS/
│   ├── DAL/
│   ├── DTO/
│   ├── GUI/
│   ├── Properties/
│   ├── App.config
│   ├── packages.config
│   ├── Program.cs
│   └── QuanLyThuVien.csproj
├── .gitignore
├── QuanLyThuVien.sln
├── QuanLyThuVien.slnx
└── README.md
```

| Thư mục | Vai trò |
|---|---|
| `DTO/` | Lớp đối tượng truyền dữ liệu thuần (`DocGiaDTO`, `ChiTietMuonDTO`, `NhanVienDTO`, `ViPhamDTO`, `ThongKeDTO`) |
| `DAL/` | Truy cập MySQL: mở kết nối, chạy SQL có tham số (`MySqlParameter`), transaction (`MySqlTransaction`) |
| `BUS/` | Kiểm tra dữ liệu đầu vào, xử lý nghiệp vụ và điều phối dữ liệu từ DAL lên GUI |
| `GUI/` | Các Form giao diện WinForms (`frmLogin`, `frmDanhMuc`, `frmSach`, `frmMuonTraSach`, `frmQuanLyNhanVien`, `frmXuLyViPham`, `frmBaoCaoThongKe`) |
| `Database/` | Script SQL khởi tạo 9 bảng, 3 Trigger đồng bộ tài khoản và dữ liệu mẫu dùng chung (`QuanLyThuVienDB.sql`) |
| `images/` | Lưu trữ 5 ảnh chụp màn hình ứng dụng chạy thực tế phục vụ minh họa trong `README.md` |

Mỗi thành viên phát triển trên một nhánh Git riêng (feature/...), viết code trong các file thuộc phân hệ của mình để tránh xung đột khi gộp vào nhánh main.

## 6. Hướng dẫn cài đặt & chạy

1. **Cài đặt môi trường:** Visual Studio 2019/2022 (workload *.NET desktop development*) và MySQL Server 8.0 kèm MySQL Workbench.
2. **Khởi tạo CSDL:** mở **MySQL Workbench**, kết nối `localhost:3306` (`root` / `12345`), mở và chạy toàn bộ file `Database/QuanLyThuVienDB.sql` để tạo database `QuanLyThuVien` cùng dữ liệu mẫu.
3. **Mở Project:**
   - Với Visual Studio 2022+: mở trực tiếp file `QuanLyThuVien.slnx`.
   - Với Visual Studio 2019: chọn **File -> Open -> Project/Solution...** trỏ tới `QuanLyThuVien/QuanLyThuVien.csproj`, lưu lại file `.sln` và chuột phải vào Solution chọn **Restore NuGet Packages** để tải `MySql.Data`.
4. **Chạy ứng dụng:** nhấn **F5 (Start)** để khởi động chương trình.

## 7. Tài khoản demo & Dữ liệu mẫu

### Bảng tóm tắt thông tin kiểm thử nhanh

| Loại dữ liệu | Thông tin mẫu trong CSDL | Ghi chú kiểm thử |
|---|---|---|
| Tài khoản Quản trị viên | `admin` / `123456` | Quyền Quản trị viên (`NV01` — Trần Đình Duy) |
| Tài khoản Thủ thư | `thuthu01` / `123456` | Quyền Thủ thư (`NV02` — Nguyễn Văn An, đồng bộ tự động qua Trigger) |
| Thể loại & NXB mẫu | `TL01` (Lập trình .NET), `TL02` (Cơ sở dữ liệu), `NXB01` (NXB Giáo Dục) | Dữ liệu danh mục gốc nạp lên ComboBox ở Màn hình 3 |
| Đầu sách mẫu | `S01` (Lập trình C# WinForms — SL: 15), `S02` (Tối ưu hóa CSDL SQL Server — SL: 10) | Dùng để kiểm thử trừ/cộng tồn kho khi mượn – trả |
| Độc giả thẻ còn hạn | `DG01` — Nguyễn Hữu Trường | Thẻ hạn đến `2027-01-01` (Mượn sách hợp lệ) |
| Độc giả thẻ hết hạn | `DG02` — Lê Thị Thu Hà | Thẻ hết hạn `2026-01-01` (Dùng để test chặn lập phiếu & Rollback) |
| Phiếu mượn mẫu | `PM01` (đúng hạn), `PM02` (quá hạn) | Dùng để test chức năng trả sách, cộng kho và cảnh báo quá hạn |
| Biên bản vi phạm mẫu | `VP01` (Quá hạn — Chưa thanh toán), `VP02` (Hư hỏng — Đã thanh toán) | Dùng để test thu phạt ở Màn hình 8 và tổng hợp tiền phạt ở Màn hình 9 |

## 8. Hình ảnh kết quả các màn hình chức năng

1. **Màn hình Chính / Tổng quan hệ thống:**
![Màn hình chính](./images/01_main_screen.png)

2. **Màn hình Quản lý Danh mục (CRUD - Thêm/Sửa/Xóa):**
![Màn hình CRUD](./images/02_crud_screen.png)

3. **Màn hình Thực thi Nghiệp vụ chính (Lập Phiếu Mượn & Quản lý Mượn – Trả):**
![Màn hình Nghiệp vụ](./images/03_transaction_screen.png)

4. **Màn hình Báo cáo - Thống kê:**
![Màn hình Thống kê](./images/04_report_screen.png)

5. **Minh họa An toàn Dữ liệu (Phòng chống SQL Injection / Báo lỗi Transaction Rollback):**
![Minh họa Xử lý lỗi](./images/05_error_handling.png)



