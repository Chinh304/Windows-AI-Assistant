# MIMO — Bộ tham khảo 32 biểu cảm

Ngày: 06/12/2026 · Phiên bản: 1 · Trạng thái: concept tĩnh

Mục tiêu: mở rộng nhân vật MIMO đã được chọn thành 32 biểu cảm có mã, tên và ngữ cảnh sử dụng. Hoàn thành khi có bốn bảng ảnh, mẫu gốc, danh mục và trang tổng hợp mở ngoại tuyến.

## Xem bộ ảnh

Mở **index.html** trong trình duyệt. Mỗi bảng có 8 mặt: đọc từ trái sang phải, hàng trên rồi hàng dưới. Nhấn ảnh để mở kích thước gốc.

- [Mẫu MIMO đã chọn](images/00-approved-reference.png)
- [Biểu cảm cơ bản — 01–08](images/01-core.png)
- [Sắc thái cảm xúc — 09–16](images/02-emotions.png)
- [Trạng thái tương tác — 17–24](images/03-interaction.png)
- [Nghỉ ngơi và tập trung — 25–32](images/04-rest-and-focus.png)
- [Danh mục JSON](expressions.json)
- [Prompt tạo ảnh](generation-prompts.json)

## Nhận diện

Viền vuông bo tròn màu kem ngà, mặt gần đen, mắt và miệng vàng hổ phách ấm, hai nét má nhỏ mỗi bên. Chính diện, không thêm thân, tay chân hoặc phụ kiện. Mắt, mí, lông mày và miệng tạo biểu cảm; giữ hình dáng viền nhất quán. Tạo bằng ImageGen tích hợp, dùng mẫu MIMO đã chọn làm tham chiếu.

## Danh mục

