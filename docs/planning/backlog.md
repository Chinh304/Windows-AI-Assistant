# Backlog MIMO hybrid

Trạng thái: `done` = đã có hành vi kiểm chứng; `next` = đợt tiếp theo; `planned` = chưa triển khai.

| ID | Đợt | Trạng thái | Việc và Definition of Done |
|---|---|---|---|
| SET-01 | F0 | done | Solution .NET 10, references, locked restore, build/test scripts |
| ROUTE-01 | F0 | done | Policy theo loại yêu cầu, private boundary, provider availability, cache validity |
| NOTE-01 | F0 | done | Tạo/xem ghi chú SQLite và persistence qua reopen |
| AVA-00 | F0 | done | Catalog 32 pose, vector sketches, nháy mắt/giảm chuyển động trong studio |
| DOC-01 | F0 | done | Roadmap, architecture, setup, GitHub CI và quy trình worktree |
| WIN-01 | F1 | next | Mascot cửa sổ trong suốt, kéo thả; ngoài nhân vật không chặn click |
| WIN-02 | F1 | next | Tray, hotkey configurable, panel không tự cướp focus |
| WIN-03 | F1 | next | Lưu vị trí, DPI và màn hình; rút màn hình không mất widget |
| AVA-02 | F1 | next | Chuẩn hóa 32 pose và easing; lớp activity/mood/blink độc lập |
| NOTE-02 | F2 | planned | Sửa/tìm/xóa ghi chú có kiểm tra và không mất dữ liệu |
| MEM-01 | F2 | planned | Memory facts có nguồn, xác nhận và sửa/quên |
| MEM-02 | F2 | planned | Thống kê thói quen opt-in; chỉ gợi ý, không tự lập lịch |
| MEM-03 | F2 | planned | Xếp hạng theo sử dụng hữu ích/độ gần đây/phản hồi; ghim, nén, lưu trữ và phục hồi; xem đặc tả memory-priority |
| REM-01 | F3 | planned | Tạo/xem/snooze/dismiss lời nhắc một lần qua UI |
| REM-02 | F3 | planned | Scheduler không phụ thuộc AI, notification bền vững và recovery |
| FOCUS-01 | F3 | planned | Bộ đếm có phục hồi mốc kết thúc |
| AI-LOCAL-01 | F4 | planned | Ollama adapter thực, streaming/cancel/timeout/context |
| INTENT-01 | F4 | planned | Classifier có schema; thiếu dữ liệu hỏi lại; benchmark và fallback |
| CHAT-01 | F4 | planned | Hội thoại nhiều lượt, lưu partial/cancel/error |
| SIGNAL-TEXT-01 | F4 | planned | Giữ và diễn giải span nhấn mạnh, CAPS, định dạng, quote, phủ định; xem conversation-signals |
| AI-CLOUD-01 | F5 | planned | Gemini adapter thực, quota/key errors, cloud policy và privacy |
| CACHE-01 | F5 | planned | Cache persistence, expiry, invalidation và provenance |
| TOOL-01 | F6 | planned | Executor dùng chung, allowlist, validation và idempotency |
| TOOL-02 | F6 | planned | Ghép app/folder/reminder/note tools với cả hai provider |
| REL-01 | F7 | planned | Onboarding, key protection, accessibility, publish/máy sạch |
| VOICE-01 | Sau MVP | planned | Push-to-talk, STT/TTS, chỉ báo mic thật và hủy phát |
| SIGNAL-VOICE-01 | Sau MVP | planned | Phân tích thay đổi giọng theo baseline phiên, căn timestamp và hợp nhất với nội dung; phụ thuộc VOICE-01 |

## Task đang bàn giao

Foundation: codex/mimo-hybrid-foundation. Mục tiêu: repository và app khung đủ để phát triển tiếp; không tải model hoặc tạo API key. Tiếp theo nên tạo `codex/mimo-desktop-avatar` cho F1 sau khi foundation đã tích hợp.
