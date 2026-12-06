# Backlog MIMO — kế hoạch tổng v3

Nguồn phạm vi: [kế hoạch tổng](roadmap.md); đối chiếu [yêu cầu](requirements.md).
done = hành vi/tài liệu đã có và được kiểm chứng; next = đợt kế tiếp; planned = chưa triển khai; experimental = chỉ mở khi vượt gate.
Các ID cũ được giữ; một số đợt đã đổi theo phạm vi v3.

| ID | Đợt | Trạng thái | Đầu ra và Definition of Done |
|---|---|---|---|
| SET-01 | F0 | done | Solution .NET 10, project boundaries, locked restore, scripts |
| ROUTE-01 | F0 | done | Policy đã test; không đồng nghĩa classifier/provider thật |
| NOTE-01 | F0 | done | Tạo/xem ghi chú SQLite, reopen giữ nội dung |
| AVA-00 | F0 | done | Catalog 32 pose và vector sketch/blink/reduced motion trong studio |
| DOC-01 | F0 | done | CI, setup, tài liệu foundation và workflow Git |
| DOC-02 | F0 | done | Tổng hợp v3, ma trận yêu cầu, scope và ước lượng thống nhất |
| DOC-03 | F1 | done | Hướng dẫn người dùng giao tiếp với MIMO; tách thao tác F1 và mẫu hội thoại chưa triển khai, link đúng, đối chiếu UI/roadmap và verify pass; nhánh codex/mimo-conversation-guide |
| WIN-01 | F1 | done | Mascot trong suốt, kéo/nhấp phân biệt, region ngoài hình không chặn click; kiểm chứng native và giới hạn thiết bị ở biên bản F1 |
| WIN-02 | F1 | done | Tray, hotkey đổi được/giữ cũ khi trùng, panel mở chủ động, IPC chạy lại; no-activate flags có test |
| WIN-03 | F1 | done | Lưu vị trí/kích thước; policy DPI/đa màn hình/rút màn hình có test, native resize theo DPI máy hiện tại; chờ matrix phần cứng ở F8 |
| AVA-02 | F1 | done | 32 pose render riêng, easing, activity/mood/blink, ngừng animation khi ẩn/thu nhỏ; giảm chuyển động |
| NOTE-02 | F2 | planned | Notes sửa/tìm/xóa qua UI, version/migration đúng |
| MEM-01 | F2 | planned | Facts/profile có nguồn/xác nhận; xem/sửa/quên và revision |
| MEM-03 | F2 | planned | Useful-use priority, decay, ghim/nén/archive/restore; không tự xóa lịch/notes |
| DATA-02 | F2 | planned | Invalidation dữ liệu dẫn xuất, export/retention và migration fixtures |
| REM-01 | F3 | planned | UI tạo/list/snooze/dismiss lời nhắc một lần, giờ mơ hồ được làm rõ |
| REM-02 | F3 | planned | Scheduler không phụ thuộc AI, notification ID, sleep/restart/crash recovery |
| FOCUS-01 | F3 | planned | Focus lưu mốc kết thúc, pause/stop theo semantics đã chốt và recovery |
| AI-LOCAL-01 | F4 | planned | Ollama adapter thực: stream, cancel, timeout, health, context budget |
| INTENT-01 | F4 | planned | Phân loại schema và thiếu tham số; benchmark ngoài mẫu |
| CHAT-01 | F4 | planned | Hội thoại/history/partial/cancel/error, UI không block |
| SIGNAL-TEXT-01 | F4 | planned | Raw text/span CAPS/format/quote/phủ định; không coi acronym là nhấn |
| MEM-04 | F4 | planned | Trích xuất candidate từ hội thoại, validate nguồn/scope và nối use case bộ nhớ |
| AI-CLOUD-01 | F5 | planned | Gemini stream, key/quota/errors, quyền cloud và health |
| ROUTE-02 | F5 | planned | Ghép route với capability thực, private projection và fallback được phép |
| CACHE-01 | F5 | planned | Cache persistence/TTL/context/user/source/invalidation; không replay tool/fresh info |
| FRESH-01 | F5 | planned | Một nguồn tra cứu hiện thời, metadata thời gian/nguồn và bài test stale data |
| TOOL-01 | F6 | planned | Executor dùng chung: schema, allowlist, idempotency và unknown sau crash |
| TOOL-02 | F6 | planned | App/folder/note/reminder/focus tools qua hội thoại cả hai provider |
| STYLE-01 | F7 | planned | Persona nền + per-user preference + context; scope và conflict rõ |
| STYLE-02 | F7 | planned | Áp dụng độ dài/xưng hô/emoji/giải thích phù hợp và UI sửa/hoàn tác |
| FEEDBACK-01 | F7 | planned | Feedback rõ có source/context, thống kê/shadow eval, không lấy im lặng làm like |
| MEM-02 | F7 | planned | Habit candidate từ sự kiện được phép, giải thích/sửa/tắt; không tự tạo lịch |
| LEARN-01 | F7 | planned | Baseline và bộ test adaptive memory/style; chứng minh không hồi quy hiếm/correction |
| REL-01 | F8 | planned | Onboarding, API key protection, dữ liệu, accessibility và cấu hình phát hành |
| REL-02 | F8 | planned | Hiệu năng/UI dài phiên/máy sạch, publish/upgrade và release notes V1 |
| VOICE-01 | F9 | planned | Push-to-talk, thiết bị, STT/TTS, transcript sửa được, hủy và speaking thật |
| VOICE-02 | F9 | planned | Nối text/voice vào cùng coordinator/memory/tool, không double execute |
| SIGNAL-VOICE-01 | F10 | planned | Baseline phiên, timestamp alignment, nhận tăng/giảm và kiểm soát nhiễu |
| STYLE-VOICE-01 | F10 | planned | Nhịp/sắc thái phản hồi TTS trong khả năng engine, không hỏi mood liên tục |
| REL-VOICE-01 | F11 | planned | Regression tiếng Việt/thiết bị, đóng gói V2 và giới hạn rõ |
| ML-01 | F12 | experimental | Ranking/ML nhỏ vượt heuristic baseline, data đủ và rollback |
| TRAIN-01 | F12 | experimental | Dataset có quyền, recipe LoRA đúng model, export eval và rollback |
| SEARCH-02 | F12 | experimental | Embedding/graph chỉ khi tìm kiếm cơ bản không đủ và đo được lợi ích |
| SCHEDULE-02 | Phase riêng | planned | Lịch lặp, background/wake theo nhu cầu; không thuộc cam kết V1 |

## Đợt hiện tại và tiếp theo

Đợt đã triển khai: codex/mimo-desktop-avatar cho F1. DoD: mascot, kéo/nhấp, region, tray/hotkey, persistence, policy DPI và 32 pose có code/kiểm chứng; verify pass, publish chạy được, tài liệu phản ánh đúng giới hạn. Xem [biên bản desktop/avatar](../development/desktop-avatar.md). Kiểm tra đa màn hình vật lý/phiên dài/máy sạch vẫn thuộc gate release F8.

Tiếp theo: F2, nhánh mới codex/mimo-notes-memory — hoàn thiện notes CRUD/search, hồ sơ/facts có nguồn và xem/sửa/quên. Không tự mở rộng sang training hoặc voice.

Bản ghi lịch sử: F7 Release của roadmap v2 chuyển thành F8 Text release; F7 hiện dành cho style/adaptive learning. Voice sau MVP được chia F9–F11, có ước lượng riêng.
