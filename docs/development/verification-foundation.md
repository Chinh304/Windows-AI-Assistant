# Xác minh foundation

Ngày: 06/12/2026. Môi trường: Windows, .NET SDK 10.0.302.

## Kết quả local

- Locked restore thành công; Release build không warning/error.
- 27 tests pass: 17 routing và 10 infrastructure/persistence/config/catalog.
- Publish self-contained win-x64 thành công; output chứa executable, catalog và cấu hình mẫu.
- Markdown local links, JSON, project XML và PowerShell syntax đã kiểm tra.
- Đã mở cửa sổ WPF: xem bố cục, avatar, tab notes và kết quả LocalService khi nhấn thử route.
- Đã kiểm tra lưu ghi chú rỗng không ghi dữ liệu. Persistence tiếng Việt qua reopen đã kiểm tra bằng integration test.

## Chưa được xác minh

Máy Windows sạch chưa có runtime, DPI/đa màn hình, session dài, mascot nổi, AI/network thật, scheduler và báo thức chưa nằm trong phạm vi foundation. CI GitHub được thêm vào repository; kết quả local không đồng nghĩa workflow remote đã chạy pass.

Ảnh concept đã giữ trong docs/mimo-expressions-v1; hình trên app là vector phác thảo, còn cần chuẩn hóa trong F1.
