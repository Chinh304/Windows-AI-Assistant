> Lưu trữ: thay bằng [ke hoach tong v3](../planning/roadmap.md).

# MIMO — Roadmap hybrid v2

Ngày: 06/12/2026 · Nguồn sự thật cho các đợt phát triển tiếp theo.

## 1. Mục tiêu

Xây trợ lý Windows có cá tính MIMO, trò chuyện tiếng Việt, ghi nhớ người dùng có kiểm soát, ghi chú, nhắc việc, báo thức và hỗ trợ tác vụ nhỏ. Ưu tiên chức năng local đáng tin cậy; dùng AI khi cần hiểu ngôn ngữ hoặc phân tích.

Foundation lần này tạo cấu trúc phát triển và các lát cắt kiểm chứng được. Không xem việc có file/interface là chức năng đã hoàn thành.

## 2. Phân công xử lý

| Công việc | Chủ trì | AI hỗ trợ | Nghiệm thu |
|---|---|---|---|
| Hồ sơ, tên, sở thích | SQLite + use case local | Local đề xuất trích xuất | Có nguồn, xem/sửa/quên được |
| Thói quen | Thống kê sự kiện đã cho phép | Local diễn giải xu hướng | Phân biệt suy đoán với xác nhận |
| Ghi chú | Local storage/search | Local đặt tên/tóm tắt ngắn | Không cần model để tạo/xem |
| Lịch/nhắc việc/báo thức | Scheduler local | Local hiểu thời gian | Lưu trước báo thành công, phục hồi sau restart |
| Thông báo đến hạn | Notification service local | Không cần | Chạy khi AI đang tắt |
| Câu hỏi đơn giản | AI local | API nếu chính sách cho phép và local không sẵn sàng | Chấm tiếng Việt và độ trễ |
| Câu quen, thông tin ổn định | Cache hợp lệ | Local diễn đạt tùy nhu cầu | User/context/TTL/duyệt đúng |
| Phân tích khó, nội dung dài | API | Local phân loại ban đầu | Không gửi tràn bộ nhớ cá nhân |
| Tin tức/giá/thời tiết | Nguồn dữ liệu mới + provider | API tổng hợp | Có nguồn/thời điểm; không replay cache cũ |
| Mở app/thư mục | Tool executor local | Một trong hai model đề xuất | Allowlist, validation, chống gọi lặp |
| Biểu cảm và animation | Renderer/state machine | Model gợi ý mood hợp lệ | Success/error theo trạng thái thật |

## 3. Phạm vi MVP và mặc định

- Windows 11 x64, C# WPF/.NET 10, một process UI và runtime Ollama tùy chọn.
- Local model thử Qwen3.5-2B với context ngắn; chọn bằng benchmark trên máy đích, không khóa cứng theo tên model.
- Gemini API là adapter cloud đầu tiên; model ID cấu hình theo quyền tài khoản tại thời điểm tích hợp.
- Có ba chế độ vận hành: không AI (dịch vụ local), local-only, hybrid có cloud được cho phép.
- Không fine-tune để nhớ tên/lịch; dùng database. Chỉ mở training khi baseline đã có dữ liệu lỗi.
- Chưa có dịch vụ tự đánh thức máy hoặc báo khi app đã thoát. MVP giữ lịch quá hạn để thông báo khi hoạt động trở lại.
- Voice, lịch lặp nâng cao, điều khiển OS rộng, chia sẻ nhiều máy và marketplace plugin nằm sau MVP.

## 4. Kế hoạch theo đợt

Ước lượng còn lại sau foundation: 22–34 ngày công cho một người có kinh nghiệm, cộng 20–30% dự phòng. Khoảng 6–9 tuần làm việc; không phải cam kết ngày phát hành. Khối lượng lớn hơn plan v1 do thêm local provider, bộ nhớ và routing hybrid.

