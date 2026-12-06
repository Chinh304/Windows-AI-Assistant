# MIMO — Đặc tả nền tảng

Ngày cập nhật: 07/12/2026. MIMO hướng đến trợ lý Windows có khuôn mặt viền kem/mắt vàng, hội thoại tiếng Việt và công cụ cá nhân.

## Quyết định triển khai

C# WPF, .NET 10, MVVM; SQLite local; Ollama và Gemini là adapter bổ sung qua hợp đồng chung. Cloud không được bật mặc định. Xem [kiến trúc hybrid](architecture/hybrid.md).

## Hiện đã có sau F1

- Solution 4 project ứng dụng và 3 project test.
- Mascot trong suốt, kéo/nhấp, vùng góc ngoài hình không chặn click, tray và phím tắt cấu hình được.
- Vị trí theo pixel vật lý, kích thước DIP, vùng làm việc/DPI và khôi phục khi màn hình không còn.
- 32 pose vector riêng theo catalog, easing/crossfade, mood/activity/blink độc lập; ngừng animation khi ẩn/thu nhỏ.
- Cấu hình desktop lưu bền vững, sao lưu file hỏng trước phục hồi; một tiến trình cho mỗi profile và mở lại qua IPC local.
- UI thử chính sách định tuyến với loại yêu cầu do người dùng chọn, provider availability mô phỏng.
- Tạo/xem ghi chú SQLite, giữ dữ liệu khi mở lại.
- Cấu hình mẫu, CI, script verify/run/publish và quy trình worktree.

## Chưa triển khai

Chat/model thật, phân loại ngôn ngữ tự nhiên, API key storage, hồ sơ/thói quen, cache persistence, tool launcher, scheduler/báo thức, voice và installer. Bảng điều khiển còn là UI phát triển, chưa phải MVP hội thoại hằng ngày. Xem [biên bản F1](development/desktop-avatar.md) để phân biệt kiểm thử tự động, UI thật và phần còn cần máy/thiết bị khác.

## Phạm vi và tiêu chí

Xem [roadmap](planning/roadmap.md) và [backlog](planning/backlog.md). Giữ ảnh concept làm tham khảo; vector hiện tại chưa có độ hoàn thiện như hình AI.

Kế hoạch hiện hành v3 bao gồm toàn bộ 22 nhóm yêu cầu trong [ma trận yêu cầu](planning/requirements.md), chia V1 văn bản và V2 giọng nói. Persona/style theo người, tự học bằng bộ nhớ/phản hồi, ưu tiên lưu trữ và điểm nhấn văn bản/prosody là các yêu cầu đã ghi nhận nhưng chưa có runtime.
