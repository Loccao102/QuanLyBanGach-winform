# Phần mềm quản lý bán gạch xây dựng — bản rút gọn

WinForms (.NET 8), không phụ thuộc thư viện ngoài (không cần Guna UI2 hay NuGet
gì cả) — toàn bộ giao diện flat/hiện đại, bo góc, biểu đồ được tự vẽ bằng GDI+.

## Cách chạy
1. Cần Windows + [.NET 8 SDK](https://dotnet.microsoft.com/download).
2. Mở thư mục này bằng Visual Studio 2022 (File → Open → Project/Solution →
   chọn `BanGachApp.csproj`), nhấn F5. Hoặc chạy bằng dòng lệnh:
   ```
   dotnet run
   ```

## Cấu trúc
- `Theme.cs` — bảng màu/typography dùng chung, sửa ở đây để đổi theme.
- `Controls.cs` — các control tự vẽ: RoundedPanel, StatCard, MiniLineChart,
  DonutChart, SidebarButton, StatusBadge.
- `GridStyle.cs` — style DataGridView phẳng, đồng nhất.
- `Models.cs` — model + dữ liệu mẫu trong bộ nhớ (thay bằng CSDL thật khi cần).
- `MainForm.cs` — khung sườn: sidebar + header + chuyển trang.
- `Pages/` — 4 màn hình: Dashboard, Sản phẩm, Bán hàng, Danh sách hóa đơn.

## Đã lược bớt so với bản gốc
Không có: đăng nhập, quản lý danh mục (loại SP/đơn vị tính), quản lý khách
hàng riêng, nhập hàng, báo cáo/thống kê nâng cao, quản lý người dùng/cài đặt.
Có thể thêm lại dễ dàng bằng cách tạo thêm 1 file trong `Pages/` và 1 nút
trong sidebar (`MainForm.BuildSidebar`).

## Ghi chú
Dữ liệu hiện là dữ liệu mẫu trong bộ nhớ (mất khi đóng app) — mục đích để bạn
xem giao diện. Khi nối CSDL thật, chỉ cần thay `DataStore` bằng lớp gọi
SQL Server/MySQL, các trang UI không cần đổi.
