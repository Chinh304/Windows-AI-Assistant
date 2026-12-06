# Ma trận yêu cầu MIMO
Ngày cập nhật: 07/12/2026. Tất cả yêu cầu được quy về kế hoạch tổng v3; trạng thái là của app, không phải mức độ viết tài liệu.

| ID | Yêu cầu đã trao đổi | Trạng thái thực | Đợt / công việc | Nghiệm thu chính |
|---|---|---|---|---|
| R01 | Thiết kế MIMO viền kem, mặt đen, mắt vàng | Đã có renderer vector F1, chưa thay thế concept PNG về độ chi tiết | F1 AVA-02 | Giữ nhận diện ở kích thước nhỏ |
| R02 | Nhiều biểu cảm và chuyển động khuôn mặt | 32 pose riêng, easing/blink/reduced motion, render tests | F1 AVA-02 | Đủ key, easing/blink không giật |
| R03 | Mascot sống trên Windows | Overlay/tray/hotkey/persistence đã có; policy multi-DPI và native tests; matrix phần cứng còn ở F8 | F1 WIN-01/02/03 | Gọi/ẩn/kéo/DPI/đa màn hình đúng |
| R04 | Trò chuyện tiếng Việt bằng văn bản | Chưa có chat thật | F4 CHAT-01 | Stream/dừng/history/error hoạt động |
| R05 | Kết hợp AI local và API | Có policy/interface; adapter chưa có | F4/F5 AI-LOCAL-01/AI-CLOUD-01/ROUTE-02 | Route theo task/rights/health/freshness |
| R06 | Câu quen trả lời nhanh, câu khó dùng API | Cache policy đã có; retrieval/model chưa có | F5 CACHE-01/FRESH-01 | Cache đúng user/context/TTL; câu mới đơn giản không bắt buộc API |
| R07 | Ghi nhớ thông tin và sở thích | Chưa có memory pipeline | F2/F4 MEM-01/MEM-04 | Có source, sửa/quên và áp dụng lại |
| R08 | Nhận biết thói quen và đề xuất hữu ích | Mới đặc tả | F7 MEM-02/FEEDBACK-01 | Candidate có bằng chứng, tắt/sửa được |
| R09 | Ghi chú | Tạo/xem/persistence đã có | F2 NOTE-02 | Hoàn thiện CRUD/search và UI trực tiếp |
| R10 | Lập lịch, nhắc việc, báo thức/thông báo | Chưa có scheduler | F3 REM-01/02 | Lưu bền vững, báo không cần AI, recovery |
| R11 | Phiên tập trung | Chưa có | F3 FOCUS-01 | Bộ đếm/restart đúng mốc |
| R12 | Mở ứng dụng/thư mục | Chưa có executor | F6 TOOL-01/02 | Allowlist, không double execute hoặc bịa success |
| R13 | Tự học từ trao đổi/phản hồi | Mới đặc tả | F2/F4/F7 LEARN-01 | Adaptation có nguồn, regression/correction pass |
| R14 | Học phong cách nói/nhắn tin | Mới đặc tả | F7 STYLE-01/02 | Đúng xưng hô/độ dài/emoji/scope |
| R15 | Phong cách riêng và theo đối tượng/ngữ cảnh | Mới đặc tả | F7 STYLE-01 | Persona ổn định, profile riêng, context không làm rò dữ liệu |
| R16 | Ưu tiên nội dung dùng nhiều, hạ mức nội dung ít giá trị | Mới đặc tả | F2 MEM-03 | Useful use, pin/archive/restore; không giữ sai vì phổ biến |
| R17 | Chú ý từ nhấn, CAPS, định dạng và dấu | Mới đặc tả | F4 SIGNAL-TEXT-01 | Đúng span/phủ định, phân biệt quote/code/acronym |
| R18 | Trò chuyện giọng nói | Chưa có | F9 VOICE-01/02 | Push-to-talk, STT/TTS, cancel và mic thật |
| R19 | Chú ý cả giọng nhấn mạnh lẫn nhẹ đi bất thường | Mới đặc tả | F10 SIGNAL-VOICE-01 | Baseline/timestamp, chống mic/noise false positive |
| R20 | Phản hồi bằng tone/biểu cảm phù hợp | Sketch + rule demo | F1/F7/F10 STYLE-VOICE-01 | Không đổi theo frame/token, không khẳng định cảm xúc |
| R21 | Học mạng neuron khi phù hợp | Chưa train, chưa chọn recipe cuối | F12 TRAIN-01 | Có lỗi mục tiêu, dataset hợp lệ, test/export/rollback |
| R22 | Tài liệu, worktree, Git/GitHub phục vụ phát triển | Đã có nền, đang hợp nhất v3 | F0 DOC-01/02 | main sạch, commit/push, verify và docs nhất quán |

## Phân biệt các cách “học”
- Memory thích nghi: lấy thông tin đã biết vào context; không đổi weights.
- Feedback/ML: cập nhật chính sách từ nhãn/kết quả; chỉ mở model học khi có baseline.
- Fine-tune mạng neuron: cập nhật adapter/model, cần dữ liệu/compute/evaluation.
- Đề xuất “phong cách riêng” không đồng nghĩa MIMO có trải nghiệm hoặc tính cách con người.

## Tài liệu liên quan
- [Kế hoạch tổng](roadmap.md)
- [Backlog](backlog.md)
- [Cá tính và học](../architecture/personality-and-learning.md)
- [Bộ nhớ](../architecture/memory-priority.md)
- [Điểm nhấn](../architecture/conversation-signals.md)
