# MIMO — Kế hoạch tổng thể v3
Ngày cập nhật: 07/12/2026 · Trạng thái: F1 đã triển khai, F2 tiếp theo · Thay thế roadmap hybrid v2.

Tài liệu này hệ thống toàn bộ yêu cầu đã trao đổi. [Backlog](backlog.md) là bảng công việc, [ma trận yêu cầu](requirements.md) dùng để đối chiếu phạm vi. Các thông số và thời lượng chưa đo được ghi là mục tiêu hoặc giả thuyết, không phải khả năng đã đạt.

## 1. Sản phẩm cần tạo

MIMO là người bạn trợ lý trên Windows: một khuôn mặt nhỏ có biểu cảm, trò chuyện tiếng Việt bằng chữ và sau đó bằng giọng nói, hỗ trợ công việc cá nhân, nhớ điều có ích và dần điều chỉnh cách giao tiếp theo người dùng.

MIMO giữ cá tính nền thân thiện, rõ ràng, ấm áp và dí dỏm vừa phải. Cách thể hiện linh hoạt theo người đang trò chuyện và ngữ cảnh; các thao tác và dữ liệu vẫn phải đáng tin cậy.

### Nguyên tắc xuyên suốt

- Dùng được các chức năng cá nhân cơ bản khi mất mạng hoặc chưa có model.
- Mỗi việc đi qua thành phần làm tốt nhất: code local, AI local hoặc API.
- Cá nhân hóa phải xem/sửa/quên được; ưu tiên thông tin hữu ích, còn đúng và có nguồn.
- Chú ý cách thể hiện, kể cả chữ nhấn mạnh và giọng đột ngột nhẹ hơn; không tự kết luận cảm xúc từ một tín hiệu.
- Hiển thị đúng trạng thái: đang nghe, đang xử lý, đang phát tiếng, có lỗi hoặc đã hoàn thành.
- Xây theo các lát cắt dùng được; mỗi tính năng chỉ đánh dấu hoàn thành sau khi có hành vi thật và kiểm chứng.

## 2. Hiện trạng thực tế

Đối chiếu sau F1 Desktop/Avatar; [biên bản F1](../development/desktop-avatar.md) ghi phạm vi kiểm chứng và giới hạn.

| Hạng mục | Đã có | Giới hạn |
|---|---|---|
| Workspace/GitHub | main, worktree, CI, scripts, solution .NET 10 | Chưa là ứng dụng hoàn chỉnh |
| Thiết kế MIMO | Concept được chọn và 32 biểu cảm tham khảo | Bảng PNG không phải rig/sprite sheet sản xuất |
| UI chạy được | Mascot nổi, tray/hotkey, lưu cấu hình, 32 pose riêng, blink/easing và giảm chuyển động; bảng điều khiển WPF | Bảng còn là bản phát triển, chưa có chat thật |
| Điều phối | HybridRouter và tests về cache/quyền/provider availability | Loại yêu cầu và availability còn do demo cung cấp; chưa có classifier/model |
| Ghi chú | Tạo/xem SQLite, dữ liệu còn khi mở lại | Chưa sửa/xóa/tìm kiếm hoặc đồng bộ |
| Chất lượng nền | 59 tests: policy/persistence, render, native region/resize/hotkey và IPC; build/publish local | Mixed-DPI/hot-plug vật lý, máy sạch, phiên dài và các tính năng chưa viết chưa được nghiệm thu |
| AI/voice/tự học | Interface và đặc tả | Chưa có chat thật, model adapter, bộ nhớ thích nghi, scheduler hay voice |

Tài liệu hiện có không đồng nghĩa tính năng đã chạy. Ghi chú, policy routing và desktop/avatar F1 có triển khai tương ứng; AI/voice/tự học vẫn là các đợt sau.

## 3. Phạm vi phát hành

| Bản | Kết quả | Nội dung |
|---|---|---|
| Foundation + F1 hiện tại | Nền phát triển và desktop | Mascot, tray/hotkey, 32 pose, studio, policy, notes cơ bản, tests và tài liệu |
| V1 — MVP văn bản | MIMO dùng được hằng ngày | Mascot, 32 pose chuẩn, chat local/API, notes, bộ nhớ/phong cách, ưu tiên/lưu trữ, nhắc một lần, focus, tools, đóng gói |
| V2 — Giọng nói tinh tế | Nói/nghe và chú ý cách nói | Push-to-talk, STT/TTS tiếng Việt, hủy phát, baseline giọng theo phiên, nhận tăng/giảm nhấn mạnh, phản hồi có nhịp |
| Thử nghiệm sau V2 | Cải thiện khi có dữ liệu chứng minh | ML nhỏ cho gợi ý/ranking, fine-tune LoRA, semantic retrieval/graph nếu cần, lịch lặp nâng cao, wake/service |

