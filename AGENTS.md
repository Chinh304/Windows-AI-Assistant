# Workspace Collaboration Guide — MIMO

## Workspace và Git

- Repository chính: `D:\CODE\WORK\Windows\Assistant`; nhánh `main` chỉ nhận code đã build/test pass.
- Không phát triển tính năng trực tiếp trên main. Mỗi đợt dùng worktree trong `.worktrees/<ten-task>`, nhánh mặc định `codex/<ten-task>`.
- Nêu mục tiêu và Definition of Done của đợt trong `docs/planning/backlog.md`.
- Commit gọn trong nhánh feature; chạy `scripts/verify.ps1` trước merge. Merge `--no-ff` hoặc squash theo yêu cầu; chỉ bỏ worktree khi sạch, đã tích hợp và không cần tiếp tục.
- Không reset, force-push hoặc xóa worktree/nhánh có thay đổi chưa xử lý. Kiểm tra đường dẫn tuyệt đối trước thao tác di chuyển/xóa đệ quy.

## Cấu trúc và nguồn sự thật

- `src/Mimo.App`: WPF/MVVM; `Mimo.Core`: dữ liệu; `Mimo.Application`: use case, policy; `Mimo.Infrastructure`: I/O và adapter.
- Core/Application không tham chiếu WPF. Adapter AI không trực tiếp chạy tool.
- `docs/planning/roadmap.md`: kế hoạch hiện hành; `backlog.md`: trạng thái từng đợt.
- `assets/mimo/expressions.json`: danh mục runtime, đồng bộ với `docs/mimo-expressions-v1/expressions.json`.
- Dữ liệu chạy mặc định ở `%LOCALAPPDATA%\MimoAssistant`; dùng `MIMO_DATA_DIR` để tách phiên thử.

## Quy tắc hybrid

- Tách dịch vụ local, model local và API. Nhắc việc/ghi chú phải dùng được không có model.
- Không dùng cache cho kết quả tác vụ hoặc thông tin hiện thời. Kiểm tra user, phiên bản ngữ cảnh, hạn và trạng thái duyệt khi dùng cache.
- Chuyển cloud phải có cấu hình cho phép; không âm thầm đưa dữ liệu riêng tư ra ngoài. Model tự khai mức tự tin không đủ để cấp quyền.
- Tool call phải hoàn chỉnh, validate và chống lặp theo ID trước khi thực thi. Biểu cảm thành công/lỗi lấy từ kết quả thật.
- Ghi rõ phần đang mô phỏng hoặc chưa triển khai; không làm UI báo model/tác vụ đã chạy khi chưa có.

## Kiểm tra và dữ liệu

- `scripts/verify.ps1`: restore locked, Release build, test; kiểm tra UI nếu thay giao diện.
- Tests tập trung routing, cache, quyền, persistence, thời gian/recovery và parser; không thêm test lặp implementation.
- Không commit API key, .env thật, SQLite người dùng, log, model weights, video Data/ hoặc output build.
- Chỉ stage file thuộc task; giữ tài liệu nguồn và các thay đổi của người dùng.
