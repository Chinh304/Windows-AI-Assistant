# MIMO — Đặc tả nền tảng

Ngày: 06/12/2026. MIMO là trợ lý Windows có khuôn mặt viền kem/mắt vàng, hội thoại tiếng Việt và công cụ cá nhân.

## Quyết định triển khai

C# WPF, .NET 10, MVVM; SQLite local; Ollama và Gemini là adapter bổ sung qua hợp đồng chung. Cloud không được bật mặc định. Xem [kiến trúc hybrid](architecture/hybrid.md).

## Hiện đã có trong foundation

- Solution 4 project ứng dụng và 2 project test.
- Avatar vector phác thảo, chọn 32 pose theo catalog, nháy mắt và giảm chuyển động.
- UI thử chính sách định tuyến với loại yêu cầu do người dùng chọn, provider availability mô phỏng.
- Tạo/xem ghi chú SQLite, giữ dữ liệu khi mở lại.
- Cấu hình mẫu, CI, script verify/run/publish và quy trình worktree.

## Chưa triển khai

Chat/model thật, phân loại ngôn ngữ tự nhiên, API key storage, hồ sơ/thói quen, cache persistence, tool launcher, scheduler/báo thức, mascot nổi, tray, hotkey, voice và installer. UI foundation là cửa sổ studio, không phải bản MVP dùng hằng ngày.

## Phạm vi và tiêu chí

Xem [roadmap](planning/roadmap.md) và [backlog](planning/backlog.md). Giữ ảnh concept làm tham khảo; vector hiện tại chưa có độ hoàn thiện như hình AI.

Kế hoạch hiện hành v3 bao gồm toàn bộ 22 nhóm yêu cầu trong [ma trận yêu cầu](planning/requirements.md), chia V1 văn bản và V2 giọng nói. Persona/style theo người, tự học bằng bộ nhớ/phản hồi, ưu tiên lưu trữ và điểm nhấn văn bản/prosody là các yêu cầu đã ghi nhận nhưng chưa có runtime.