| Đợt | Ngày công | Đầu ra | Điều kiện qua mốc |
|---|---:|---|---|
| F0 — Foundation | Đã có bản khung | Solution, policy router, notes persistence, studio, CI/scripts/docs | Build/test và UI smoke check |
| F1 — Desktop/Avatar | 3–4 | Mascot nổi, tray, hotkey, DPI, vị trí, animation chuẩn | Không chiếm focus; kéo/ẩn/gọi lại và đa màn hình đúng |
| F2 — Local data | 3–4 | Notes edit/search, memory facts, nguồn và trạng thái xác nhận | Sửa/quên được, migration và isolation qua test |
| F3 — Reminders/Focus | 4–6 | Nhắc một lần, snooze/dismiss, thông báo, focus, recovery | AI tắt vẫn chạy; crash/sleep/restart không mất lịch |
| F4 — Local AI | 3–5 | Ollama streaming, cancel, context, classifier và tool proposal | Chạy benchmark, không bịa provider đã sẵn sàng |
| F5 — Cloud/Hybrid | 3–5 | Gemini streaming, cấp phép cloud, fallback có điều kiện, cache | Không rò private data, cache không sai user/context/TTL |
| F6 — Shared execution | 3–5 | Tool calling thật, allowlist, idempotency, hội thoại nhiều lượt | Hai provider dùng chung executor; không replay tác vụ |
| F7 — Release | 3–5 | Onboarding, key storage, accessibility, telemetry local tối thiểu, đóng gói | Release build/test, phiên dài và máy sạch pass |

Tổng cột ngày: 22–34. F2/F3 không phụ thuộc model. F4/F5 dùng fixture để phát triển trước khi có key/model. Không cần chạy cả local và API cho mọi tin nhắn.

## 5. Các mốc xem sản phẩm

1. Sau F1: duyệt chuyển động, tỷ lệ khuôn mặt, kích thước, viền và mức glow.
2. Sau F3: bản công cụ local dùng được mỗi ngày, chưa cần AI.
3. Sau F4: hội thoại local và lệnh ngôn ngữ đơn giản trên máy hiện tại.
4. Sau F5/F6: hybrid thực, kiểm tra câu đơn giản/khó/dữ liệu mới/riêng tư.
5. Sau F7: bản MVP đóng gói, có hướng dẫn và giới hạn rõ.

## 6. Bộ nhớ và cache

Bộ nhớ cá nhân, thói quen suy ra, ghi chú và cache là bốn loại dữ liệu. Có provenance, thời điểm cập nhật và cơ chế xóa riêng. Chỉ ghi nhớ lâu dài những thông tin phù hợp; không tự đưa mọi output API vào hồ sơ hoặc tập train.

Cache theo ngữ cảnh, không chỉ so chuỗi câu hỏi. Điều kiện tối thiểu: user ID, context/version, trạng thái duyệt, hạn còn hiệu lực. Dữ liệu thay đổi làm invalidation. Dùng search/FTS trước; embeddings sau khi có nhu cầu và phép đo.

Không cache kết quả “đã mở ứng dụng”, “đã tạo lịch”, lỗi tool hoặc câu trả lời thời tiết cũ để dùng cho yêu cầu mới. Câu lần đầu nhưng đơn giản có thể ở local; câu lặp nhưng đòi thông tin mới cần refresh.

Yêu cầu bổ sung: thông tin dùng hữu ích nhiều hơn có mức ưu tiên cao hơn; thông tin ít giá trị suy giảm, nén hoặc lưu trữ. Dùng đặc tả [ưu tiên bộ nhớ](../architecture/memory-priority.md) cho MEM-03; đây chưa phải chức năng đã chạy trong foundation.

## 7. Scheduler và thông báo

Lưu thời gian UTC cùng timezone hiển thị. Khoảng thời gian tương đối được tính tại lúc người dùng yêu cầu. “Chiều mai” phải làm rõ giờ trước tạo lịch.