| ID | Khóa | Tên | Đặc điểm | Khi dùng |
|---|---|---|---|---|
| 01 | neutral | Bình thường | Hai mắt dọc, miệng ngang nhỏ. | Trạng thái chờ. |
| 02 | smile | Mỉm cười | Mắt dọc mềm, miệng cười nhỏ. | Chào hỏi, trả lời thân thiện. |
| 03 | happy | Vui vẻ | Hai mắt cong thành vòm, miệng cười. | Phản hồi tích cực. |
| 04 | laugh | Cười lớn | Mắt ><, miệng mở rộng. | Câu đùa, khoảnh khắc vui. |
| 05 | wink | Nháy mắt | Một mắt mở, một mắt nhắm, miệng lệch nhẹ. | Lời nhắn vui nhẹ, không lạm dụng. |
| 06 | curious | Tò mò | Hai mắt nhìn lệch lên, miệng nhỏ. | Mời người dùng nói thêm. |
| 07 | surprised | Ngạc nhiên | Mắt tròn lớn, miệng chữ O. | Thông tin bất ngờ. |
| 08 | confused | Bối rối | Mắt cao thấp khác nhau, miệng gợn. | Chưa hiểu rõ yêu cầu. |
| 09 | sad | Buồn nhẹ | Mắt cụp, miệng cong xuống. | Sắc thái câu trả lời buồn; không gán tâm trạng người dùng. |
| 10 | empathetic | Cảm thông | Mắt dịu, mày nghiêng vào trong, miệng nhỏ. | Câu trả lời chia sẻ, đồng cảm. |
| 11 | worried | Lo lắng | Mày nhíu nhẹ, mắt mở, miệng xéo. | Thể hiện sự thận trọng. |
| 12 | embarrassed | Ngượng ngùng | Mắt nhìn xuống, má đậm hơn, cười khép. | Khi nhận lời khen. |
| 13 | proud | Tự hào | Mắt híp tự tin, miệng cười một bên. | Ăn mừng tiến độ có thật. |
| 14 | excited | Háo hức | Mắt sáng có điểm lóe, miệng mở cười. | Bắt đầu một hoạt động vui. |
| 15 | affectionate | Trìu mến | Mắt hình tim, miệng cười mềm. | Phong cách thân mật nếu người dùng bật. |
| 16 | grateful | Biết ơn | Mắt nhắm cong nhẹ, miệng cười nhỏ. | Cảm ơn người dùng. |
| 17 | attentive | Chú ý | Hai mắt mở thẳng, miệng ngang nhỏ. | Panel mở; không có nghĩa micro đang thu. |
| 18 | thinking | Suy nghĩ | Mắt lệch lên, một mày nâng, miệng xéo. | Đang chờ xử lý; chỉ bật từ trạng thái ứng dụng. |
| 19 | processing | Đang xử lý | Mắt là ba chấm ở mỗi bên, miệng ngang. | Đang chạy tác vụ; dùng chuyển động chấm khi triển khai. |
| 20 | speaking | Đang nói | Mắt bình thường, miệng mở tròn dọc. | Chỉ dùng khi thực sự phát âm thanh. |
| 21 | explaining | Giải thích | Một mày nâng nhẹ, miệng mở ngang. | Trình bày nội dung trong chat. |
| 22 | success | Hoàn thành | Mắt cong vui, một nét tích nhỏ gần má. | Chỉ hiện khi công cụ báo thành công. |
| 23 | error | Có lỗi | Hai mắt chữ X mềm, miệng buồn nhỏ. | Tác vụ lỗi; luôn có mô tả lỗi bằng chữ riêng. |
| 24 | disconnected | Mất kết nối | Mắt nét đứt, miệng ngang. | Mất mạng hoặc không kết nối được dịch vụ. |
| 25 | sleepy | Buồn ngủ | Mắt khép một nửa, miệng nhỏ. | Chế độ nghỉ do người dùng chọn. |
| 26 | asleep | Ngủ | Mắt nhắm thành hai nét, miệng nhỏ. | Chế độ ngủ; không báo ứng dụng đang lỗi. |
| 27 | waking | Vừa thức dậy | Một mắt hé, một mắt nhắm, miệng nhỏ. | Chuyển từ chế độ ngủ sang hoạt động. |
| 28 | yawning | Ngáp | Mắt nhắm, miệng O lớn. | Animation nghỉ ngắn tùy chọn. |
| 29 | focused | Tập trung | Mắt hẹp thẳng, miệng ngang. | Phiên tập trung do người dùng bật. |
| 30 | determined | Quyết tâm | Mày nghiêng vào trong, mắt mở, cười chắc. | Bắt đầu mục tiêu người dùng đặt. |
| 31 | bored | Chán nhẹ | Mắt rũ ngang, miệng lệch. | Chỉ là biểu cảm tùy chọn; không trách người dùng vắng mặt. |
| 32 | playful | Tinh nghịch | Một mắt nheo, một mắt mở, lè lưỡi nhỏ. | Tương tác vui khi người dùng cho phép. |

## Gợi ý chuyển động

- Tách trạng thái thực của ứng dụng, sắc thái câu trả lời và chuyển động nền. Không đổi mặt theo từng token hoặc reset nháy mắt khi nhận đoạn chữ mới.
- Thử giữ sắc thái khoảng 1,5–2 giây, chuyển nhẹ rồi điều chỉnh sau khi dùng thực tế. Lỗi và hủy phải phản hồi kịp thời.
- `attentive` là chú ý khi panel mở, không có nghĩa micro bật. `speaking` chỉ dùng khi thực sự phát âm thanh. Khi có thu âm, bổ sung chỉ báo micro riêng.
- `success`, `error`, `disconnected` phải lấy từ trạng thái thực của ứng dụng. Có chữ mô tả khi lỗi, không chỉ đổi mặt.
- Sắc thái của nhân vật không phải kết luận về tâm trạng người dùng. Các biểu cảm trìu mến, chán, ngáp là tùy chọn; không dùng để gây áp lực khi người dùng vắng mặt.
- Hỗ trợ giảm chuyển động và ẩn mascot. Thử khả năng đọc mắt, miệng ở kích thước widget nhỏ và các mức DPI Windows.

## Phạm vi sử dụng

Đây là bốn bảng tham khảo tĩnh, chưa phải sprite sheet, rig, ảnh alpha riêng từng mặt hoặc animation dùng trực tiếp. Ảnh AI có thể khác nhẹ về nét; khi dựng vector hoặc rig cần chuẩn hóa viền, vị trí mắt và độ dày nét theo mẫu đã chọn. Bộ 32 có chủ đích bao gồm lại một số biểu cảm cơ bản từ mẫu gốc để danh mục đầy đủ.
