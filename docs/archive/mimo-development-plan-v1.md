> Lưu trữ: kế hoạch v1, đã được thay bằng [kế hoạch hybrid v2](../planning/roadmap.md).

# Kế hoạch phát triển MIMO Windows Assistant

Ngày lập: 06/12/2026 · Phiên bản: 1 · Trạng thái: đề xuất triển khai, chưa bắt đầu viết ứng dụng.

## 1. Mục tiêu và hiện trạng

MIMO là trợ lý nhỏ trên Windows, có khuôn mặt biểu cảm, trò chuyện tiếng Việt và hỗ trợ một số việc hằng ngày. Trải nghiệm cần đạt: nhìn có cá tính, phản hồi rõ ràng, gọi ra nhanh, thu gọn dễ và không gây phiền khi làm việc.

Đã có:

- Người dùng đã chọn thiết kế MIMO: viền kem ngà, mặt đen, mắt và miệng vàng ấm.
- [Bộ tham khảo 32 biểu cảm](../mimo-expressions-v1/index.html), [danh mục và hướng dẫn](../mimo-expressions-v1/README.md).
- Workspace Git cùng quy định phát triển trong worktree.
- Đã kiểm tra máy có .NET SDK 10.0.302. Chưa có solution/project ứng dụng trong workspace hiện tại.

Các lựa chọn dưới đây là đề xuất để kế hoạch có thể triển khai; việc người dùng chọn MIMO chưa đồng nghĩa đã chốt stack hoặc nhà cung cấp AI.

| Hạng mục | Phương án mặc định đề xuất | Khi cần xem xét lại |
|---|---|---|
| Nền tảng | Windows 11 x64 trước | Nếu cần Windows 10 hoặc ARM64, bổ sung máy và ma trận kiểm thử |
| UI | C# + WPF trên .NET 10, MVVM | Nếu cần đa nền tảng hoặc đội chủ yếu dùng web |
| Nhân vật | Dựng lại khuôn mặt bằng hình học/vector trong WPF | Nếu prototype không giữ được nét MIMO, thử lớp viền raster kết hợp mắt/miệng vector |
| AI | Một adapter Gemini, model ID cấu hình được | Chọn model tại lúc tích hợp theo khả năng, chất lượng tiếng Việt, độ trễ và chi phí thực tế |
| Lưu trữ | SQLite cho hội thoại, lời nhắc, tác vụ; JSON cho tùy chọn hiển thị | Chưa cần máy chủ riêng hoặc đồng bộ nhiều máy |
| Kết nối | Người dùng tự cấu hình API key cho MVP cá nhân | Sản phẩm phân phối rộng cần thiết kế tài khoản, quota và billing riêng |
| Cách làm | Hoàn thiện text trước, voice sau | Nếu voice là điều kiện bắt buộc, phải điều chỉnh thời gian và phạm vi |

## 2. Phạm vi sản phẩm

### MVP phải có

1. Mascot trong suốt ngoài hình nhân vật, kéo thả, đổi kích thước, lưu vị trí, ẩn/hiện từ tray.
2. Khuôn mặt MIMO với 32 pose xem được trong trang preview nội bộ; chỉ tự phát những biểu cảm phù hợp ngữ cảnh.
3. Chat tiếng Việt theo luồng, nút dừng, báo lỗi, thử lại và lịch sử theo cuộc trò chuyện.
4. Mở ứng dụng Win32 và thư mục qua danh sách người dùng cấu hình.
5. Lời nhắc một lần và bộ đếm tập trung, có khôi phục sau mở lại app hoặc máy ngủ.
6. Cài đặt AI, cách xưng hô, kích thước, mức chuyển động, phím tắt, dữ liệu và khởi động cùng Windows.
7. Bản đóng gói dùng thử, hướng dẫn cài/chạy và kiểm tra phát hành.

### Sau MVP

- Push-to-talk, nhận diện tiếng Việt, phát giọng nói, ngắt lời, chuyển động miệng theo âm thanh.
- Provider thứ hai hoặc model local, nếu có nhu cầu đã kiểm chứng.
- Văn bản được người dùng chủ động chọn, ảnh chụp màn hình theo yêu cầu, tìm kiếm tài liệu trong thư mục được chọn.
- Lời nhắc lặp, lịch làm việc, skin và các tích hợp riêng.

### Ngoài phạm vi hiện tại

Điều khiển chuột/phím toàn máy, chạy lệnh shell do model tạo, tự đọc màn hình liên tục, tự thu micro, Live2D/3D, kho plugin, tài khoản nhiều người dùng và đồng bộ cloud. Mỗi phần cần đề bài riêng trước khi mở rộng.