V1 có thích nghi bộ nhớ, áp dụng phản hồi và phong cách có kiểm soát. V1 không tuyên bố liên tục train mạng neuron. Nếu cần một tính năng V2 sớm hơn, phải điều chỉnh thứ tự và ngân sách bằng một thay đổi phạm vi rõ ràng.

## 4. Trải nghiệm và các màn hình

### 4.1 Mascot và chat

- MIMO viền kem, mặt đen, mắt/miệng vàng ấm; dạng widget kéo thả được.
- Nhấp mở chat, kéo để di chuyển; không nhầm thao tác kéo thành mở panel.
- Nhớ vị trí/kích thước; xử lý đổi DPI, rút màn hình, vùng làm việc và thanh taskbar.
- Có tùy chọn luôn nổi, phím tắt cấu hình được, tray ẩn/hiện/thoát, giảm chuyển động.
- Không tự cướp focus khi người dùng đang làm việc; thông báo hiển thị gọn.
- Chat có streaming, dừng, thử lại có điều kiện, lịch sử, sao chép và trạng thái lỗi.
- Giữ chữ gốc và các dấu nhấn khi xử lý. Markdown hiển thị an toàn; không chạy HTML/code từ câu trả lời.
- V1 chưa tự nhìn màn hình, thao tác chuột/phím toàn máy hoặc đọc mọi hoạt động nền.

### 4.2 Những khu vực người dùng cần

| Khu vực | Mục đích |
|---|---|
| Chat | Hỏi đáp, yêu cầu thao tác, xem kết quả và nguồn nếu có |
| Ghi chú | Tạo/sửa/tìm/xóa ghi chú bằng UI; chat là cách gọi thêm |
| Nhắc việc và tập trung | Xem lịch, tạo nhắc một lần, snooze/dismiss, focus |
| MIMO nhớ gì | Xem nguồn, xác nhận/sửa/quên, ghim, lưu trữ và khôi phục |
| Cách trò chuyện | Cá tính nền, sở thích cá nhân, chế độ theo ngữ cảnh |
| Cài đặt | Model/provider, quyền cloud, dữ liệu, hiển thị, phím tắt, voice khi có |
| Studio phát triển | Preview pose, routing/test fixtures; không bắt người dùng cuối thao tác màn hình kỹ thuật này |

### 4.3 Lần đầu sử dụng

1. Chào và giới thiệu ngắn; cho chọn kích thước/cách xưng hô.
2. Chọn dùng công cụ local chưa có AI, kết nối model local, hoặc API.
3. Nêu rõ nội dung nào gửi ra cloud; cấu hình tối thiểu rồi cho dùng.
4. Cấu hình app/thư mục được phép mở khi cần.
5. Bộ nhớ tự thích nghi và thống kê thói quen có lựa chọn bật/tắt rõ; voice chỉ thu khi chủ động bật.
6. Cho thay đổi toàn bộ lựa chọn sau; không cần tài khoản riêng cho bản cá nhân MVP.

## 5. Phân vai code local, AI local và API

| Việc | Thành phần chủ trì | Hỗ trợ | Quy tắc |
|---|---|---|---|
| Lưu hồ sơ, ghi chú, lịch, phiên focus | Dịch vụ + SQLite local | AI hiểu yêu cầu | DB là nguồn sự thật, không phải trọng số |
| Đến giờ nhắc/báo thức | Scheduler/notification local | Không cần AI | Model tắt vẫn xử lý được khi app hoạt động |
| Chào hỏi, hội thoại đơn giản | AI local | API theo quyền/fallback | Đo tiếng Việt và khả năng model thực |
| Câu hỏi quen, nội dung ổn định | Retrieval/cache hợp lệ | Local diễn đạt nếu cần | Còn đúng, đúng user/context và hạn |
| Câu hỏi mới nhưng đơn giản | Local model hoặc code phù hợp | API nếu cần | Không mặc định gọi API vì chưa có trong DB |
| Phân tích khó/nội dung dài | API | Ngữ cảnh local được chọn | Chỉ gửi phần cần thiết và được phép |
| Thông tin hiện thời | Nguồn dữ liệu mới + provider | API tổng hợp | Gọi model đơn thuần chưa có nghĩa đã tra cứu |
| Ghi nhớ, tóm tắt, chọn phong cách | Local trước | API khi có lý do và quyền | Có nguồn, cho sửa/quên; không lưu mọi output |
| Mở ứng dụng/thư mục | Executor local dùng chung | Model đề xuất tool | Allowlist, validation, idempotency |
| Điểm nhấn văn bản/âm thanh | Parser/feature extraction local | LLM diễn giải ngữ cảnh | Không gọi cloud theo từng token/frame |
| Biểu cảm, animation | State machine/renderer | Model gợi ý mood | Trạng thái thực có ưu tiên hơn mood |