Reminders/occurrences có ID ổn định và delivery state. Ghi DB trước khi xác nhận. Khi wake/restart, đọc các occurrence quá hạn, gộp thông báo, xử lý crash giữa ghi DB và hiển thị. Không hứa exactly-once giữa database và OS notification; không tạo hai mục cho cùng occurrence. Snooze tạo occurrence mới. Dismiss không xóa vĩnh viễn.

MVP không có background service khi app thoát. Nếu người dùng cần báo thức đánh thức máy, thêm thiết kế Windows Task Scheduler/wake-timer và kiểm thử thiết bị trước khi cam kết.

## Điểm nhấn trong giao tiếp

Văn bản cần giữ CAPS, định dạng, quote và nghĩa phủ định; voice cần nhận cả đoạn nhấn mạnh lẫn đoạn đột nhiên nhẹ hơn so với baseline của người nói trong phiên. Hợp nhất với nội dung trước khi đổi cách trả lời hoặc biểu cảm; không đồng nhất âm lượng với cảm xúc hay độ đúng. Xem [đặc tả](../architecture/conversation-signals.md). SIGNAL-TEXT-01 ở F4; SIGNAL-VOICE-01 phụ thuộc voice sau MVP, thời lượng bổ sung sẽ ước lượng sau prototype.

## 8. Kiến trúc mở rộng

App → Application → Core; Infrastructure hiện thực interface Application. Tách classifier, policy router, provider, tool executor, storage và notification. Model không trực tiếp chạy shell hoặc quyết định quyền.

Mỗi lượt có turn ID; tool call có call ID, chỉ thực thi sau khi nhận đủ JSON và validation. Kiểm tra idempotency; khi crash launch chưa rõ kết quả, đánh dấu unknown và không tự launch lại. Lỗi/cancel/provider unavailable có trạng thái UI rõ ràng.

Cloud request chỉ mang các đoạn ngữ cảnh cần thiết. Cache private không được chia sẻ chéo người dùng. FreshInformation cần công cụ/nguồn mới; route tới API chưa có nghĩa đã tra web.

## 9. Kiểm thử và tài nguyên

- Tự động: policy/cache/private boundary, provider stream parser, tool validation, persistence/migration, clock/scheduler recovery và replay prevention.
- Thủ công: DPI 100/125/150/200%, một/hai màn hình, rút màn hình, hotkey conflict, sleep/restart, offline/quota/invalid key.
- Phiên dùng dài tối thiểu 2 giờ, kiểm tra CPU idle, memory growth và animation tick khi ẩn.
- Đo tách UI và model runtime. Mục tiêu thử: UI panel mở dưới 200 ms khi app đã chạy, không block UI khi stream; RAM UI mục tiêu dưới 150 MB khi mascot thu gọn, cần đo lại sau F1.
- Local model có thể dùng hàng GB RAM/VRAM ngoài ngân sách UI. Máy hiện tại 32 GB RAM/6 GB VRAM phải đo cùng workload thực.
- Không hứa SLA token đầu trước benchmark. Theo dõi cold/warm load, token đầu, token/giây và lượng context.

## 10. Quy trình Git/GitHub và Definition of Done

Mỗi đợt dùng worktree và nhánh codex riêng. Main chỉ nhận bản build/test pass. Commit gọn, merge --no-ff và push origin sau verify; giữ worktree khi còn phục vụ đợt tiếp theo. Xem [quy trình](../development/worktrees.md).

Đợt được đánh dấu hoàn thành khi có hành vi thật, test phù hợp pass, UI đã xem nếu thay đổi, tài liệu trạng thái cập nhật và không chứa key/dữ liệu riêng. Interface/provider mẫu không được đánh dấu thành tích hợp thật.

## 11. Training sau MVP

Đánh giá model có sẵn + prompt trước. Tạo benchmark độc lập; dataset pilot 300–500 hội thoại được duyệt trước khi mở rộng. Phân biệt lỗi model với lỗi dữ liệu/tool. Dữ liệu riêng không commit hoặc tự upload.

Xem [hướng dẫn model](../mimo-ai-model-guide.md). Thiết kế hybrid không phụ thuộc fine-tuning.
