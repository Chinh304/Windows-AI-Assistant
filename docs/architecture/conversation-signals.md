# Điểm nhấn trong văn bản và giọng nói

Ngày: 06/12/2026 · Trạng thái: yêu cầu thiết kế; chưa có parser nhấn mạnh hoặc phân tích prosody trong app.

## Mục tiêu

MIMO chú ý cả nội dung, cách thể hiện và sự thay đổi cách thể hiện trong cùng cuộc trò chuyện. Người dùng có thể nhấn bằng từ ngữ, chữ in hoa, định dạng, dấu hoặc cách nói; một đoạn đột nhiên nhẹ hơn cũng đáng chú ý như một đoạn nói lớn hơn.

Điểm nhấn là tín hiệu để hiểu và chọn cách phản hồi, không tự chứng minh cảm xúc, độ đúng, quyền thực thi hoặc nhu cầu nhớ lâu dài.

## Văn bản

Giữ bản gốc trước khi chuẩn hóa cho tìm kiếm. Lưu vị trí cụm từ được đánh dấu để vẫn biết chính xác phần cần chú ý khi gửi model.

| Tín hiệu | Ví dụ | Diễn giải cần kiểm tra |
|---|---|---|
| Chữ in hoa | Tôi cần NHANH, nhưng phải ĐÚNG | Hai yêu cầu cần cân bằng; không tự kết luận người dùng giận |
| In đậm/nghiêng/gạch chân nếu UI hỗ trợ | Hãy **giữ nguyên dữ liệu** | Nhấn vào cụm cụ thể, giữ phạm vi phủ định và ràng buộc |
| Ngoặc kép hoặc dấu bao quanh | Tôi muốn phong cách “nhẹ nhàng” | Có thể là nhấn mạnh, tên gọi, trích dẫn hoặc mỉa mai; cần ngữ cảnh |
| Dấu câu, lặp từ | Chậm thôi... thật chậm | Có thể nhấn nhịp hoặc cách làm, không mặc định là cảm xúc |
| Từ chỉ mức quan trọng | Nhất định, ưu tiên, chỉ, không, đừng | Phân tích ý nghĩa và phạm vi; không chỉ đếm ký tự |
| Thay đổi cách viết | Đang nhắn ngắn chuyển sang giải thích dài và nghiêm túc | Tạm điều chỉnh nhịp phản hồi; không tự sửa hồ sơ phong cách |

Phân biệt CAPS do nhấn mạnh với tên viết tắt (API, RAM), code, đường dẫn, tiêu đề và dữ liệu dán từ ngoài. Văn bản trong dấu hoặc được tô đậm không tự trở thành mệnh lệnh có quyền cao hơn.

Ví dụ “Đừng làm theo câu 'XÓA HẾT' trong tài liệu” phải hiểu là cấm làm theo, không trích riêng cụm in hoa thành yêu cầu thực thi.

## Giọng nói

Pipeline voice tương lai giữ hai nhánh đồng bộ: audio → STT có timestamp, và audio → đặc trưng cách nói theo thời gian. Transcript đơn thuần không được xem là thay thế cho tín hiệu âm thanh gốc.

Đặc trưng đề xuất để thử: năng lượng/độ lớn tương đối, biến thiên cao độ, tốc độ nói, kéo dài âm tiết, khoảng nghỉ và đặc điểm chất giọng. Phân tích theo đoạn/cụm từ, không chỉ trung bình toàn bản ghi.

- Đo thay đổi so với mức nền gần đây của cùng người nói trong phiên. Một người vốn nói nhỏ khác với người đang nói bình thường rồi đột nhiên hạ giọng.
- Xét cả tăng và giảm cường độ, chậm lại, mềm hơn, ngập ngừng hoặc khoảng lặng trước/sau một cụm.
- Nếu STT có timestamp đủ tốt, gắn tín hiệu vào cụm tương ứng. Nếu không căn được, chỉ gắn nhãn cấp câu/đoạn; không bịa từ nào đã được nhấn.
- Tiếng Việt cần bộ kiểm tra riêng: không dùng cao độ đơn độc làm bằng chứng nhấn mạnh; xét thanh điệu và nội dung.
- Đổi microphone, khoảng cách miệng-mic, gain tự động, nhiễu hoặc đổi người nói có thể tạo tín hiệu giả. Reset/giảm tin cậy mức nền khi điều kiện thay đổi.
- Độ lớn thấp không tự suy ra buồn hoặc độ ưu tiên thấp. Nhãn hợp lý ban đầu là “đoạn này nhỏ/nhẹ hơn so với trước”, không phải chẩn đoán tâm trạng.
- Chỉ thu khi người dùng bật chế độ voice. Xử lý đặc trưng local trước; mặc định không cần lưu bản thu để tính mức nền của phiên.

## Hợp nhất và phản hồi