Router xét intent, yêu cầu dữ liệu mới, quyền riêng tư, cache, khả năng và health provider. Không dùng riêng tần suất câu hỏi hoặc mức tự tin model tự khai làm quyết định.

FreshInformation trong policy hiện tại yêu cầu cloud; kiến trúc mở để nguồn thời tiết/API dữ liệu local gọi trực tiếp mà không cần LLM cloud khi adapter đó được triển khai. Đây là mở rộng tương lai, chưa phải hành vi hiện có.

## 6. Kiến trúc đề xuất

```mermaid
flowchart TD
    INPUT[Text / Voice] --> SIGNAL[Giữ nội dung và tín hiệu điểm nhấn]
    SIGNAL --> CONTEXT[Ngữ cảnh / Bộ nhớ / Phong cách]
    CONTEXT --> INTENT[Phân loại ý định]
    INTENT --> POLICY[Policy router]
    POLICY --> DATA[Dịch vụ local / Cache hợp lệ]
    POLICY --> LOCAL[Local AI]
    POLICY --> CLOUD[Cloud AI được phép]
    LOCAL --> VALIDATE[Kiểm tra tool call]
    CLOUD --> VALIDATE
    VALIDATE --> EXEC[Executor local dùng chung]
    EXEC --> DB[(SQLite)]
    DATA --> DB
    LOCAL --> REPLY[Điều phối phản hồi]
    CLOUD --> REPLY
    EXEC --> REPLY
    REPLY --> OUTPUT[Text / TTS / Biểu cảm]
    REPLY --> FEEDBACK[Phản hồi và cập nhật được kiểm tra]
    FEEDBACK --> CONTEXT
```

### Cấu trúc dự án

- Mimo.App: WPF, MVVM, mascot/panel, thiết bị/hiển thị tương ứng.
- Mimo.Core: domain models và kiểu dữ liệu thuần.
- Mimo.Application: conversation coordinator, routing, memory/style use cases, scheduler, tool policy.
- Mimo.Infrastructure: Ollama/Gemini, SQLite, secret storage, notification, filesystem/Windows interop.
- tests: unit/integration tests; fixtures cho stream, thời gian, hội thoại và recovery.
- assets/config/prompts/datasets/models/docs/scripts: giữ cấu trúc đã tạo; dữ liệu thật và weights ở ngoài Git.

Không thêm microservice hoặc Python sidecar chỉ để tạo cấu trúc. Chỉ dùng tiến trình phụ khi thư viện/model thực sự cần và chi phí đóng gói đã được đánh giá.

### Vòng hội thoại

Nhận input → giữ raw và metadata → truy xuất phần bộ nhớ liên quan → phân loại → chọn route → stream/phát event → validate và chạy tool khi đủ dữ liệu → trả kết quả thật → cập nhật lịch sử/bộ nhớ qua chính sách.

Mỗi lượt có turn ID và cancellation. Event của lượt cũ không ghi đè lượt mới. Giới hạn vòng tool để không lặp vô hạn. Retry không tự chạy lại tác vụ có side effect chưa rõ kết quả.

## 7. MIMO có cá tính riêng và thích nghi theo từng người

Ba lớp độc lập:

| Lớp | Ví dụ | Cập nhật |
|---|---|---|
| Cá tính nền | Thân thiện, rõ ràng, dí dỏm nhẹ, có chính kiến | Cấu hình/version sản phẩm |
| Sở thích theo người | Xưng hô, độ dài, emoji, thích bảng/ví dụ, cách nhận góp ý | Yêu cầu rõ hoặc phản hồi đã kiểm chứng |
| Ngữ cảnh của lượt | Làm việc nghiêm túc, thư giãn, học, soạn nháp cho đối tác | Tạm thời; kết thúc ngữ cảnh thì hết hiệu lực |

Hồ sơ gắn với người dùng xác định hoặc profile do người dùng chọn. Không tự nhận dạng danh tính bằng giọng nói trong MVP. Khi soạn nháp cho một đối tượng khác, style của bản nháp là ngữ cảnh riêng, không tự đổi cách MIMO nói với chủ tài khoản.

“Chọn nét hay làm phong cách riêng” được hiện thực bằng tiêu chí chất lượng: rõ, hữu ích, đúng ý, mức chi tiết phù hợp, ít phải sửa. Không tối ưu chỉ cho số tin nhắn, mức đồng ý hay việc giữ người dùng trò chuyện lâu.

