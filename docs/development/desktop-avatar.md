# F1 — Desktop và avatar MIMO

Cập nhật 07/12/2026. Phạm vi: WIN-01/02/03, AVA-02 trong [backlog](../planning/backlog.md). Không cần model, API key hoặc kết nối mạng.

## Sử dụng

| Thao tác | Kết quả |
|---|---|
| Khởi động | Hiện mascot nếu lần trước chưa chọn ẩn; không tự mở bảng/lấy focus |
| Nhấp mascot / Ctrl+Alt+M | Mở hoặc ẩn bảng điều khiển |
| Kéo mascot | Di chuyển, giới hạn theo vùng làm việc khi thả, lưu vị trí |
| Chuột phải mascot | Mở bảng, tùy chỉnh, đưa về màn hình chính, ẩn hoặc thoát |
| Biểu tượng MIMO trong tray | Nhấp trái mở bảng; chuột phải có đủ thao tác phục hồi và 32 pose |
| Tùy chỉnh MIMO | Kích thước 96–256 DIP, luôn nổi, giảm chuyển động, phím tắt |
| Đóng bảng / Esc / Ẩn bảng | Chỉ ẩn bảng; mascot và tray tiếp tục chạy |
| Thoát MIMO | Lưu cấu hình, hủy phím tắt, dọn tray và dừng tiến trình |
| Chạy lại / `--panel` | Chạy lại cùng profile mở bảng cũ; `--panel` mở bảng ngay ở lần đầu |

Phím tắt hỗ trợ Ctrl/Alt/Shift và một chữ A–Z. Nếu tổ hợp mới bị trùng, dialog giữ nguyên để chọn lại; đăng ký cũ vẫn hoạt động. Nếu tổ hợp đã lưu bị ứng dụng khác chiếm khi khởi động, có thông báo và vẫn mở được từ tray hoặc chạy lại exe.

Cấu hình lưu ở `%LOCALAPPDATA%\MimoAssistant\desktop.json`, ghi chú ở `mimo.db`. Biến `MIMO_DATA_DIR` tách profile phát triển. File JSON hỏng được giữ nguyên khi đọc; lần ghi tiếp theo sao lưu thành `desktop.json.invalid-<id>.bak` trước khi thay thế. Lỗi ghi được báo qua tray, thay đổi còn hiệu lực trong phiên. Mỗi đường dẫn profile chuẩn hóa có một tiến trình; các profile riêng có thể chạy đồng thời nhưng cần phím tắt khác nhau.

## Thiết kế để phát triển tiếp

- Core: `DesktopSettings`, `PixelRect`, hotkey gesture và các kiểu pose/activity.
- Application: `PlacementPolicy` chỉ xử lý hình học; `AvatarPoses` ánh xạ mood/activity vào key catalog. Không phụ thuộc WPF.
- Infrastructure: `DesktopSettingsStore` ghi file tạm rồi thay file, bảo toàn cấu hình hỏng trước phục hồi.
- App/Desktop: `DesktopCoordinator` quản lý vòng đời; `MascotWindow` nhận kéo/nhấp; `MonitorLayout` đổi DIP/pixel; hotkey, tray và IPC nằm ở adapter Windows.
- App/Avatar: hình vẽ frozen/cached, transition 240 ms với smoothstep; blink khoảng 2,8–4,8 giây. `CompositionTarget.Rendering` chỉ đăng ký trong transition/blink; ngừng timer khi ẩn/thu nhỏ hoặc giảm chuyển động. Pose nghỉ mắt khép không bị ép nháy thêm.

Tọa độ lưu là **pixel vật lý**, kích thước là **DIP**. Native `SetWindowPos` dùng cờ không kích hoạt, mascot có `ShowActivated=false` và `WS_EX_NOACTIVATE`. Window region bo góc cắt phần ngoài hình, không dựa vào alpha trong suốt để giả định click-through. Handle region chuyển cho Windows khi `SetWindowRgn` thành công; khi thất bại app giải phóng handle.

