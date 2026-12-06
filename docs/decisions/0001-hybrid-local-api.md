# ADR 0001 — Hybrid với dịch vụ local làm nền

Ngày: 06/12/2026 · Trạng thái: chọn để xây foundation.

## Bối cảnh

MIMO cần vừa phản hồi công việc cá nhân nhanh/offline, vừa có phân tích khó. Máy phát triển 32 GB RAM, GPU 6 GB VRAM. Chọn chỉ cloud làm tăng phụ thuộc mạng; chọn chỉ local giới hạn model và tải tài nguyên.

## Quyết định

C# WPF/.NET 10, SQLite; services local làm lưu trữ/thực thi. Model local và Gemini qua interface chung. Router dùng loại yêu cầu, khả năng, quyền dữ liệu và nguồn mới; không dùng quy tắc “chưa có trong database thì gọi API”.

Cache được kiểm tra nguồn/ngữ cảnh/hạn. Ghi nhớ không cập nhật trọng số. Chưa train model trong MVP. Không tự chuyển yêu cầu private sang cloud.

## Hệ quả

Có thêm chi phí phát triển classifier, health, routing và hai parser provider. Đổi lại tools và bộ nhớ không gắn chặt model. Foundation cung cấp policy và hợp đồng; adapter/classifier thực nằm đợt sau. Các default model là ứng viên, cần benchmark.