## 3. Luồng sử dụng và giao diện

### 3.1 Lần đầu mở

1. Hiện MIMO cùng lời chào ngắn; cho xem thử vài biểu cảm.
2. Chọn cách xưng hô, kích thước và vị trí mascot.
3. Chọn cấu hình Gemini hoặc tiếp tục ở chế độ demo không có AI.
4. Giải thích rõ: lịch sử nằm trên máy; khi chat bằng cloud, các tin nhắn trong ngữ cảnh được gửi tới nhà cung cấp AI. Không tự gửi file hoặc ảnh màn hình.
5. Cho dùng ngay. Cho phép thiết lập danh sách ứng dụng và phím tắt sau.

Chế độ demo dùng phản hồi mẫu, có nhãn rõ ràng; mở ứng dụng, bộ đếm và lời nhắc local vẫn dùng được qua giao diện trực tiếp.

### 3.2 Mascot và chat

- Kích thước khởi điểm đề xuất: 160 DIP, phạm vi chỉnh 96–256 DIP; kiểm thử thực tế để quyết định cuối cùng.
- Bấm mascot mở panel khoảng 380 × 520 DIP, thích ứng theo vùng làm việc còn trống.
- Kéo chỉ di chuyển, không đồng thời mở panel; phân biệt bằng ngưỡng kéo.
- Phím tắt mặc định đề xuất Ctrl+Alt+M, cho đổi và báo nếu bị ứng dụng khác chiếm.
- Enter gửi, Shift+Enter xuống dòng, Esc đóng panel. Đóng panel không tự hủy câu trả lời.
- Mascot nền không cướp focus. Panel nhận focus khi người dùng chủ động mở.
- Vùng ngoài hình mascot phải cho thao tác xuyên qua; menu và panel vẫn tương tác bình thường. Không áp dụng click-through toàn cửa sổ một cách khiến không thể gọi lại.
- Chuột phải mở menu: Trò chuyện, Nhắc việc, Tập trung, Ẩn, Cài đặt, Thoát.
- Có tùy chọn luôn nổi. Vị trí panel và mascot được đưa về màn hình còn tồn tại khi thay đổi màn hình hoặc DPI.
- Trong phiên tập trung, giảm chuyển động và dừng lời chào chủ động; lời nhắc đã tạo vẫn được giữ trong danh sách thông báo.

### 3.3 Nội dung và công cụ

Chat hiển thị văn bản, danh sách, đoạn code và nút sao chép; không chạy HTML hoặc nội dung model sinh ra. Với tác vụ, hiện thẻ tiến trình và kết quả thực. Khi câu giờ không rõ như “chiều mai”, hỏi lại giờ cụ thể trước khi tạo lời nhắc.

## 4. Dựng nhân vật và animation

### 4.1 Quy trình asset

1. Lấy mẫu đã chọn làm chuẩn cho tỷ lệ viền, màu, vùng mặt và vị trí má.
2. Dựng một khuôn mặt gốc với các lớp: viền, faceplate, hai mắt, mí mắt, lông mày, miệng, má và ký hiệu trạng thái.
3. Biểu diễn pose bằng dữ liệu: vị trí/kích thước mắt, loại hình mắt, độ đóng mí, góc mày, hình miệng, độ sáng.
4. Hoàn thiện trước 12 pose: neutral, smile, happy, curious, confused, empathetic, attentive, thinking, processing, success, error, disconnected.
5. Thêm 20 pose còn lại từ danh mục. Trang preview cho chọn đủ 32 pose và xem ở 96, 160, 256 DIP.
6. Các hình khó morph như mắt tim, sao hoặc chữ X được cross-fade giữa geometry; không ép mọi hình dùng chung topology.

Ảnh concept AI là tài liệu tham chiếu, không cắt bảng ảnh thành sprite sản xuất. Bản dựng cần giữ nét nhất quán và thử khả năng đọc ở kích thước nhỏ. Giữ đầy đủ concept gốc trong docs.

### 4.2 Ba lớp trạng thái

| Lớp | Ví dụ | Nguồn điều khiển |
|---|---|---|
| Hoạt động | Idle, AwaitingResponse, StreamingText, ExecutingTool, Error, Offline, Focus | Bộ điều phối ứng dụng |
| Sắc thái | neutral, happy, empathetic, curious, grateful | Quy tắc mặc định hoặc metadata hợp lệ từ provider |
| Chuyển động nền | Nháy mắt, liếc nhẹ, chuyển tư thế | Bộ animation cục bộ |