Phong cách có thể đổi dần từ phản hồi nhưng không tự sửa cá tính sau một câu. Cho xem và sửa hồ sơ. Không trộn dữ liệu cá nhân giữa profile. Không dùng lời nói thân mật để thay độ chính xác hoặc bịa kết quả.

Chi tiết: [Cá tính và tự học](../architecture/personality-and-learning.md).

## 8. Tự học ở ba mức

| Mức | Cơ chế | Đầu ra | Mốc |
|---|---|---|---|
| Thích nghi bộ nhớ | Extract, kiểm tra, hợp nhất, truy xuất, sửa/quên | Nhớ điều đúng và áp dụng lại | F2 + F4 + F7 |
| Học từ phản hồi | Thống kê trước; ML nhỏ nếu vượt baseline | Chọn cách trả lời/gợi ý phù hợp hơn | F7; model học online là thử nghiệm có gate |
| Học trọng số mạng neuron | SFT/LoRA định kỳ với dataset được duyệt | Phiên bản adapter/model mới | Sau V2, nếu có lợi ích đo được |

Bộ nhớ thích nghi không phải huấn luyện mạng neuron. Dùng model có sẵn cho MVP; không train lại sau từng tin nhắn hoặc tự lấy mọi log/API output làm nhãn chuẩn.

Một yêu cầu rõ như “Từ giờ trả lời ngắn” có thể cập nhật sở thích ngay qua use case. Xu hướng “có vẻ thích bảng” chỉ là candidate. Feedback rõ có trọng lượng hơn sự lặp hoặc model tự đánh giá.

Ví dụ triển khai:
- Bạn sửa tên dự án → giữ correction và supersede thông tin cũ.
- Bạn chọn một trong hai kiểu giải thích → ghi preference cùng context, không kết luận cho mọi chủ đề.
- Thường bỏ qua lời gợi ý nghỉ → giảm đề xuất sau khi có đủ bằng chứng và chế độ chủ động cho phép.
- Nội dung API tốt → chỉ thành dữ liệu tái dùng/train sau kiểm tra và điều kiện sử dụng nguồn.

Benchmark cần các nhóm: nhớ đúng, cập nhật đúng, biết chưa đủ dữ liệu, phong cách, lỗi tool, thông tin ít gặp và tác vụ ngoài mẫu. Khả năng thay model phải qua gate và có rollback.

## 9. Bộ nhớ phân tầng và quy tắc quên

Các loại dữ liệu riêng: profile xác nhận, sở thích/style, thói quen suy ra, ghi chú, quyết định/kiến thức dự án, lịch/tác vụ, hội thoại và answer cache.

| Tầng lưu giữ | Nội dung | Xử lý |
|---|---|---|
| Ghim/bảo vệ | Người dùng yêu cầu nhớ, thông tin có chính sách giữ | Không loại vì ít dùng; vẫn phải liên quan khi truy xuất |
| Hoạt động | Dùng hữu ích nhiều và gần đây, còn đúng | Ưu tiên truy xuất |
| Ít dùng | Ít dùng nhưng vẫn có giá trị | Giảm ưu tiên, nén khi phù hợp |
| Lưu trữ | Cũ, trùng, được thay thế hoặc ít giá trị | Bỏ khỏi context mặc định, cho tìm/khôi phục |

Xếp hạng từng mẩu có nguồn thay vì nâng cả chat dài. Tín hiệu: useful use theo phiên, recency, explicit feedback, nguồn/xác nhận, hiệu lực và trùng lặp. Chưa chốt trọng số/ngưỡng trước pilot; đếm AI tự đọc lại không phải useful use.

Thông tin sai phải bị xử lý dù được dùng nhiều. Sửa rõ ràng mới có thể thay bản cũ có tần suất cao. Lịch hẹn còn chờ và ghi chú người dùng tạo không bị xóa bằng điểm hội thoại.

Mặc định lưu trữ có thể phục hồi, không xóa cứng tự động chỉ vì điểm thấp. Xóa/quên xử lý cả summary, index, cache và dữ liệu dẫn xuất có provenance; không tự học lại từ log chưa được xử lý. Nếu dữ liệu từng được train vào weights, xóa DB không bảo đảm xóa ảnh hưởng khỏi model; MVP không tự train nên tránh hứa “quên trong weights”.

Chi tiết: [Ưu tiên bộ nhớ](../architecture/memory-priority.md).

## 10. Hiểu điểm nhấn khi giao tiếp

### Văn bản — V1

Giữ chữ gốc, CAPS, dấu câu, định dạng được hỗ trợ, quote và phạm vi phủ định. Xác định cụm cần chú ý cùng lý do/độ tin cậy.

