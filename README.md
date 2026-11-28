# Phần Mềm Quản Lý Siêu Thị Mini (Mini Supermarket Management System)

Ứng dụng Desktop quản lý hoạt động bán hàng (POS), nhập kho, tồn kho, khách hàng thành viên và báo cáo doanh thu cho mô hình siêu thị mini, được xây dựng theo **kiến trúc 3 lớp (3-Tier Architecture)** trên nền tảng **C# (.NET Framework 4.7.2)** và **SQL Server**.

---

## 1. Công nghệ sử dụng (Tech Stack)

| Thành phần | Công nghệ |
| :--- | :--- |
| **Ngôn ngữ & Nền tảng** | C# / .NET Framework 4.7.2 |
| **Giao diện (GUI)** | Windows Forms (MDI Parent-Child Forms) |
| **Kiến trúc phần mềm** | 3-Tier Architecture (`UI` - `BUS` - `DAL` + `DTO`) |
| **Cơ sở dữ liệu** | Microsoft SQL Server (Stored Procedures, Constraints, Transactions) |
| **Truy xuất dữ liệu** | ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`, `SqlTransaction`) |
| **Báo cáo & In ấn** | Microsoft ReportViewer (`.rdlc` cho in hóa đơn & báo cáo doanh thu) |

---

## 2. Chức năng chính (Key Features)

- **Đăng nhập, Phân quyền & Quản lý phiên:**
  - Phân quyền giao diện theo chức vụ (`Admin` có toàn quyền quản lý nhân sự, duyệt phiếu nhập và xem báo cáo doanh thu; nhân viên bán hàng/kho chỉ truy cập các nghiệp vụ được cấp).
  - Kiểm soát trạng thái đăng nhập (Online/Offline) tránh đăng nhập trùng một tài khoản trên nhiều máy cùng lúc.
- **Nghiệp vụ Bán hàng (POS) & Thanh toán:**
  - Tra cứu và lọc mặt hàng theo loại sản phẩm, thêm vào giỏ hàng, kiểm tra số lượng tồn kho trực tiếp.
  - Áp dụng tích điểm khách hàng và tự động nâng hạng thành viên (`Đồng` → `Bạc` → `Vàng`) thông qua Stored Procedure.
  - Xuất và in hóa đơn thanh toán bằng **RDLC Report** (`HoaDon_RePort.rdlc`).
- **Nghiệp vụ Nhập kho & Duyệt phiếu nhập:**
  - Lập phiếu nhập hàng từ nhà cung cấp, sử dụng **`SqlTransaction` (Commit/Rollback)** đảm bảo toàn vẹn dữ liệu giữa bảng `PhieuNhap` và `ChiTietPhieuNhap`.
  - Quy trình 2 bước: Nhân viên lập phiếu (`Chờ duyệt`) → Quản trị viên kiểm tra và duyệt phiếu (`frm_QuanLyDuyetPhieu`) để cập nhật tồn kho.
- **Quản lý Danh mục & Tồn kho:**
  - Quản lý Sản phẩm, Loại sản phẩm, Nhà cung cấp, Khách hàng, Nhân viên (tự động sinh mã định danh tăng dần `SPxxx`, `KHxxx`, `NCCxxx`, `PNxxx`, `NVxxx`).
  - Theo dõi số lượng hàng tồn kho theo thời gian thực.
- **Thống kê & Báo cáo Doanh thu:**
  - Lọc doanh thu theo khoảng thời gian hoặc tra cứu theo mã hóa đơn, xem chi tiết mặt hàng từng hóa đơn.
  - Xuất báo cáo tổng hợp doanh thu ra biểu mẫu in ấn **RDLC** (`doanhthu_report.rdlc`).

---

## 3. Cấu trúc dự án (Project Structure)

```text
QL_SIEU_THI_MINI/
├── UI_QLSTMN/          # Presentation Layer: Giao diện WinForms, Dataset & RDLC Reports
├── BUS_QLSTMN/         # Business Logic Layer: Xử lý logic nghiệp vụ & kiểm tra dữ liệu
├── DAL_QLSTMN/         # Data Access Layer: Kết nối ADO.NET, truy vấn SQL & Transaction
├── DAO_QLSTMN/         # DTO (Data Transfer Objects): Các lớp đối tượng truyền dữ liệu
├── Database/
│   └── QL_SieuThiMini.sql  # Script khởi tạo CSDL, bảng, ràng buộc, Stored Procedures & dữ liệu mẫu
└── UI_QLSTMN.slnx      # Visual Studio Solution file
```

---

## 4. Hướng dẫn cài đặt và chạy dự án (Getting Started)

### Yêu cầu môi trường
- **Visual Studio 2022** (có cài workload *.NET desktop development* và tiện ích *Microsoft RDLC Report Designer* nếu cần chỉnh sửa báo cáo).
- **SQL Server** (2019 / 2022 / Express) và **SQL Server Management Studio (SSMS)**.

### Các bước cài đặt
1. **Clone repository:**
   ```bash
   git clone https://github.com/buivanan5206-ctrl/QL_SIEU_THI_MINI.git
   cd QL_SIEU_THI_MINI
   ```
2. **Khởi tạo Cơ sở dữ liệu:**
   - Mở **SSMS**, mở file `Database/QL_SieuThiMini.sql` và nhấn **Execute (F5)**.
   - Script sẽ tự động tạo database `QL_SieuThiMini`, toàn bộ các bảng, khóa ngoại, Stored Procedures và dữ liệu mẫu (40 mặt hàng, 8 nhà cung cấp, 10 loại sản phẩm, tài khoản nhân viên).
3. **Cấu hình chuỗi kết nối (nếu dùng SQL Express hoặc tên Server khác mặc định):**
   - Mặc định dự án sử dụng `Data Source=.;Initial Catalog=QL_SieuThiMini;Integrated Security=True;TrustServerCertificate=True`.
   - Nếu máy bạn dùng `.\SQLEXPRESS`, hãy cập nhật `Data Source=.\SQLEXPRESS` tại 2 nơi:
     - `DAL_QLSTMN/DBConnect.cs` (biến `ConnectionString`)
     - `UI_QLSTMN/App.config`
4. **Build & Chạy ứng dụng:**
   - Mở `UI_QLSTMN.slnx` bằng Visual Studio.
   - Chuột phải vào Solution chọn **Restore NuGet Packages** (để tải tự động gói `ReportViewerControl.Winforms` và `SqlServer.Types`).
   - Đặt `UI_QLSTMN` làm **Startup Project** và nhấn **F5** để chạy.

---

## 5. Tài khoản đăng nhập mẫu (Demo Accounts)

| Mã NV / Tài khoản | Email đăng nhập | Mật khẩu | Vai trò | Quyền hạn |
| :--- | :--- | :--- | :--- | :--- |
| `AD01` | `admin@st.com` | `123` | **Admin** | Toàn quyền (gồm Nhân viên, Duyệt phiếu nhập, Báo cáo doanh thu) |
| `NV01` | `ngan@st.com` | `123` | **Thu Ngân** | Bán hàng, Thanh toán, Khách hàng, Sản phẩm, Tồn kho |
| `NV02` | `kho@st.com` | `123` | **Nhân Viên Kho** | Lập phiếu nhập kho, Nhà cung cấp, Sản phẩm, Tồn kho |

---

## 6. Hình ảnh giao diện (Screenshots)

*(Có thể bổ sung ảnh chụp màn hình Đăng nhập, Màn hình Bán hàng POS, Duyệt phiếu nhập và Báo cáo Doanh thu RDLC vào thư mục `docs/screenshots/` để minh họa trực quan).*