Thứ tự ưu tiên đề xuất: lỗi/kết nối → tác vụ đang thực hiện → chế độ tập trung → sắc thái hội thoại → nhịp nền. Nhắc việc hiển thị thành thông báo riêng; không được làm mất trạng thái tác vụ đang chạy.

- Đổi pose có easing khoảng 180–300 ms; giữ sắc thái khoảng 1,5–2 giây để thử nghiệm ban đầu.
- Bật thinking khi chờ vượt ngưỡng khoảng 350 ms, tránh nhấp nháy khi phản hồi rất nhanh.
- Streaming chữ dùng explaining hoặc sắc thái hiện tại; không dùng speaking nếu chưa phát âm thanh.
- Attentive không có nghĩa micro đang bật. Speaking chỉ là pose preview cho tới giai đoạn voice.
- Nháy mắt chạy độc lập; không khởi động lại theo mỗi token.
- Model có thể đề xuất một sắc thái nằm trong danh sách cho phép, nhưng không được quyết định success/error, bật mic hoặc thực thi tác vụ.
- MVP không cần một lượt gọi AI riêng chỉ để đoán cảm xúc. Nếu metadata chưa ổn định khi streaming, giữ sắc thái mặc định; có thể dùng quy tắc nhỏ theo sự kiện.
- Các pose affectionate, bored, yawning chỉ phát chủ động khi người dùng bật tính cách tương ứng. Không suy luận tâm trạng người dùng từ biểu cảm nhân vật.

## 5. Kiến trúc đề xuất

```mermaid
flowchart TD
    UI[Mascot, Chat, Settings] --> CO[Conversation Coordinator]
    CO --> AI[AI Provider Adapter]
    AI --> GEM[Gemini API]
    CO --> POLICY[Tool Validation and Policy]
    POLICY --> TOOLS[App Launcher, Reminders, Focus]
    CO --> DB[(SQLite)]
    TOOLS --> DB
    CO --> EVENTS[Application Events]
    TOOLS --> EVENTS
    EVENTS --> FACE[Expression Controller]
    FACE --> UI
```

Một ứng dụng desktop, không cần backend hoặc microservice trong MVP. Chỉ có một nơi điều phối vòng hội thoại và tác vụ; view không trực tiếp gọi AI hay chạy chương trình.

```text
src/
  Mimo.App/                 WPF, view, viewmodel, tray, window integration
    Avatar/                Face renderer, animation, pose preview
  Mimo.Core/                Hội thoại, biểu cảm, lời nhắc, chính sách công cụ
  Mimo.Infrastructure/      Gemini adapter, SQLite, key storage, Windows services
tests/
  Mimo.Core.Tests/
  Mimo.Infrastructure.Tests/
docs/
  mimo-development-plan.md
  mimo-expressions-v1/
```

Core không tham chiếu WPF. Dùng interface cho AI provider, đồng hồ, launcher, storage và notification để kiểm thử các hành vi quan trọng. Chỉ tách thêm project khi có lý do thực tế.

Các event chính: MessageSubmitted, ResponseStarted, TextDeltaReceived, ToolRequested, ToolStarted, ToolCompleted, TurnCompleted, TurnCancelled, TurnFailed, ConnectivityChanged, ReminderDue, FocusChanged.

Mỗi lượt có turn ID và cancellation token; event từ lượt cũ không được ghi đè mặt hoặc nội dung lượt mới.

## 6. Hội thoại và tích hợp AI

1. Lưu câu người dùng và tạo lượt trạng thái pending.
2. Lấy ngữ cảnh trong giới hạn token cấu hình; không gửi toàn bộ lịch sử vô hạn. MVP dùng các tin gần nhất, cho biết khi một cuộc hội thoại quá dài.
3. Gọi provider bất đồng bộ, chuyển sang thinking nếu chờ lâu.
4. Gom delta để cập nhật UI khoảng 30–50 ms/lần; không render lại toàn bộ lịch sử mỗi token.
5. Chỉ thực thi tool khi function call đã nhận đủ và kiểm tra thành công. Delta JSON đang nhận không phải lệnh hoàn chỉnh.
6. Lưu kết quả công cụ, gửi lại provider nếu cần câu kết luận; biểu cảm hoàn thành dựa trên kết quả thật.
7. Khi hoàn tất, dừng, lỗi hoặc timeout: lưu trạng thái đúng và giải phóng tác vụ. Phản hồi dở được giữ với nhãn tương ứng.

MVP chỉ một lượt hoạt động trong một cuộc hội thoại. Khi gửi tiếp lúc đang xử lý, UI yêu cầu dừng lượt hiện tại hoặc chờ; chưa làm hàng đợi nhiều agent.