Khi nhận DPI/display/work-area change, coordinator gộp sự kiện 250 ms, tìm màn hình hiện có, tính kích thước theo scale và đưa cửa sổ vào vùng làm việc. Có lệnh reset về góc dưới phải màn hình chính. Panel được đặt gần mascot và giới hạn theo vùng làm việc.

Activity thực có ưu tiên cao hơn mood, blink là lớp riêng. Hiện mở panel dùng `Attentive`, ẩn panel về `Idle`; chọn biểu cảm là preview. Pose speaking/success/error trong danh mục có thể thử nhưng chưa chứng minh có TTS/tool chạy. Đợt AI/voice sau phải nối activity vào sự kiện thực, không chọn theo nội dung model tự khai.

IPC dùng named pipe chỉ cho cùng tài khoản Windows và mutex theo profile. Pipe được tạo đồng bộ trước khi nhận client, giữ cùng instance qua nhiều kết nối và disconnect trước khi báo UI; tránh race lúc thread pool khởi động lạnh hoặc mở liên tiếp. Kênh hoạt động cả khi mascot/panel bị ẩn, không phụ thuộc broadcast đến cửa sổ tiện ích. Khi dialog tùy chỉnh đang mở, yêu cầu mở bảng/hotkey đưa dialog lên thay vì ẩn cửa sổ cha đang modal.

## Kiểm chứng tại máy phát triển

`scripts/verify.ps1` chạy locked restore, Release build không warning và **60 tests**: Application 38, Infrastructure 15, App 7. `scripts/publish.ps1` tạo bản self-contained win-x64; kiểm tra locked restore lại sau publish để tránh runtime pack làm lệch lockfile.

| Phần | Bằng chứng |
|---|---|
| 32 biểu cảm | Key khớp catalog; pose riêng; WPF render cả 32 có pixel khác nhau tại 96 DIP/96 DPI, 160 DIP/144 DPI và 256 DIP/192 DPI |
| Vị trí/DPI | Test hình học cho 100/150/200%, gốc tọa độ âm, màn hình đã rút, vị trí sai và panel lớn hơn vùng làm việc |
| Cửa sổ native | Tạo/show/resize mascot 96 và 256 DIP, đo pixel thực; region chứa tâm và loại góc; xác nhận no-activate/taskbar flags |
| Phím tắt | Parser; đăng ký native bị trùng vẫn giữ tổ hợp cũ; dispose giải phóng đăng ký |
| Lưu cấu hình | Reopen toàn bộ trường, chuẩn hóa input, sao lưu file hỏng và lỗi đích ghi |
| IPC | 25 lượt báo hiệu, mở lại kênh sau dispose, bỏ byte sai và nhận client kế tiếp; UI chạy exe lần hai khôi phục bảng đang ẩn, chỉ một tiến trình |
| UI thật | Bảng/dialog trên Windows 125%; đổi size 160→168 DIP, reduced motion, hotkey Ctrl+Shift+Z; phím mới ẩn bảng; nạp lại giữ cấu hình; bố cục notes; hotkey khi dialog mở giữ dialog; bản portable mở và thoát qua nút Thoát MIMO, tiến trình dừng |

Giới hạn: máy hiện tại chỉ có một màn hình để kiểm tra trực tiếp. Hot-plug/mixed-DPI trên nhiều màn hình vật lý, kéo chuột thực ngoài biên, click xuyên xuống ứng dụng bên dưới, thao tác menu tray, phiên dài và máy sạch vẫn cần kiểm chứng bổ sung trước release F8. Test native về region/placement không thay thế các tình huống thiết bị này. Bản đóng gói là thư mục portable, chưa có installer, update hay code signing.

## Tài liệu API Windows

- [RegisterHotKey](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-registerhotkey)
- [SetWindowRgn và quyền sở hữu region](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwindowrgn)
- [WM_DPICHANGED](https://learn.microsoft.com/en-us/windows/win32/hidpi/wm-dpichanged)
- [WPF ShowActivated](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window.showactivated)
- [WFO0003](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/compiler-messages/wfo0003): chỉ tắt rule này cho App vì WPF sở hữu startup/DPI qua manifest; WinForms dùng cho NotifyIcon/Screen.