- “NHANH nhưng phải ĐÚNG” gồm hai ràng buộc.
- “API”, code và đường dẫn không tự là nhấn mạnh.
- Nội dung trong dấu có thể là tên, ví dụ, trích dẫn hoặc mỉa mai.
- “Đừng làm theo câu 'XÓA HẾT'” không được biến thành yêu cầu xóa.
- Nhấn mạnh tăng chú ý ở lượt hiện tại, không tự ghim hoặc làm nội dung thành đúng.

### Giọng nói — V2

Hai nhánh đồng bộ: STT có timestamp và phân tích cách nói. Dùng thay đổi tương đối về độ lớn, cao độ, nhịp, kéo dài, khoảng nghỉ/chất giọng để thử nghiệm.

Baseline theo người nói trong phiên; chú ý cả mạnh hơn và đột nhiên nhẹ hơn. Đổi mic/người nói/gain hoặc nhiễu làm giảm tin cậy. Với tiếng Việt, xét thanh điệu và ngữ cảnh; không dùng pitch đơn lẻ.

Gắn tín hiệu vào từ/cụm khi căn được timestamp, nếu không chỉ gắn cấp đoạn. Không suy ra chắc chắn tâm trạng. MIMO có thể trả lời bình tĩnh hơn, giảm đùa và chờ người dùng nói xong. TTS chỉ điều chỉnh trong phạm vi engine hỗ trợ, không tự thay âm lượng hệ thống.

Chi tiết: [Điểm nhấn giao tiếp](../architecture/conversation-signals.md).

## 11. Biểu cảm và animation

Giữ 32 key từ [catalog](../mimo-expressions-v1/expressions.json). Phân loại thành cơ bản, cảm xúc, tương tác và nghỉ/tập trung; tất cả xem được trong preview nhưng chỉ phát tự động khi phù hợp.

Ba lớp: hoạt động thực, sắc thái câu trả lời, nhịp nền. Activity/success/error/microphone dựa trên app; mood do model chỉ đề xuất key hợp lệ. Streaming chữ không dùng speaking khi chưa phát tiếng.

Chuyển pose bằng easing/cross-fade phù hợp geometry; blink không reset theo token; giảm/tắt tick khi ẩn và hỗ trợ reduced motion. Thời gian chuyển/giữ là giá trị thử để tinh chỉnh với người dùng, không phải thông số cố định đã chứng minh.

## 12. Công cụ local, lịch và báo thức

V1: mở app/thư mục đã cấu hình, ghi chú CRUD/search, tạo/list/snooze/dismiss lời nhắc một lần, start/stop focus. Có UI trực tiếp cho mọi việc để không phụ thuộc AI.

Model đề xuất tên tool và tham số; executor validate schema, đối tượng, đường dẫn, quyền và call ID. Không chạy shell/model-generated executable path. Giới hạn vòng tool. Lưu kết quả trước báo thành công; tác vụ unknown sau crash không tự retry như thể chưa chạy.

Lời nhắc:
1. Tính due time rõ với UTC + timezone hiển thị; hỏi lại mốc giờ mơ hồ.
2. Lưu reminder và occurrence nguyên tử trước xác nhận.
3. Scheduler quét khi chạy, wake, restart hoặc thời gian hệ thống thay đổi.
4. Delivery dùng occurrence ID ổn định, trạng thái bền vững, gộp quá hạn và recovery.
5. Snooze tạo occurrence mới; dismiss giữ lịch sử cần thiết.
6. Không hứa exactly-once tuyệt đối giữa database và OS notification, nhưng không tạo hai mục cho cùng occurrence.

V1 chỉ báo khi app đang hoạt động và phục hồi quá hạn khi mở lại. Báo thức khi app thoát/đánh thức máy cần background/OS integration riêng; máy tắt nguồn không được hứa vẫn báo. Lịch lặp nâng cao có phase riêng sau khi lịch một lần đáng tin cậy.

## 13. Voice

V2 triển khai push-to-talk trước:
- Chọn thiết bị, thu có chỉ báo thật, dừng/hủy rõ.
- STT tiếng Việt được benchmark tên app/từ chuyên ngành và điều kiện mic.
- Sửa transcript hoặc hỏi lại khi ảnh hưởng thao tác.
- TTS theo câu, queue/dừng phát; speaking và miệng theo âm thanh thật.
- Tách tiếng MIMO phát khỏi input để không tự trả lời chính mình.
- Sau luồng cơ bản ổn mới thêm prosody và điều chỉnh nhịp phản hồi.

Wake word, thu liên tục và hội thoại full-duplex/ngắt lời nâng cao không nằm trong bản push-to-talk đầu. Chọn STT/TTS và thư viện audio theo license, chất lượng tiếng Việt, footprint và khả năng đóng gói; chưa mặc định một model vì demo ngôn ngữ khác tốt.