Xử lý riêng: key không hợp lệ, không có quyền model, quota/rate limit, lỗi mạng, timeout và nội dung bị provider chặn. Thử lại có giới hạn cho yêu cầu đọc; không tự lặp thao tác đã có side effect hoặc đã nhận delta mà không xác định được trạng thái.

Giới hạn đề xuất ban đầu: tối đa 4 vòng tool trong một lượt, timeout provider cấu hình được, có nút dừng luôn nhìn thấy. Chọn model và giới hạn token sau khi đo trên khoảng 20 tình huống tiếng Việt đã thống nhất.

Không tự động hóa website Gemini để vận hành ứng dụng. Trao đổi trên web với Gemini phục vụ phản biện thiết kế; app dùng API được cấu hình riêng.

## 7. Công cụ Windows và chính sách thực thi

| Công cụ | Đầu vào | Hành vi và kiểm soát |
|---|---|---|
| open_app | app_id | Tra cấu hình local sang đường dẫn .exe đã chọn; model không truyền đường dẫn hay chuỗi lệnh tùy ý |
| open_folder | folder_id | Chỉ mở thư mục người dùng đã thêm, kiểm tra còn tồn tại |
| create_reminder | title, thời điểm rõ ràng | Kiểm tra giờ tương lai, múi giờ và nội dung; hiện giờ tuyệt đối trong thẻ kết quả |
| list_reminders | Bộ lọc đơn giản | Đọc lời nhắc của ứng dụng |
| snooze_reminder | reminder_id, số phút | Kiểm tra ID và khoảng thời gian hợp lệ |
| dismiss_reminder | reminder_id | Đánh dấu đã xử lý, không xóa vĩnh viễn |
| start_focus / stop_focus | Số phút hoặc session_id | Một phiên tập trung tại một thời điểm |

Mọi thao tác đều có đường dùng trực tiếp qua UI để không phụ thuộc AI. Cấu hình app gồm ID, tên, alias, executable path và đối số cố định do người dùng thiết lập; không mở rộng đối số từ model. Giai đoạn đầu chỉ hỗ trợ .exe Win32 và thư mục; shortcut, UWP và URI đặc biệt để sau.

Yêu cầu mở một app đã cấu hình, hoặc tạo một lời nhắc có giờ rõ ràng, được thực hiện ngay và hiện kết quả; không hỏi xác nhận lặp vô ích. Nếu thiếu hoặc mơ hồ, hỏi đúng thông tin còn thiếu. Lệnh ngoài phạm vi được giải thích ngắn gọn.

Ghi ToolExecution theo turn ID, tool-call ID và trạng thái. Nếu provider gửi lại cùng call ID, trả kết quả đã có. Sau crash, tác vụ launch đang dở được đánh dấu unknown và không tự mở lại. Chỉ báo đã gửi yêu cầu mở khi Windows chấp nhận launch; không khẳng định cửa sổ đã sẵn sàng nếu chưa quan sát được.

## 8. Dữ liệu và lưu trữ

Thư mục dữ liệu đề xuất: `%LOCALAPPDATA%\MimoAssistant`. Dữ liệu chạy thực không nằm trong Git.

| Thành phần | Trường chính |
|---|---|
| Conversations | id, title, created_at_utc, updated_at_utc |
| Messages | id, conversation_id, turn_id, role, text, status, created_at_utc |
| ToolExecutions | id, turn_id, tool_call_id, name, validated_args, status, result, timestamps |
| Reminders | id, title, due_at_utc, timezone_id, status, created_at_utc |
| ReminderOccurrences | occurrence_id, reminder_id, due_at_utc, delivery_state, presented_at_utc, acknowledged_at_utc |
| FocusSessions | id, started_at_utc, ends_at_utc, status |
| AllowedTargets | id, kind, name, aliases, target_path, fixed_arguments, enabled |
| SchemaVersion | migration version |

Đặt unique constraint cho tool-call ID trong phạm vi lượt và occurrence ID. Ghi database bằng transaction ở các thay đổi cần nguyên tử. Sao lưu trước migration và kiểm tra rollback/khôi phục bằng fixture; không ghi dữ liệu giả đè lên dữ liệu thật.

JSON settings lưu vị trí, màn hình, kích thước, phím tắt, chuyển động, cách xưng hô và provider/model ID. API key lưu riêng qua cơ chế bảo vệ theo tài khoản Windows; không lưu trong settings hoặc log. Bảo vệ API key không đồng nghĩa toàn bộ SQLite được mã hóa: UI và tài liệu cần nói đúng phạm vi.

