# Cá tính, phong cách và tự học của MIMO
Ngày: 06/12/2026 · Trạng thái: đặc tả, chưa có learning pipeline trong app.

## Cá tính và cách thể hiện
Ba lớp: persona sản phẩm ổn định, sở thích theo user/profile, và ngữ cảnh tạm thời của cuộc trò chuyện. Giữ sự rõ ràng/thân thiện của MIMO trong mọi lớp; thay xưng hô, độ dài, lượng emoji, mức đùa, ví dụ và cấu trúc theo lựa chọn phù hợp.

StylePreferences có scope, value, source, confirmation_state, updated_at và context_constraints. Ví dụ “trả lời ngắn, nhưng debug phải đủ bước” không được rút gọn thành “luôn trả lời ngắn”.

Khi soạn một bản nháp cho đối tượng khác, dùng recipient/context profile do người dùng chỉ định; không tự lấy văn phong của bản nháp làm sở thích của chủ tài khoản. V1 không gửi tin qua ứng dụng nhắn tin hoặc tự nhận danh tính từ giọng.

## Tín hiệu học
- Yêu cầu rõ: có thể cập nhật thuộc tính tương ứng, hiển thị thay đổi để sửa/hoàn tác.
- Người dùng sửa đáp án hoặc chọn cách diễn đạt: ghi feedback cùng phạm vi và kết quả.
- Lặp lại có ích ở nhiều phiên: tăng bằng chứng, không tự biến thành một sự thật chắc chắn.
- Dự đoán của model: candidate, không được gán thành user-confirmed.
- Sự im lặng, thời lượng chat hoặc số lần AI tự truy xuất: không phải nhãn thích/hữu ích.

Không mặc định hỏi xác nhận mọi thông tin nhỏ; chỉ làm rõ khi ý nghĩa/độ lâu dài/hành động cần chắc chắn. Một lựa chọn rõ đã được người dùng đưa ra không cần hỏi lại lặp.

## Vòng cập nhật
Sự kiện hợp lệ → trích xuất candidate → validate nguồn/scope/mâu thuẫn → cập nhật có version → retrieval/style policy → phản hồi → feedback → đánh giá.

Tách style hiện tại, memory lifetime priority và authority. Chữ nhấn mạnh hoặc giọng nhẹ đi chỉ có thể đổi salience ngắn hạn khi chưa có nội dung xác nhận sở thích. Không cho learned policy thay quyền cloud, allowlist, tool validation hoặc sự thật về kết quả.

## Mức học và rollout
1. Memory-based adaptation trong V1: profile/facts, correction, retrieval, pin/decay/archive.
2. Feedback-based adaptation trong V1: thống kê có kiểm soát, explicit preference và habit candidate; chạy shadow evaluation khi có đủ dữ liệu.
3. Mô hình ML nhỏ: chỉ triển khai nếu tốt hơn heuristic baseline trên dữ liệu đại diện; không dùng cold-start ít mẫu để tự hành động.
4. Fine-tune LoRA: phase sau khi có lỗi hành vi lặp, dataset hợp lệ, compute và regression gate. Không train sau mỗi câu.

Một bộ xếp hạng có học trong tương lai có thể dùng các feature gọn và feedback rõ, không bắt buộc mạng neuron sâu. Chọn thuật toán theo dữ liệu thực và khả năng đóng gói C#; hiện chưa chọn River, bandit hoặc thư viện cụ thể.

## Mục tiêu học
Tối ưu mức hữu ích, hiểu đúng, sự rõ ràng, ít phải sửa và phù hợp ngữ cảnh. Độ đúng và phong cách chấm riêng. Không thưởng vì model đồng ý mọi thứ hoặc kéo dài phiên trò chuyện.

## Thói quen
Chỉ thống kê những sự kiện trong app/nguồn được người dùng cho phép, không tự đọc mọi hoạt động Windows. Lưu giả thuyết có nguồn và thời gian; cho tắt gợi ý/sửa/quên. Một thói quen không tự tạo lịch hẹn; người dùng cần chọn hành động hoặc đã có quy tắc tự động cụ thể.

## Evaluation
So baseline prompt không có profile với prompt+memory/style trên cùng tình huống; tách test theo thời gian/hội thoại để tránh rò biến thể. Bao gồm:
- Khác ngữ cảnh, cùng user; khác user, cùng câu.
- Sở thích mới sửa thông tin cũ, kể cả bản cũ dùng thường xuyên.
- Profile đúng nhưng không liên quan thì không nhét vào câu trả lời.
- Không bịa ký ức hoặc coi quote là sở thích.
- Câu trả lời đúng nhưng phong cách chưa hợp và câu trả lời hợp phong cách nhưng sai.
- Quên/hoàn tác/invalidation summary-cache; không tái học từ dữ liệu đã thu hồi.

## Liên kết
- [Kế hoạch tổng](../planning/roadmap.md)
- [Ưu tiên bộ nhớ](memory-priority.md)
- [Điểm nhấn giao tiếp](conversation-signals.md)