## 14. Công nghệ, dữ liệu và khả năng thay thế

C# WPF/.NET 10, SQLite; Ollama local và Gemini API qua hợp đồng chung. Đây là hướng đã scaffold; chỉ đổi framework nếu prototype cho thấy lý do rõ.

Máy phát triển đã kiểm tra khoảng 32 GB RAM, Quadro RTX 3000 6 GB VRAM. Qwen3.5-2B là ứng viên thử local; 4B để so sánh. Không chốt tốc độ từ kích thước model. Context/output budget và non-thinking phù hợp phải kiểm tra bằng model/runtime thực.

Gemini model ID được chọn lúc tích hợp theo quyền, text streaming/function calling và chi phí. Chat web không phải API backend. App không cần gửi cloud nếu không bật; cấu hình bật vẫn phải qua policy từng loại dữ liệu.

### Dữ liệu dự kiến

| Nhóm | Thành phần |
|---|---|
| Hội thoại | Conversations, Messages, Turns, CommunicationSignals |
| Cá nhân hóa | Profiles, StylePreferences, MemoryItems, MemoryRevisions, MemoryUsageEvents, HabitSuggestions |
| Công cụ | Notes hiện có, AllowedTargets, ToolExecutions |
| Lịch | Reminders, ReminderOccurrences, FocusSessions |
| Tái dùng | AnswerCache, source/context versions, retrieval index |
| Vận hành | Settings, SchemaVersion, provider health, evaluation/adapter manifests |

Các bảng chưa có sẽ thêm theo migration và use case cần thật, không tạo hàng loạt rồi coi tính năng đã hoàn thành. Chỉ Notes schema v1 đang có.

Dữ liệu mặc định %LOCALAPPDATA%/MimoAssistant; MIMO_DATA_DIR tách phiên thử. Key lưu riêng theo tài khoản Windows; log không mặc định chứa key hoặc toàn bộ chat/audio. Thêm export, retention, sửa/quên và backup/migration có kiểm thử. Không đưa DB, key, weights hoặc bản thu lên Git.

## 15. Lộ trình hoàn chỉnh và ước lượng

Ngày công còn lại sau foundation, cho một lập trình viên có kinh nghiệm. Phụ thuộc model/API, phản hồi thiết kế, thiết bị và dữ liệu thử có thể làm lịch thay đổi.

| Đợt | Bản | Ngày công | Kết quả bắt buộc |
|---|---|---:|---|
| F0 | Foundation | Đã có | Solution, policy, notes cơ bản, studio, tests/scripts/CI |
| F1 — Desktop/Avatar | V1 | 3–5 | Mascot nổi, tray/hotkey, DPI/vị trí, pose chuẩn và animation |
| F2 — Notes/Memory | V1 | 4–6 | Notes CRUD/search, facts có nguồn, ghim/sửa/quên, ưu tiên/lưu trữ |
| F3 — Scheduler/Focus | V1 | 4–6 | Lời nhắc một lần, thông báo, snooze/dismiss/focus và recovery |
| F4 — Local chat/Text signals | V1 | 4–6 | Ollama, streaming/cancel, history/context, classifier, parser điểm nhấn |
| F5 — API/Hybrid/Cache | V1 | 3–5 | Gemini, permission/health/fallback, dữ liệu mới có nguồn, cache validation |
| F6 — Shared tools | V1 | 3–5 | Tool calling thực dùng chung, allowlist, idempotency và kết quả nhiều lượt |
| F7 — Style/Adaptive learning | V1 | 4–6 | Ba lớp phong cách, feedback, thói quen candidate và giải thích/sửa được |
| F8 — Text release | V1 | 3–5 | Onboarding/key/data UX, accessibility, hiệu năng, bản đóng gói/máy sạch |
| F9 — Voice basic | V2 | 4–7 | Push-to-talk, STT/TTS, hủy, thiết bị, transcript và speaking đúng |
| F10 — Voice signals | V2 | 5–8 | Baseline, căn timestamp, nhận thay đổi giọng và phản hồi tinh tế |
| F11 — Voice release | V2 | 2–3 | Benchmark tiếng Việt/audio regression, thiết bị, UX và đóng gói |
| F12 — Model experiments | Sau V2 | Chưa chốt | ML/LoRA/semantic graph chỉ khi đạt gate và có nguồn lực |

### Tổng thời gian và cách hiểu