Có mở thư mục dữ liệu, xuất hội thoại và xóa lịch sử qua UI. Log kỹ thuật không ghi API key, toàn bộ prompt hoặc nội dung chat theo mặc định; giới hạn dung lượng và số file.

## 9. Lời nhắc, sleep và restart

MVP hỗ trợ một lần: “sau 20 phút” hoặc một ngày/giờ cụ thể. Hiển thị theo múi giờ người dùng cấu hình, khởi điểm Asia/Saigon; lưu thời điểm UTC và timezone ID để không mất ý nghĩa thời điểm.

- Lưu lời nhắc và occurrence trong cùng transaction trước khi báo tạo thành công.
- Scheduler đọc database khi app mở, wake, thời gian hệ thống thay đổi và theo nhịp kiểm tra; không dựa duy nhất vào timer trong RAM.
- Bộ đếm ngắn khi app đang chạy dùng đồng hồ đơn điệu để tránh sai khi chỉnh giờ; lời nhắc theo giờ lịch dùng thời điểm UTC đã lưu.
- Đến hạn, chuyển occurrence sang trạng thái ready một cách nguyên tử, rồi đưa vào danh sách thông báo bền vững. Thông báo dùng occurrence ID ổn định để thay thế thay vì tạo nhiều bản sao nếu nền tảng hỗ trợ.
- Khi crash giữa ghi trạng thái và hiển thị, recovery tìm ready chưa được xử lý và phục hồi thông báo. Không tuyên bố bảo đảm exactly-once tuyệt đối giữa database và UI.
- Gộp lời nhắc quá hạn thành một nhóm sau wake/restart; không bật liên tiếp nhiều panel. Cho xem, đánh dấu xong hoặc snooze.
- Nếu crash đúng biên hiển thị, có thể hiển thị lại cùng một thông báo theo ID; không mất lời nhắc và không tạo hai mục trong danh sách.
- Dismiss giữ dấu vết; snooze tạo occurrence mới. Không dùng pending → triggered đơn thuần rồi bỏ qua mọi triggered khi mở lại, vì có thể mất lời nhắc chưa từng hiển thị.
- Focus dùng mốc kết thúc bền vững; khi mở lại, phiên đã quá hạn được báo hoàn tất, phiên còn hạn được tiếp tục.

Khi app thoát hẳn hoặc máy tắt, MVP không có dịch vụ đánh thức máy. Lời nhắc được báo khi app hoạt động trở lại. Windows có thể chặn toast theo cài đặt hệ thống; app phải giữ mục nhắc trong danh sách và có thông báo nội bộ dự phòng.

## 10. Lộ trình, đầu ra và cổng nghiệm thu

Ước lượng cho một lập trình viên có kinh nghiệm, làm liên tục: **18–26 ngày công cho MVP**, cộng **20–30% dự phòng**, tương đương khoảng **5–7 tuần làm việc**. Đây là ước lượng lập kế hoạch, không phải cam kết ngày hoàn thành. Thời gian lựa chọn thiết kế, quyền truy cập API và kiểm thử trên máy khác có thể làm thay đổi lịch.

| Mốc | Thời lượng | Công việc chính | Đầu ra / điều kiện qua mốc |
|---|---|---|---|
| P0 — Chốt prototype kỹ thuật | 1–2 ngày | Thiết lập worktree, solution, cửa sổ trong suốt, mascot mẫu; đo nền ban đầu | Kéo được mascot, nền không che ứng dụng, không cướp focus; kiểm tra DPI 100/150% |
| P1 — Bộ mặt MIMO | 2–3 ngày | Renderer theo lớp, 12 pose đầu, easing, blink, preview; hoàn thiện đủ 32 pose | Giữ đúng nhận diện, đọc được ở 96/160/256 DIP; không giật khi đổi pose; có giảm chuyển động |
| P2 — Khung desktop | 2–3 ngày | Chat panel mẫu, tray, menu, phím tắt, cài đặt vị trí, đa màn hình | Ẩn/gọi lại được; không mất nhân vật khi rút màn hình; restart giữ cấu hình |
| P3 — Chat AI thật | 3–4 ngày | Gemini adapter, streaming, stop, timeout, lịch sử, context budget | Chat tiếng Việt và lưu được; lỗi key/quota/mạng rõ ràng; event cũ không ghi đè lượt mới |
| P4 — Mở app/thư mục | 2–3 ngày | Cấu hình allowlist, tool schema, validation, kết quả, chống gọi trùng | Chạy đúng app đã chọn; từ chối target ngoài danh sách; không mở lại do retry tự động |
| P5 — Nhắc việc/tập trung | 3–4 ngày | Scheduler bền vững, UI trực tiếp, tool chat, recovery sau sleep/restart | Không mất mục nhắc; gộp quá hạn; snooze đúng; bài kiểm tra crash không tạo trùng occurrence |
| P6 — Ổn định và UX | 3–4 ngày | Onboarding, bảo vệ key, xuất/xóa lịch sử, bàn phím, reduced motion, đo hiệu năng | Chạy phiên dài, xử lý lỗi và dữ liệu ổn định; đạt bộ kiểm tra nghiệm thu |
| P7 — Đóng gói dùng thử | 2–3 ngày | Publish Release x64, bản ZIP self-contained, hướng dẫn, kiểm thử máy sạch | Chạy trên tài khoản Windows khác không cần SDK; cài mới/nâng cấp giữ dữ liệu; ghi hạn chế đã biết |

