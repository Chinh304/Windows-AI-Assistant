# Kiến trúc MIMO hybrid

Phạm vi và thứ tự triển khai hiện hành lấy từ [kế hoạch tổng v3](../planning/roadmap.md). [Cá tính và tự học](personality-and-learning.md) định nghĩa cách dùng memory, feedback và style; các phần này chưa được triển khai chỉ vì có tài liệu.

## Thành phần

```mermaid
flowchart TD
    UI[WPF / Mascot / Chat] --> APP[Application use cases]
    APP --> LOCAL[Notes / Memory / Scheduler]
    APP --> CLASSIFY[Intent classifier]
    CLASSIFY --> POLICY[Hybrid policy router]
    POLICY --> CACHE[Validated cache]
    POLICY --> OLLAMA[Local AI adapter]
    POLICY --> GEMINI[Cloud AI adapter]
    OLLAMA --> TOOL[Shared tool validation / executor]
    GEMINI --> TOOL
    LOCAL --> DB[(SQLite)]
    TOOL --> DB
    APP --> FACE[Expression controller]
```

Classifier và policy là hai bước khác nhau. Foundation có policy router, UI cung cấp classification giả lập; chưa có model classifier hay adapter HTTP. Notes là dữ liệu local thật.

## Quy tắc route hiện thực ở foundation

1. Thiếu thông tin bắt buộc → NeedsClarification.
2. PersonalMemory/LocalAction → LocalService, luôn đọc/trực tiếp xử lý trạng thái hiện tại.
3. StableKnowledge có cache verified, đúng user/context, chưa hết hạn và có text → CachedAnswer.
4. ComplexReasoning/FreshInformation → CloudModel nếu policy và availability cho phép; fresh yêu cầu nguồn mới.
5. Yêu cầu đơn giản khác → LocalModel khi sẵn sàng, nếu không chỉ fallback cloud được phép.
6. Không có route hợp lệ → Unavailable. Không tự train hoặc gửi cloud khi bị chặn.

Availability là dữ liệu từ adapter health trong tương lai; UI hiện dùng giá trị mô phỏng. IsSensitive cũng là nhãn do caller cung cấp; cần classifier/data-projection thực trước khi dùng cho dữ liệu thật. Đây không phải bộ lọc PII hoàn chỉnh.

## Hợp đồng và kiểm soát

- IAssistantProvider phát TextDelta, ToolCallCompleted, Completed; có turn ID và cancellation token.
- Adapter không chạy tool. Executor validate tên/schema/allowlist/arguments và chống lặp theo call ID.
- Tool đọc/ghi dữ liệu cá nhân chạy local. Provider chỉ được nhận bản chiếu ngữ cảnh tối thiểu được phép.
- Cache khóa theo nội dung đã chuẩn hóa + user + context version. Router chưa làm semantic matching hoặc persistence cache.
- Success/error/offline của nhân vật lấy từ trạng thái thực. Mood model chỉ là gợi ý từ allowlist.

## Dữ liệu và migration

Foundation: Notes table và PRAGMA user_version=1. Không mở database của schema mới hơn bằng code cũ. SQL dùng parameters. Dữ liệu mặc định ở %LOCALAPPDATA%/MimoAssistant; MIMO_DATA_DIR tách phiên thử.

Bổ sung bằng migration có test: Conversations, Messages, MemoryFacts, HabitSuggestions, Reminders, ReminderOccurrences, FocusSessions, AllowedTargets, ToolExecutions và AnswerCache. Không tạo bảng rỗng rồi tuyên bố tính năng đã hoàn thành.

Private memory, thói quen suy đoán, ghi chú và cache không dùng chung một trường text vô cấu trúc. Mỗi loại có provenance, ngày cập nhật và cơ chế sửa/quên. Chưa có mã hóa toàn SQLite; API key protection sẽ làm ở F5/F7.

## Ưu tiên và vòng đời bộ nhớ

[Đặc tả ưu tiên bộ nhớ](memory-priority.md): tăng ưu tiên theo mức sử dụng hữu ích, giảm dần các mục ít giá trị; ghim, hoạt động, ít dùng và lưu trữ. Không xóa lịch hẹn/ghi chú bằng điểm hội thoại, không dùng tần suất thay kiểm tra đúng/sai. Chức năng chưa triển khai.

## Runtime và phát hành

WPF là process UI. Ollama là runtime inference riêng, không train trong UI. Foundation không khởi động Ollama hoặc yêu cầu mạng; config ví dụ chỉ là scaffold.

Lập lịch, báo thức và thông báo không cần model chạy. MVP báo khi app đang hoạt động, phục hồi khi mở lại; wake máy/running service ngoài app là hạng mục thiết kế riêng.