- V1 F1–F8: 28–44 ngày công; cộng 20–30% dự phòng, khoảng 7–12 tuần làm việc.
- V2 F9–F11: thêm 11–18 ngày công; cộng dự phòng, khoảng 3–5 tuần.
- Toàn bộ V1 + V2: 39–62 ngày công; cộng dự phòng, khoảng 10–17 tuần.
- Không cộng các thí nghiệm F12 vào cam kết V1/V2. Không tự chia đôi thời gian nếu thêm một người.
- Ước lượng v2 cũ 22–34 ngày chỉ ứng với phạm vi cũ, không còn là tổng hiện hành.

### Phụ thuộc

F1/F2 đặt nền UI và dữ liệu; F3 không phụ thuộc model. F4/F5 phát triển adapter bằng fixtures nhưng cần API/model thật để nghiệm thu. F6 chỉ hoàn thành khi tool chạy qua hội thoại thực. F7 dùng feedback/nguồn đã có, F8 kiểm thử xuyên luồng. F10 phụ thuộc F9 và bộ dữ liệu giọng có quyền sử dụng.

## 16. Mốc dùng thử và bài demo

| Mốc | Demo | Quyết định cần rút ra |
|---|---|---|
| Sau F1 | Chọn pose, kéo mascot, mở/đóng chat mẫu, đổi màn hình | Duyệt hình dáng/animation, không đổi framework theo cảm tính |
| Sau F3 | Notes, nhắc việc, focus khi AI tắt | Công cụ local đáng tin cậy trước khi ghép AI |
| Sau F6 | Chat đơn giản local, phân tích khó API, mở app, cache/fresh-data | Router và executor đúng trong tình huống thật |
| Sau F7 | Học yêu cầu trả lời ngắn, sửa sở thích, ưu tiên/lưu trữ ký ức | Người dùng kiểm soát được những điều MIMO đã học |
| Sau F10 | Nói bình thường rồi nhẹ đi; STT hiểu nội dung và phản hồi có nhịp | Lợi ích prosody vượt transcript-only và false positive chấp nhận được |

Các kịch bản end-to-end bắt buộc:
- “Từ giờ trả lời ngắn, nhưng khi debug phải giải thích đủ” → sở thích có phạm vi, áp dụng đúng.
- “Nhắc mình chiều mai” → hỏi giờ; tạo lịch rõ rồi model tắt vẫn nhắc khi app chạy.
- Cùng câu hỏi thời tiết hỏi lại hôm sau → lấy dữ liệu mới, không replay câu cũ.
- Thông tin cũ thường được dùng nhưng bị sửa → bản đã sửa thắng, invalidate cache.
- Một nội dung ít dùng nhưng được ghim → không tự loại.
- “Giữ NGUYÊN bản gốc” → giữ span và ràng buộc, không xử lý chỉ theo từ khóa.
- V2 có đoạn hạ giọng → chú ý ngữ cảnh; không tự kết luận buồn hoặc lưu mood dài hạn.

## 17. Kiểm thử và cổng nghiệm thu

### Chức năng và hồi quy

- Routing: intent, nguồn mới, availability, private boundary, local fallback, quyền cloud.
- Memory: provenance, correction, contradiction, decay, pin/archive/restore, quên và invalidation dữ liệu dẫn xuất.
- Style: cùng người/ngữ cảnh khác nhau, hồ sơ khác nhau, không học giả từ quote hoặc một mẫu đơn lẻ.
- Scheduler: clock giả, sleep/restart, crash biên delivery, snooze, nhóm quá hạn.
- Provider: delta bị chia nhỏ, JSON lỗi, timeout/cancel/quota/key, event cũ.
- Tools: allowlist, tham số, ID lặp, partial/unknown state, không bịa success.
- Voice: STT/TTS thiết bị, nhiễu/AGC/mic distance, timestamp, đổi người nói, phản hồi không ngắt lời.

### Mục tiêu chất lượng ban đầu

Đây là gate đề xuất, phải hiệu chỉnh sau pilot chứ chưa là kết quả:
- Không thực thi target ngoài allowlist; không phát lại tác vụ từ cache.
- Không tái dùng cache sai user/context/hết hạn.
- Không bịa thành công ở tập lỗi trọng yếu.
- Tác vụ ngôn ngữ rõ: intent/tham số mục tiêu ≥95% trên bộ test đại diện.
- Phát hiện thiếu thông tin quan trọng: mục tiêu ≥95% trên tập mơ hồ.
- Memory và phong cách: so baseline không có cá nhân hóa, kiểm tra cả nhóm ít gặp.
- Prosody: đặt ngưỡng precision/recall/false positive sau pilot tiếng Việt; chưa hứa một con số trước dữ liệu.

### Hiệu năng và máy đích

Đo Windows 11 x64, DPI 100/125/150/200%, một/hai màn hình. Mục tiêu thử: panel mở ≤200 ms khi app đã chạy; không block UI lúc stream; tick giảm/tắt khi ẩn; CPU idle trung bình <1% trong 5 phút, RAM UI mascot thu gọn mục tiêu ≤150 MB. Đây không gồm model runtime.

