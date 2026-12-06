# Bộ nhớ MIMO — ưu tiên, suy giảm và lưu trữ

Ngày: 06/12/2026 · Trạng thái: đặc tả, chưa có chức năng tự xếp hạng hoặc loại bỏ trong app.

## Mục tiêu

Những thông tin/hội thoại thực sự được dùng nhiều và hữu ích được ưu tiên truy xuất. Những mục ít giá trị, cũ hoặc trùng lặp giảm ưu tiên, được nén hoặc lưu trữ. Tần suất là một tín hiệu, không phải bằng chứng thông tin đúng.

Đơn vị xếp hạng chính là mẩu thông tin có nguồn từ hội thoại: sở thích, quyết định, kiến thức dự án, cách giải quyết hoặc ví dụ phản hồi tốt. Không nâng toàn bộ một chat dài chỉ vì trong đó có một thông tin hay dùng.

## Bốn mức

| Mức | Nội dung | Cách xử lý |
|---|---|---|
| Được ghim | Người dùng yêu cầu luôn nhớ; thông tin được bảo vệ | Giữ ưu tiên bảo vệ, vẫn chỉ đưa vào câu trả lời khi liên quan |
| Hoạt động | Thường được dùng gần đây, có ích và còn hiệu lực | Ưu tiên tìm kiếm và cấp context |
| Ít dùng | Đúng nhưng ít được dùng, hoặc không còn liên quan thường xuyên | Giữ để tìm khi cần; có thể nén và giảm chi phí index |
| Lưu trữ | Điểm thấp, cũ hoặc được thay thế | Không đưa vào context mặc định; có thể tìm/khôi phục theo yêu cầu |

Mức ưu tiên lưu giữ và độ liên quan đến câu hỏi là hai chiều khác nhau. Một sở thích được ghim không cần xuất hiện trong mọi câu trả lời.

## Tín hiệu xếp hạng

- Tần suất hữu ích: số lần dùng thực có ý nghĩa, giới hạn đóng góp trong một phiên; nhiều lần lặp cùng một lượt không tăng điểm vô hạn.
- Độ gần đây: lần dùng hữu ích gần nhất, không chỉ lần hệ thống đọc lại.
- Phản hồi chất lượng: người dùng xác nhận, sửa, chọn câu trả lời hoặc báo không hữu ích.
- Giá trị và nguồn: yêu cầu nhớ rõ ràng, quyết định dự án đã chốt, kết quả công cụ đã xác minh.
- Tình trạng hiệu lực: còn đúng, hết hạn, bị thay thế hay mâu thuẫn chưa giải quyết.
- Chi phí và trùng lặp: ưu tiên mẩu gọn, giữ nguồn để hợp nhất an toàn.

Chưa chốt trọng số hoặc thời gian suy giảm trước benchmark. Chuẩn hóa các tín hiệu, giảm lợi ích biên của số lần lặp, thử trên dữ liệu giả lập và log được cho phép. Không dùng riêng một bộ đếm truy xuất làm điểm học.

Việc LLM tự đọc hoặc tự nhắc lại ký ức không được tính là một lần người dùng sử dụng hữu ích. Phân biệt retrieved, shown, user-reused và user-confirmed. Không nhận phản hồi không có dấu hiệu rõ ràng như sự im lặng thành nhãn tốt.

## Chu kỳ cập nhật

1. Nhận thông tin mới cùng user ID, ngữ cảnh, source ID và thời điểm.
2. Kiểm tra quyền ghi nhớ, thông tin đã tồn tại, mâu thuẫn và trạng thái xác nhận.
3. Ghi sự kiện dùng/phản hồi có ID để tránh tăng điểm do retry.
4. Tính lại ưu tiên khi có sự kiện hoặc lúc bảo trì bộ nhớ.
5. Nén/hợp nhất bản trùng, chuyển mục thấp sang lưu trữ theo chính sách được cấu hình.
6. Giữ nhật ký thay đổi và khả năng khôi phục. Chỉ xóa cứng theo yêu cầu người dùng hoặc chính sách retention riêng đã chọn.

Đây là vòng thích nghi bộ nhớ, không phải tự train lại trọng số LLM sau mỗi câu chat.

## Các trường hợp cần bảo vệ

- Lịch hẹn, báo thức đang chờ và ghi chú người dùng tạo được quản lý bằng use case riêng; không xóa vì ít được nhắc trong chat.
- Thông tin được ghim hoặc yêu cầu nhớ rõ ràng không bị loại chỉ vì lâu không dùng.
- Người dùng sửa thông tin thì bản mới được xét theo nguồn/xác nhận; bản cũ không thắng chỉ vì tần suất cao.
- Thông tin sai hoặc bị thu hồi không được giữ ở mức cao chỉ vì phổ biến.
- Cache vẫn phải qua user/context/version/expiry/verification trước khi dùng; điểm ưu tiên không vượt validator.
- Yêu cầu xóa/quên phải loại khỏi index, summary và cache dẫn xuất theo provenance; không tự học lại từ lịch sử chưa xử lý.

## Chú ý điểm nhấn giao tiếp

[Điểm nhấn văn bản/giọng nói](conversation-signals.md) được xét ở cấp cụm/câu và ngữ cảnh. Chữ in hoa, dấu hoặc đoạn nói nhẹ đột ngột có thể tăng chú ý tạm thời, nhưng không tự tăng uy tín, ghim ký ức hoặc cấp quyền công cụ. Sự chú ý trong lượt khác với độ ưu tiên lưu giữ lâu dài.

## Dữ liệu dự kiến

MemoryItems: id, user_id, kind, content, source_ids, context_id, verification_state, validity_state, pinned, priority_tier, last_useful_use_at, superseded_by.

MemoryUsageEvents: event_id, item_id, session_id, event_type, timestamp, explicit_feedback.

MemoryRevisions: revision_id, item_id, previous_version, change_reason, timestamp.

Không lưu thống kê khác người dùng chung một điểm. Các trường tổng hợp là dữ liệu dẫn xuất có thể dựng lại từ sự kiện trong retention window.

## Nếu dùng để chọn dữ liệu fine-tune

Ưu tiên ví dụ hữu ích và thường gặp sau khi duyệt đáp án, nhưng giữ một tập tình huống hiếm quan trọng để chống lệch hành vi. Dedupe/paraphrase grouping trước chia train/validation/test. Không tăng số lần lặp một mẫu chỉ để tăng độ quan trọng, và không tự đưa mọi hội thoại vào tập train.

Chưa chọn tỷ lệ lấy mẫu. Đánh giá cả nhóm thường gặp, ít gặp và hồi quy trước khi thay model. Điểm bộ nhớ không tự cấp quyền upload dữ liệu hoặc huấn luyện.

## Definition of Done khi triển khai MEM-03

- Cùng chất lượng/hiệu lực/ngữ cảnh: mục được dùng hữu ích thường xuyên có ưu tiên cao hơn.
- Một trăm lần tự truy xuất trong cùng phiên không lấn át phản hồi sửa rõ ràng của người dùng.
- Mục được ghim và lịch hẹn đang chờ không bị loại bởi suy giảm tần suất.
- Thay đổi sở thích làm invalidation bản cũ, không để điểm cao của bản cũ thắng.
- Không tái dùng cache hết hạn dù mức ưu tiên cao.
- Xem lý do xếp hạng, ghim/bỏ ghim, đưa vào lưu trữ và khôi phục được.
- Chỉ có draft chính sách thì trạng thái backlog vẫn là planned, không báo đã tự học trong app.
