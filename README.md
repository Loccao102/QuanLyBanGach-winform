# 🏢 Tài Liệu Hướng Dẫn & Cấu Trúc Mã Nguồn BanGachApp (WinForms C#)

> **Tên ứng dụng:** Phần mềm Quản lý Bán gạch & Vật liệu xây dựng (BanGachApp)  
> **Công nghệ:** C# .NET 8 / WinForms / Entity Framework Core (SQL Server)  
> **Kiến trúc:** Layered Architecture (`Entities` -> `DTOs` -> `DAL` -> `Services` -> `UI / Pages`)  

---

## 📋 MỤC LỤC USE CASES & FILE PATHS

1. [Khung Kiến trúc Core & Cơ sở dữ liệu (Database & Core Infrastructure)](#1-khung-kiến-trúc-core--cơ-sở-dữ-liệu)
2. [Use Case 1: Đăng nhập, Đăng ký & Phân quyền (Authentication & Authorization)](#2-use-case-1-đăng-nhập-đăng-ký--phân-quyền)
3. [Use Case 2: Điều hướng & Giao diện Chính (Main Frame & Navigation)](#3-use-case-2-điều-hướng--giao-diện-chính)
4. [Use Case 3: Báo cáo Thống kê & Dashboard (Analytics & Dashboard)](#4-use-case-3-báo-cáo-thống-kê--dashboard)
5. [Use Case 4: Quản lý Danh mục Gạch / Vật liệu (Category Management)](#5-use-case-4-quản-lý-danh-mục-gạch--vật-liệu)
6. [Use Case 5: Quản lý Sản phẩm & Tồn kho (Product & Inventory Management)](#6-use-case-5-quản-lý-sản-phẩm--tồn-kho)
7. [Use Case 6: Quản lý Khách hàng & Đối tác (Customer Management)](#7-use-case-6-quản-lý-khách-hàng--đối-tác)
8. [Use Case 7: Quản lý Hóa đơn, Bán hàng & Xuất Excel (Sales/Purchase Invoices & Excel Export)](#8-use-case-7-quản-lý-hóa-đơn-bán-hàng--xuất-excel)
9. [Use Case 8: Quản lý Tài khoản Người dùng - Admin (User Management)](#9-use-case-8-quản-lý-tài-khoản-người-dùng)
10. [Thành phần Giao diện Custom & Helper (Theme, Custom Controls, Services)](#10-thành-phần-giao-diện-custom--helper)

---

## 1. Khung Kiến trúc Core & Cơ sở dữ liệu

Tầng cơ sở dữ liệu định nghĩa kết nối, cấu trúc các bảng SQL Server thông qua Entity Framework Core, quản lý session làm việc và phân quyền hệ thống.

* **`/Program.cs`**
  * `Main()`: Điểm khởi chạy ứng dụng, quản lý vòng lặp giữa `LoginForm` và `MainForm` khi người dùng đăng nhập hoặc đăng xuất.
* **`/Data/AppDbContext.cs`**
  * `OnConfiguring(optionsBuilder)`: Cấu hình chuỗi kết nối SQL Server (LocalDB `BanGachAppDb`).
  * `OnModelCreating(modelBuilder)`: Ánh xạ danh sách `DbSet` (`Users`, `Customers`, `Products`, `Invoices`, `InvoiceItems`, `Categories`) tới các bảng trong CSDL.
* **`/Data/Entities/EntityModels.cs`**
  * `UserEntity`: Thực thể bảng `Users` (Id, Username, PasswordHash, Role).
  * `CategoryEntity`: Thực thể bảng `Categories` (Id, Name).
  * `CustomerEntity`: Thực thể bảng `Customers` (Id, CompanyName, TaxCode, Address, ContactPerson, Phone).
  * `ProductEntity`: Thực thể bảng `Products` (Id, Code, Name, Category, CategoryId, Price, Stock).
  * `InvoiceEntity`: Thực thể bảng `Invoices` (Id, Code, Date, Type, CustomerId, CustomerName, Total, Status, PaymentMethod).
  * `InvoiceItemEntity`: Thực thể bảng `InvoiceItems` (Id, InvoiceCode, ProductCode, ProductName, Quantity, Price).
* **`/Session.cs`**
  * `CurrentUser`: Thuộc tính `static` lưu giữ thông tin tài khoản `UserDto` đang đăng nhập trong toàn bộ phiên làm việc.
* **`/Interfaces/IAuthorizable.cs`**
  * `RequiresAdmin`: Interface bắt buộc đối với các UserControl/Page cần phân quyền (Trả về `true` nếu trang chỉ dành cho Admin).

---

## 2. Use Case 1: Đăng nhập, Đăng ký & Phân quyền

Quản lý việc xác thực tài khoản, đăng ký nhân viên mới, mã hóa mật khẩu SHA256 và phân quyền tài khoản (Admin vs Staff).

* **`/Models/Users/UserEnums.cs`**
  * `UserRole`: Enum quy định vai trò tài khoản (`Staff = 0`, `Admin = 1`).
* **`/Models/Users/UserDto.cs`**
  * `UserDto`: Data Transfer Object đại diện cho tài khoản người dùng.
* **`/DAL/UserDal.cs`**
  * `Authenticate(username, passwordHash)`: Xác thực thông tin đăng nhập từ cơ sở dữ liệu.
  * `UsernameExists(username)`: Kiểm tra tên tài khoản đã tồn tại chưa khi đăng ký.
  * `Add(dto)`: Thêm mới tài khoản nhân viên vào hệ thống.
  * `GetAll()`, `Search(query)`, `GetById(id)`: Lấy và tìm kiếm danh sách người dùng.
  * `UpdateRoleAndPassword(userId, role, newPasswordHash)`: Cập nhật vai trò hoặc mật khẩu người dùng.
  * `Delete(id)`: Xóa tài khoản người dùng.
* **`/UI/LoginForm.cs`**
  * `BtnLogin_Click(...)`: Nhận dữ liệu nhập, gọi `HashPassword()` và kiểm tra qua `UserDal.Authenticate()`.
  * `BtnRegister_Click(...)`: Mở form đăng ký tài khoản nhân viên.
  * `HashPassword(password)`: Hàm static mã hóa chuỗi mật khẩu sang dạng mã SHA256.
* **`/UI/RegisterForm.cs`**
  * `BtnSubmit_Click(...)`: Kiểm tra hợp lệ dữ liệu đăng ký và khởi tạo tài khoản mới với vai trò mặc định là `Staff`.

---

## 3. Use Case 2: Điều hướng & Giao diện Chính

Quản lý bố cục màn hình chính, thanh điều hướng Sidebar, Topbar hiển thị người dùng và chuyển đổi trang linh hoạt.

* **`/MainForm.cs`**
  * `BuildSidebar()`: Khởi tạo danh sách nút điều hướng bên trái và đăng ký sự kiện chuyển trang.
  * `BuildTopbar()`: Hiển thị thông tin xin chào người dùng hiện tại và nút Đăng xuất.
  * `LoadPage(page)`: Kiểm tra giao diện trang có triển khai `IAuthorizable` không; nếu trang yêu cầu Admin mà tài khoản hiện tại là Staff thì hiển thị cảnh báo và ngăn truy cập.

---

## 4. Use Case 3: Báo cáo Thống kê & Dashboard

Tổng hợp các chỉ số kinh doanh quan trọng và trực quan hóa dữ liệu bằng biểu đồ.

* **`/Models/Dashboard/DashboardDto.cs`**
  * `DashboardDto`: DTO tổng hợp thông tin Dashboard (Doanh thu, số hóa đơn, số khách hàng, số sản phẩm).
  * `RevenueByDateDto`: DTO doanh thu theo ngày.
  * `CategorySalesDto`: DTO doanh số theo nhóm danh mục gạch.
  * `TopProductDto`: DTO top sản phẩm bán chạy nhất.
* **`/DAL/DashboardDal.cs`**
  * `GetDashboardData()`: Lấy số liệu tổng hợp từ CSDL, tính xu hướng doanh thu 7 ngày gần nhất và danh sách 5 sản phẩm bán chạy nhất.
* **`/Pages/DashboardPage.cs`**
  * `BuildLayout()`: Xây dựng bố cục lưới chứa 4 thẻ chỉ số `StatCard`, biểu đồ đường `MiniLineChart`, biểu đồ tròn `DonutChart` và bảng DataGridView.
  * `LoadData()`: Gọi `DashboardDal` lấy dữ liệu và đổ vào các thành phần đồ họa.

---

## 5. Use Case 4: Quản lý Danh mục Gạch / Vật liệu

Quản lý danh sách các nhóm loại sản phẩm (VD: Gạch ốp lát, Thiết bị vệ sinh, Sơn nước, Phụ kiện).

* **`/Models/Categories/CategoryDto.cs`**
  * `CategoryDto`: DTO danh mục (Id, Name).
* **`/DAL/CategoryDal.cs`**
  * `GetAll()`, `Search(query)`, `GetById(id)`: Lấy danh sách danh mục và lọc theo từ khóa.
  * `SaveOrUpdate(dto)`: Thêm mới hoặc cập nhật tên danh mục.
  * `Delete(id)`: Xóa danh mục khỏi CSDL.
* **`/Pages/CategoriesPage.cs`**
  * `BuildUI()`: Dựng thanh tìm kiếm và các nút chức năng.
  * `LoadData(q)`: Tải danh sách danh mục lên bảng DataGridView.
  * `BtnAdd_Click(...)`, `BtnEdit_Click(...)`, `BtnDelete_Click(...)`: Xử lý thêm, sửa, xóa danh mục.
* **`/UI/CategoryForm.cs`**
  * `BtnSave_Click(...)`: Form Dialog cho phép nhập/sửa tên danh mục.

---

## 6. Use Case 5: Quản lý Sản phẩm & Tồn kho

Quản lý danh mục gạch và vật liệu xây dựng (Mã SP, Tên, Giá, Số lượng tồn kho, Danh mục).

* **`/Models/Products/ProductDto.cs`**
  * `ProductDto`: DTO sản phẩm/gạch.
* **`/DAL/ProductDal.cs`**
  * `GetAll()`, `GetAvailable()`, `Search(query)`, `GetByCode(code)`: Truy vấn danh sách gạch còn kho hoặc tìm kiếm.
  * `SaveOrUpdate(dto)`: Thêm mới hoặc cập nhật thông tin sản phẩm và số lượng tồn kho.
  * `Delete(id)`: Xóa sản phẩm.
* **`/Pages/ProductsPage.cs`**
  * `BuildUI()`, `LoadData(q)`: Quản lý danh sách sản phẩm và bộ lọc.
  * `BtnAdd_Click(...)`, `BtnEdit_Click(...)`, `BtnDelete_Click(...)`: Xử lý CRUD sản phẩm.
* **`/UI/ProductForm.cs`**
  * `BtnSave_Click(...)`: Form nhập thông tin chi tiết sản phẩm (Mã, Tên, Đơn giá, Tồn kho, Nhóm danh mục).

---

## 7. Use Case 6: Quản lý Khách hàng & Đối tác

Quản lý danh sách thông tin đối tác, khách hàng mua gạch và nhà cung cấp.

* **`/Models/Customers/CustomerDto.cs`**
  * `CustomerDto`: DTO thông tin khách hàng/công ty.
* **`/DAL/CustomerDal.cs`**
  * `GetAll()`, `Search(query)`, `GetById(id)`: Truy vấn danh sách khách hàng.
  * `SaveOrUpdate(dto)`: Thêm mới hoặc cập nhật thông tin khách hàng.
  * `Delete(id)`: Xóa khách hàng.
* **`/Pages/CustomersPage.cs`**
  * `BuildUI()`, `LoadData(q)`: Hiển thị bảng danh sách khách hàng.
  * `BtnAdd_Click(...)`, `BtnEdit_Click(...)`, `BtnDelete_Click(...)`: Các thao tác quản lý khách hàng.
* **`/UI/CustomerForm.cs`**
  * `BtnSave_Click(...)`: Form cập nhật thông tin chi tiết (Tên công ty, Mã số thuế, Địa chỉ, Người liên hệ, SĐT).

---

## 8. Use Case 7: Quản lý Hóa đơn, Bán hàng & Xuất Excel

Cho phép lập hóa đơn bán gạch (hoặc nhập kho), tự động trừ/cộng tồn kho trong Transaction, xem lại danh sách hóa đơn và xuất báo cáo ra file Excel.

* **`/Models/Invoices/InvoiceEnums.cs`**
  * `InvoiceType`: Enum loại hóa đơn (`Sale = 0` - Bán hàng, `Purchase = 1` - Nhập hàng).
  * `InvoiceStatus`: Enum trạng thái (`Draft = 0`, `Paid = 1`, `Cancelled = 2`).
  * `PaymentMethod`: Enum phương thức thanh toán (`Cash`, `BankTransfer`, `Credit`).
* **`/Models/Invoices/InvoiceDto.cs` & `InvoiceItemDto.cs`**
  * `InvoiceDto`: DTO tổng quan hóa đơn (Mã, Ngày lập, Loại, Khách hàng, Tổng tiền, Trạng thái).
  * `InvoiceItemDto`: DTO chi tiết mặt hàng trong hóa đơn (Mã SP, Tên SP, Số lượng, Đơn giá).
* **`/DAL/InvoiceDal.cs`**
  * `GetByType(type, search)`: Lấy danh sách hóa đơn bán hoặc nhập.
  * `GetByCode(code)`: Lấy thông tin chi tiết hóa đơn kèm danh sách mặt hàng.
  * `CreateInvoice(invoiceDto, items)`: Tạo hóa đơn mới, chạy Transaction tự động trừ/cộng tồn kho sản phẩm trong bảng `Products`.
  * `UpdateStatus(code, status)`: Cập nhật trạng thái hóa đơn.
  * `GenerateInvoiceCode(type)`: Tự động sinh mã hóa đơn tăng dần (VD: `HDX0001`, `HDN0001`).
* **`/Services/ExcelExportService.cs`**
  * `ExportInvoiceToExcel(invoice, filePath)`: Đọc thông tin hóa đơn và xuất dữ liệu ra file Excel formatted.
* **`/Pages/InvoicePage.cs` (Lập hóa đơn mới)**
  * `BuildUI()`: Dựng giao diện chọn khách hàng, chọn gạch, nhập số lượng, đơn giá và bảng tạm tính.
  * `BtnAddProduct_Click(...)`: Thêm sản phẩm vào danh sách hóa đơn tạm.
  * `BtnSaveInvoice_Click(...)`: Gọi `InvoiceDal.CreateInvoice()` để lưu hóa đơn và cập nhật kho.
  * `BtnExportExcel_Click(...)`: Xuất hóa đơn vừa lập ra file Excel.
* **`/Pages/InvoiceListPage.cs` (Danh sách hóa đơn)**
  * `LoadData()`: Tải danh sách hóa đơn xuất/nhập lên DataGridView.
  * `BtnDetail_Click(...)`: Mở `InvoiceDetailForm` để xem chi tiết.
  * `BtnExportExcel_Click(...)`: Xuất hóa đơn được chọn ra file Excel.
* **`/UI/InvoiceDetailForm.cs`**
  * `LoadData()`: Hiển thị thông tin chi tiết danh sách mặt hàng của hóa đơn và hỗ trợ in ấn / xuất file.

---

## 9. Use Case 8: Quản lý Tài khoản Người dùng

Chức năng dành riêng cho Admin để xem, cấp quyền hoặc tạo/xóa tài khoản người dùng hệ thống.

* **`/Pages/UsersPage.cs`** *(Triển khai `IAuthorizable` -> Yêu cầu Admin)*
  * `RequiresAdmin`: Trả về `true` để hệ thống tự động chặn nếu nhân viên Staff cố tình truy cập.
  * `LoadData(q)`: Hiển thị danh sách tài khoản và phân quyền trong hệ thống.
  * `BtnAdd_Click(...)`, `BtnEdit_Click(...)`, `BtnDelete_Click(...)`: Xử lý quản lý người dùng.
* **`/UI/UserForm.cs`**
  * `BtnSave_Click(...)`: Form phân quyền (Admin / Staff) và đổi mật khẩu tài khoản.

---

## 10. Thành phần Giao diện Custom & Helper

Tầng hỗ trợ giao diện người dùng phẳng, hiện đại và các thành phần vẽ đồ họa custom.

* **`/Theme.cs`**
  * Định nghĩa bảng màu thiết kế (`Primary`, `Background`, `CardBackground`, `SidebarBackground`, `TextPrimary`, `Danger`, `Green`, `Blue`, `Orange`, `Purple`).
  * `Font(size, style)`: Hàm helper tạo Font chuẩn cho ứng dụng.
* **`/GridStyle.cs`**
  * `Apply(dataGridView)`: Hàm helper định dạng toàn bộ DataGridView theo phong cách phẳng, hiện đại (Bo góc, đổi màu hover, dòng chẵn lẻ, căn giữa tiêu đề).
* **`/Controls.cs`**
  * `RoundedPanel`: Control Panel tùy chỉnh hỗ trợ bo tròn góc và màu nền.
  * `SidebarButton`: Nút menu Sidebar custom hỗ trợ trạng thái `Selected` và hover.
  * `StatCard`: Thẻ hiển thị chỉ số thống kê trên Dashboard.
  * `MiniLineChart`: Component tự vẽ biểu đồ đường bằng GDI+ hiển thị xu hướng doanh thu.
  * `DonutChart`: Component tự vẽ biểu đồ tròn Donut bằng GDI+ hiển thị tỷ lệ nhóm gạch bán ra.
* **`/sample_data.sql`**
  * Script SQL khởi tạo bảng CSDL và chèn dữ liệu mẫu ban đầu (Danh mục, Sản phẩm, Khách hàng, Hóa đơn mẫu, Tài khoản admin/staff).