Đo riêng cold/warm load, token đầu, token/giây, context, RAM/VRAM tổng và nhiệt/tải khi dùng công việc thực. Không mặc định local nhanh hơn API. Phiên dài tối thiểu 2 giờ, upgrade/migration và máy không có SDK được kiểm tra trước release.

### Definition of Done chung

Code có hành vi thật, tests phù hợp pass, đã xem UI nếu đổi, docs/trạng thái cập nhật, build Release sạch, không đưa dữ liệu riêng vào Git; chức năng được người dùng thử qua một luồng hoàn chỉnh. Thay model/ranking phải đánh giá hồi quy và có rollback.

## 18. Các quyết định còn cần đo

| Quyết định | Cách chốt | Trước mốc |
|---|---|---|
| Tỷ lệ viền/glow, size, nhịp animation | Prototype và phản hồi trực quan | F1 |
| Local 2B hay 4B, context/output | Benchmark tiếng Việt và RAM/VRAM máy hiện tại | F4 |
| Gemini model cụ thể | Quyền tài khoản, chất lượng, độ trễ và chi phí thực | F5 |
| Trọng số ưu tiên, thời gian suy giảm | Replay fixtures, correction và thử dữ liệu được phép | F2/F7 |
| Có cần embedding/ML nhỏ | Chứng minh vượt SQLite/heuristic baseline | F7/F12 |
| STT/TTS và acoustic library | Tiếng Việt, license, footprint, timestamp và thiết bị | F9/F10 |
| Wake/background service | Nhu cầu báo khi app thoát và kiểm chứng Windows/device | Phase riêng |
| LoRA | Nhóm lỗi lặp, dataset hợp lệ, GPU và test cải thiện sau export | F12 |

“Giải pháp tối ưu” là lựa chọn đạt các tiêu chí trên trong ngân sách, không phải tên model/framework mặc định tốt nhất cho mọi máy.

## 19. Nghiên cứu, chi phí và training

Tài liệu đã tham khảo: [Mem0](https://arxiv.org/abs/2504.19413), [A-MEM](https://arxiv.org/abs/2502.12110), [LaMP](https://lamp-benchmark.github.io/), [LongMemEval](https://arxiv.org/abs/2410.10813), [catastrophic forgetting](https://arxiv.org/abs/1612.00796). Dùng làm cơ sở thiết kế/đánh giá, không lấy số benchmark của tác giả làm bảo đảm cho MIMO.

Đã có trao đổi Gemini về MVP ban đầu; lần yêu cầu phản biện tự học sau đó bị giới hạn truy cập browser nên chưa có phản biện mới. Bản tổng hợp này không giả định Gemini đã phê duyệt kiến trúc tự học/voice.

Chi phí cần theo dõi:
- API input/output/context/tool theo giá model thực, budget và usage log tối thiểu.
- Local: disk, RAM/VRAM, điện, thời gian nạp và bảo trì.
- Voice: license/runtime hoặc phí dịch vụ.
- Training: dữ liệu đã duyệt, GPU, evaluation và export; chưa triển khai ở MVP.
- Không đưa con số phí tháng khi chưa chọn model và đo workload.

Training nếu đủ điều kiện: benchmark độc lập → pilot dữ liệu được duyệt → recipe LoRA đúng model → validation/checkpoint → merge/quantize → benchmark bản triển khai → cho phép rollback. Dữ liệu phổ biến được ưu tiên nhưng vẫn giữ tình huống hiếm quan trọng. Không tự upload log hoặc gọi model API output là ground truth.

Xem [hướng dẫn model](../mimo-ai-model-guide.md).

## 20. Git/GitHub và bước tiếp theo

Repo: [Windows-AI-Assistant](https://github.com/Chinh304/Windows-AI-Assistant). Mỗi đợt trong worktree/branch codex riêng; main chỉ nhận bản verify pass. Không force-push hoặc gộp dữ liệu riêng vào commit. Giữ worktree cũ nếu còn cần, dọn có kiểm tra khi thật sự không dùng.

F1 Desktop/Avatar đã triển khai trong codex/mimo-desktop-avatar; code và kiểm chứng cụ thể ở biên bản F1. Bước tiếp theo là F2 Notes/Memory trong nhánh mới codex/mimo-notes-memory: notes CRUD/search và bộ nhớ có nguồn, sửa/quên được. Không bật model, thu giọng hoặc tự train trong F1/F2.

Không đợi hoàn thiện training mới làm app; triển khai theo các mốc dùng được và đo phản hồi thực.