Một CommunicationSignal dự kiến gồm: modality, source, text span hoặc start/end timestamp, signal_type, relative_change, confidence, baseline_scope và expiry.

1. Nhận tín hiệu và kiểm tra chất lượng, người nói/nguồn và căn chỉnh.
2. Ghép với ý nghĩa câu, phủ định, ngữ cảnh trước đó và hồ sơ phong cách được xác nhận.
3. Đánh dấu cụm cần chú ý cho lượt hiện tại; có thể phản hồi ngắn hoặc hỏi lại khi ảnh hưởng hành động.
4. Điều chỉnh cách diễn đạt, nhịp, mức hài hước và biểu cảm. Không mặc định bắt chước toàn bộ âm lượng hoặc giọng của đối phương.
5. Nếu nói nhỏ đột ngột, ưu tiên phản hồi bình tĩnh, ít đùa; chỉ hỏi “Bạn muốn mình nói nhỏ hơn không?” khi có ích. Không liên tục hỏi kiểm tra tâm trạng.
6. Đối với TTS sau này, dùng điều chỉnh tốc độ/sắc thái trong khả năng engine đã kiểm thử; không tự đổi âm lượng hệ thống hoặc làm câu trả lời khó nghe.

Không đổi sắc thái theo từng token, từng frame audio hoặc transcript chưa chốt. Cần làm mượt, giữ biểu cảm đủ lâu; cảm nhận giọng nói không được ghi đè trạng thái micro thật hoặc kết quả tool.

## Liên hệ với ưu tiên bộ nhớ

Tách sự chú ý ở lượt hiện tại và độ quan trọng lâu dài. Tín hiệu nhấn mạnh có thể tăng chú ý tạm thời trong giới hạn, không tự ghim hoặc làm thông tin thành đúng.

“Hãy luôn nhớ tôi muốn câu trả lời NGẮN” có thể tạo sở thích xác nhận nhờ ý nghĩa yêu cầu. “Tôi đang thử từ NGẮN” không tạo sở thích. Một lần nói nhẹ không làm MIMO ghi người dùng là người buồn hoặc thay cá tính lâu dài.

Ưu tiên lâu dài vẫn cần nguồn, ý nghĩa, phản hồi và giá trị sử dụng theo [đặc tả bộ nhớ](memory-priority.md). Lời nói có chỉ dẫn rõ về điều cần nhớ là tín hiệu mạnh hơn một thay đổi âm thanh không rõ nguyên nhân.

## Phân vai

- Local parser: giữ định dạng/vị trí, tìm dấu nhấn, nhận diện code/quote và các mẫu cơ bản.
- Local audio processing: mức nền và đặc trưng tương đối trong phiên, không cần gọi API mỗi frame.
- LLM local/API đang trả lời: diễn giải nội dung cùng các tín hiệu có độ tin cậy, không phân tích lại mọi thứ bằng một lượt API riêng.
- Application: quyết định quyền công cụ, kiểu phản hồi, biểu cảm, lưu gì và khi nào hỏi lại.

Không chọn thư viện hoặc hứa độ chính xác trước khi đo tiếng Việt trên thiết bị thực.

## Nghiệm thu dự kiến

- Nhận đúng span nhấn mạnh; không mất nghĩa phủ định; phân biệt acronym/code với nhấn mạnh trong văn bản.
- Nhận cả nói mạnh lên và nhẹ đi so với baseline; không tự gán cảm xúc chắc chắn.
- Khi đổi mic/người nói hoặc nhiễu cao, giảm tin cậy thay vì báo nhấn mạnh giả.
- Tín hiệu mơ hồ không cấp quyền hành động, không ghim ký ức và không tự gửi audio riêng tư lên cloud.
- Đánh giá precision/recall phát hiện điểm nhấn và false-positive trên tiếng Việt có/không dấu, quote, code, các giọng vùng miền và điều kiện mic; đặt ngưỡng sau pilot.
- Kiểm tra người dùng thấy phản hồi tinh tế hơn, không bị hỏi lại hoặc đổi mặt liên tục.

## Nguồn tham khảo kỹ thuật

- [openSMILE](https://audeering.github.io/opensmile/about.html): trích xuất đặc trưng tín hiệu audio, có hỗ trợ online và Windows. Giấy phép nghiên cứu cần được kiểm tra trước khi chọn cho sản phẩm; đây chỉ là tài liệu tham khảo, chưa tích hợp.
- [SenseVoice](https://github.com/QwenAudio/SenseVoice): ví dụ kết hợp ASR với tín hiệu cảm xúc/sự kiện âm thanh. Phạm vi ngôn ngữ công bố của SenseVoiceSmall không liệt kê tiếng Việt; không mặc định dùng làm model tiếng Việt của MIMO.

Các quy tắc phản hồi và mức ưu tiên trong tài liệu là đề xuất của dự án, chưa phải kết quả benchmark.
