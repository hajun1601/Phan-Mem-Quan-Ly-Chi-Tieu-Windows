# Quản Lý Chi Tiêu (C# WinForms, .NET 8)

Ứng dụng quản lý thu – chi cá nhân, giao diện đen – đỏ – hồng, icon theo ảnh bạn gửi.

## Chạy
Cần Windows + .NET 8 SDK (https://dotnet.microsoft.com/download).

    cd QuanLyChiTieu
    dotnet run

Hoặc mở `QuanLyChiTieu.csproj` bằng Visual Studio 2022 rồi bấm F5.

## Đóng gói thành 1 file .exe
    dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
File nằm trong `bin\Release\net8.0-windows\win-x64\publish\`.

## Tính năng
- Thêm / sửa / xóa giao dịch (Ctrl+N để thêm nhanh, Enter / double-click để sửa, Delete để xóa).
- Mỗi giao dịch: ngày, loại (thu/chi), danh mục, số tiền, nội dung (chi gì), thanh toán bằng gì,
  nơi chi tiêu / nguồn thu, ghi chú.
- Quản lý danh mục chi, danh mục thu, phương thức thanh toán (thêm, đổi tên, xóa).
- Lọc theo thời gian, loại, danh mục, từ khóa; thẻ tổng thu / tổng chi / số dư cập nhật theo bộ lọc.
- Thống kê theo danh mục (biểu đồ cột).
- Nhập / xuất CSV (mở được bằng Excel, hỗ trợ tiếng Việt). Nhập tự bỏ qua giao dịch đã có.

## Định dạng CSV
Cột: Ngày, Loại, Danh mục, Số tiền, Phương thức, Nội dung, Nơi chi tiêu, Ghi chú
Ví dụ: 2026-12-10,Chi,Ăn uống,45000,Tiền mặt,Phở bò,Quán phở Thìn,
- Ngày: yyyy-MM-dd hoặc dd/MM/yyyy. Loại: Thu hoặc Chi.
- Danh mục chưa có sẽ được tự tạo khi nhập.

## Dữ liệu
Lưu tự động tại `%AppData%\QuanLyChiTieu\data.json` (sao chép file này để sao lưu).

Code sửa dụng : C# - Csharp | Được viết bằng AI