**Điểm duyệt hình thức:** sau P1/P2, chạy prototype chuyển động và panel giả, cho người dùng chọn mức glow, viền, kích thước và nhịp animation. Tiếp tục các phần độc lập như storage trong lúc chờ phản hồi; chưa chỉnh tràn lan lại thiết kế đã chọn.

**Điểm dùng thử chức năng:** sau P5, dùng mỗi ngày trong các phiên thực tế trước khi mở rộng voice.

Đường phụ thuộc: P0 → P1/P2 → P3 → P4/P5 → P6 → P7. P5 có thể phát triển độc lập với AI qua UI trực tiếp, rồi ghép tool ở cuối. Bảng thể hiện tổng ngày công tuần tự, không giả định tự chia đôi thời gian khi có người thứ hai.

## 11. Backlog ưu tiên

P0 trong cột ưu tiên nghĩa là việc chặn MVP, khác với tên mốc P0 ở bảng lộ trình.

| ID | Ưu tiên | Việc | Phụ thuộc | Hoàn thành khi |
|---|---|---|---|---|
| SET-01 | P0 | Solution, cấu hình build/test, worktree | Không | Build Release và test mẫu hạ tầng chạy được |
| WIN-01 | P0 | Cửa sổ mascot trong suốt, kéo thả | SET-01 | Không che vùng ngoài mascot, không tự lấy focus |
| AVA-01 | P0 | Renderer và pose data MIMO | WIN-01 | 12 pose cốt lõi giữ tỷ lệ nhất quán |
| AVA-02 | P0 | Blink, easing, ưu tiên trạng thái | AVA-01 | Stream event giả không làm reset animation |
| AVA-03 | P1 | Đủ 32 pose, trang preview | AVA-01 | Đối chiếu đủ 32 key từ danh mục |
| WIN-02 | P0 | Tray, phím tắt, panel và đa màn hình | WIN-01 | Có thể ẩn/gọi lại và phục hồi vị trí |
| DATA-01 | P0 | SQLite, migration, settings | SET-01 | Mở lại dữ liệu và migration fixture thành công |
| AI-01 | P0 | Gemini adapter + lỗi + hủy | DATA-01 | Streaming thật, stop và lỗi có trạng thái đúng |
| CHAT-01 | P0 | Panel chat, hội thoại, context limit | WIN-02, AI-01 | Không lag khi nhận chữ, có lưu phản hồi dở |
| FACE-01 | P0 | Ghép event ứng dụng với biểu cảm | AVA-02, CHAT-01 | Không có success giả hoặc speaking khi chỉ chat chữ |
| TOOL-01 | P0 | Allowlist và launcher | DATA-01 | Model không điều khiển path/arguments tự do |
| TOOL-02 | P0 | Function call, tool result, chống trùng | AI-01, TOOL-01 | Cùng call ID không thực thi lại |
| REM-01 | P0 | Tạo/xem/snooze/dismiss lời nhắc | DATA-01 | Dùng qua UI không cần AI |
| REM-02 | P0 | Delivery/recovery và nhóm quá hạn | REM-01 | Qua bài thử sleep, restart và crash biên hiển thị |
| FOCUS-01 | P1 | Phiên tập trung bền vững | REM-01, AVA-02 | Tiếp tục hoặc kết thúc đúng sau restart |
| TOOL-03 | P0 | Ghép lời nhắc/tập trung với chat | TOOL-02, REM-02 | Hiện giờ cụ thể, hỏi lại khi mơ hồ |
| UX-01 | P0 | Onboarding, key storage, dữ liệu | CHAT-01 | Dùng demo hoặc cấu hình AI; có giải thích local/cloud |
| QA-01 | P0 | Bộ kiểm thử và phiên dùng dài | Các luồng chính | Không có blocker theo mục 12 |
| REL-01 | P0 | Bản dùng thử và hướng dẫn | QA-01 | Chạy trên máy không có SDK; dữ liệu giữ khi nâng cấp |

P1 là nhóm nên có trong bản thử hoàn chỉnh; nếu cần rút lịch, có thể phát hành nội bộ sớm với 12 pose và chưa có focus. Không cắt kiểm tra launch, lưu dữ liệu hoặc recovery lời nhắc để bù lịch.

## 12. Kiểm thử và Definition of Done

### Tự động, tập trung vào hành vi dễ lỗi

- Core: ưu tiên biểu cảm, kết thúc/hủy lượt, event cũ, timeout và giới hạn vòng tool.
- Tool policy: target không tồn tại/disabled, alias trùng, đối số không hợp lệ, tool-call ID lặp, kết quả unknown sau crash.
- Nhắc việc: clock giả, giờ quá hạn, snooze, restart, nhiều occurrence đến hạn, crash giữa database và notification.
- Database: tạo schema, migration fixture, transaction rollback, xuất/xóa hội thoại và khóa duy nhất.
- Provider: parse event/delta bị chia nhỏ hoặc không hợp lệ, function call chưa đủ, lỗi quota và mạng. Dùng fixture cho CI, smoke API thật khi tích hợp/phát hành với key có sẵn.

Không viết test chỉ để chứng minh getter/setter hoặc sao chép logic renderer. Dùng kiểm tra trực quan cho hình thức và animation.

### Kiểm tra thủ công bắt buộc

| Tình huống | Điều kiện chấp nhận |
|---|---|
| 32 pose | Đủ tên và nét riêng, không méo viền, không lẫn chữ label concept vào nhân vật |
| Streaming + kéo mascot | UI tiếp tục nhận thao tác, không đứng, biểu cảm không reset theo token |
| Dừng / lỗi mạng | Dừng phản hồi UI trong mục tiêu 500 ms sau thao tác; thoát thinking, giữ nội dung dở |
| Gõ ở ứng dụng khác | Mascot và thông báo không tự chiếm focus |
| Phím tắt bị chiếm | Có báo và cho đổi; tray vẫn gọi app được |
| DPI / màn hình | Windows 11, 100/125/150/200%, một và hai màn hình; rút màn hình không mất widget |
| Sleep / restart | Phục hồi lời nhắc và focus; không lặp nhiều mục cho cùng occurrence |
| Crash khi thông báo | Có thể hiện lại cùng ID nhưng không mất lời nhắc hoặc tạo bản ghi trùng |
| Provider sai cấu hình | Thông báo đủ rõ, không lộ key, chuyển lại chế độ cấu hình được |
| Bản phát hành | Chạy trên tài khoản/máy không có SDK, không yêu cầu admin cho luồng chính |
| Phiên dài | Dùng ít nhất 2 giờ với chat, kéo thả, ẩn/hiện; không crash hoặc tăng bộ nhớ liên tục |

Mục tiêu hiệu năng ban đầu, đo trên máy Windows 11 x64 được ghi cấu hình: mở panel ≤200 ms khi app đã chạy; khởi động ấm ≤3 giây; CPU idle trung bình <1% trong 5 phút; private working set mục tiêu ≤150 MB khi panel đóng; animation hướng tới 60 fps khi hiển thị và giảm/tắt tick khi ẩn. Đây là mục tiêu cần đo, chưa phải kết quả; nếu không đạt, ưu tiên sửa tick, allocation và transparency trước khi đổi framework.

Không đặt SLA thời gian trả lời model khi chưa đo mạng và model. Ghi riêng thời gian đến token đầu, tốc độ chữ và thời gian tool; không trộn chúng với độ trễ UI.

### Điều kiện hoàn thành toàn MVP

- Build Release và các bài test phù hợp pass.
- Các luồng chính đi qua end-to-end, kể cả lỗi và recovery.
- Không còn lỗi chặn dùng: mất lời nhắc, chạy app ngoài allowlist, mất vị trí không gọi lại được, lộ key hoặc treo UI.
- Có bản dùng thử, phiên bản, ghi chú phát hành, hướng dẫn và hạn chế được ghi đúng.
- Các thay đổi code đã commit trong nhánh feature và verify trước khi merge theo AGENTS.md.

## 13. Git và cách chia đợt triển khai

Repository thực tế hiện tại là `D:\CODE\WORK\Windows\Assistant`, nhánh main. Có đăng ký worktree cũ ở `D:\CODE\WORK\Windows\.worktrees\feat-windows-app` được Git báo prunable; không dùng lại đường dẫn đó hoặc tự dọn khi chưa xác định dữ liệu/nhánh cũ.

Khi bắt đầu viết code, tạo worktree mới trong `.worktrees/` của repository hiện tại. Đề xuất lần lượt:

1. `codex/mimo-foundation`: SET-01, WIN-01, AVA-01/02, prototype và kiểm tra nền.
2. `codex/mimo-desktop-ui`: hoàn thiện 32 pose, panel, tray, vị trí, phím tắt, settings nền.
3. `codex/mimo-chat`: database, provider, hội thoại, lịch sử, điều phối biểu cảm.
4. `codex/mimo-tools`: launcher, allowlist, function call.
5. `codex/mimo-reminders`: lời nhắc, focus, recovery, ghép chat.
6. `codex/mimo-release`: onboarding, ổn định, đóng gói.

Mỗi nhánh xuất phát từ main đã tích hợp đợt trước; mỗi đợt có DoD ở backlog. Build/test trước merge; commit gọn; chỉ xóa worktree khi sạch và đã tích hợp. Bộ ảnh và video hiện còn untracked; khi cần đưa tài liệu vào commit, chọn đúng file liên quan, không dùng `git add .` để gom cả Data ngoài ý muốn.

Tài liệu kế hoạch này không scaffold code, không thay branch, không sửa SDK và không tự merge. Khi triển khai foundation, kiểm tra lại phạm vi trước khi bắt đầu worktree.

## 14. Voice sau MVP

Ước lượng riêng: 5–8 ngày công cho bản push-to-talk cơ bản, chưa gồm hội thoại full-duplex nâng cao.

1. Chọn thiết bị, giữ phím để thu, chỉ báo thu thật và hủy ngay khi nhả/dừng theo luồng thiết kế.
2. Đo STT tiếng Việt với tên app và từ chuyên ngành, có bản transcript sửa được trước gửi nếu cần.
3. TTS theo câu, queue âm thanh, dừng phát bằng nút/hotkey.
4. Pose speaking và miệng hoạt động theo âm thanh thực, không theo text delta.
5. Lỗi thiết bị, chuyển tai nghe, mất mạng và tự thu tiếng loa phải có cách xử lý rõ.

Wake word, thu liên tục, khử vọng nâng cao và ngắt lời tự nhiên cần một đợt đánh giá riêng; không tính gộp vào 5–8 ngày trên.

## 15. Demo chấp nhận sản phẩm

Một demo khoảng 90 giây sau khi có MVP:

1. 0–30 giây: gọi MIMO, xem thay đổi nét mặt, hỏi tiếng Việt, nhận chữ streaming và dừng được.
2. 30–60 giây: yêu cầu mở ứng dụng đã cấu hình, xem kết quả thật; thử một app ngoài danh sách để thấy phản hồi đúng giới hạn.
3. 60–90 giây: tạo nhắc việc rõ giờ, mở danh sách; dùng kịch bản recovery chuẩn bị trước để cho thấy mục quá hạn vẫn tồn tại sau khởi động lại.

Không thay kết quả thật bằng animation báo thành công. Demo recovery dùng môi trường thử nghiệm, không chỉnh giờ hệ thống trên máy làm việc chỉ để quay demo.

## 16. Nguồn tham khảo

Đọc để lấy cơ chế phù hợp; không mặc định sao chép toàn repo hoặc asset.

- [WPF overview — Microsoft](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/): đồ họa vector, animation, XAML và nền Windows.
- [Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/): SQLite provider cho .NET.
- [Gemini text generation](https://ai.google.dev/gemini-api/docs/text-generation): tích hợp và hội thoại; xác minh lại model/API lúc bắt đầu code.
- [Gemini function calling](https://ai.google.dev/gemini-api/docs/function-calling): function call và vòng trả kết quả công cụ.
- [AIRI](https://github.com/moeru-ai/airi): nhân vật AI và cách tách các thành phần hội thoại/avatar.
- [Open-LLM-VTuber](https://github.com/Open-LLM-VTuber/Open-LLM-VTuber): voice, biểu cảm và desktop pet; tham khảo cho giai đoạn sau.
- [VPet](https://github.com/LorisYounger/VPet): desktop pet và cấu trúc thư viện WPF.
- [BongoCat](https://github.com/ayangweb/BongoCat): tương tác mascot trên desktop.

Các nguồn GitHub đã được tham khảo ở bước lên ý tưởng trước; chưa build hoặc kiểm chứng hiệu năng của chúng. Kế hoạch kỹ thuật và ước lượng trong tài liệu là đề xuất của dự án, không phải cam kết từ các nguồn trên. Có thể nhờ Gemini phản biện khi cần quyết định mới; không có thêm cuộc trao đổi Gemini trong lần lập kế hoạch này.
