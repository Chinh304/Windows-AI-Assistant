# Hướng dẫn giao tiếp và trò chuyện với MIMO

Cập nhật: 07/12/2026 · Dành cho người sử dụng Windows AI Assistant.

**Bản hiện tại là F1: MIMO chưa có ô chat AI, chưa nghe/nói bằng giọng nói và chưa tự học.** Bạn có thể dùng mascot, tùy chỉnh biểu cảm và tạo/xem ghi chú. Những câu thoại trong phần 3–8 là mẫu tham khảo cho các đợt phát triển tiếp theo, chưa phải lệnh chạy được trong F1.

Đây là tài liệu hướng dẫn; mở file này không tự cấu hình phong cách, nạp bộ nhớ hoặc bật chức năng AI cho ứng dụng.

## 1. Bắt đầu với bản hiện tại

1. Mở `Mimo.App.exe` trong thư mục `artifacts/publish/win-x64` của dự án. Giữ các file đi kèm trong cùng thư mục.
2. Nhấp mascot hoặc nhấn **Ctrl+Alt+M** để mở/ẩn bảng điều khiển. Nếu đã đổi phím tắt, dùng tổ hợp đã lưu trong **Tùy chỉnh MIMO**.
3. Kéo mascot đến vị trí bạn muốn. Chuột phải để mở menu tùy chỉnh.
4. Trong bảng điều khiển, chọn **Biểu cảm** để thử khuôn mặt; bật **Giảm chuyển động** nếu muốn ít chuyển động hơn.
5. Đóng bảng, nhấn **Esc** hoặc chọn **Ẩn bảng** để MIMO tiếp tục chạy ở khay hệ thống. Chọn **Thoát MIMO** khi muốn dừng hẳn.

Nếu không thấy mascot, mở từ biểu tượng MIMO trong khay hệ thống, chọn hiện mascot hoặc đưa về màn hình chính. Chạy lại exe cùng profile cũng mở bảng đang có.

### Ghi chú ngay bây giờ

Mở tab **Ghi chú local**, nhập tiêu đề và nội dung, rồi nhấn **Lưu ghi chú**. Ví dụ:

```text
Tiêu đề: Cách tôi muốn MIMO trò chuyện
Nội dung:
Gọi tôi là Chinh, xưng là MIMO.
Trả lời bằng tiếng Việt, ngắn gọn trước, giải thích thêm khi tôi hỏi.
Dùng emoji vừa phải; công việc quan trọng thì trình bày rõ ràng.
```

Ghi chú được lưu trên máy và còn khi mở lại. **F1 chỉ lưu văn bản này; MIMO chưa tự đọc ghi chú để đổi cách nói chuyện.** Chức năng sửa/tìm/xóa ghi chú sẽ được bổ sung ở F2.

### Các khuôn mặt có ý nghĩa gì?

Bạn có thể thử 32 biểu cảm trong danh sách hoặc từ menu tray. Đây là phần xem thử hình dáng; chọn khuôn mặt vui, buồn, đang nói hoặc thành công không chứng minh MIMO đã nhận biết cảm xúc, phát tiếng hay hoàn tất một công việc.

Tab **Điều phối hybrid** chỉ mô phỏng cách phân chia công việc. Bật checkbox giả lập API không tạo kết nối AI.

## 2. Phân biệt chức năng hiện tại và dự kiến

| Bạn muốn làm gì? | Trạng thái |
|---|---|
| Di chuyển mascot, đổi biểu cảm, kích thước, phím tắt | Dùng được trong F1 |
| Tạo và xem ghi chú bằng giao diện | Dùng được trong F1 |
| Sửa/tìm/xóa ghi chú; xem/sửa/quên bộ nhớ cá nhân | Dự kiến F2 |
| Tạo nhắc một lần và phiên tập trung bằng giao diện | Dự kiến F3 |
| Trò chuyện bằng văn bản với AI local | Dự kiến F4 |
| Dùng AI API cho yêu cầu phức tạp hoặc tra cứu có nguồn | Dự kiến F5 |
| Yêu cầu ghi chú, nhắc việc hoặc mở ứng dụng qua hội thoại | Dự kiến F6, sau khi công cụ tương ứng đã có |
| Điều chỉnh phong cách theo người dùng, phản hồi và thói quen | Dự kiến F7; nền bộ nhớ được xây từ F2/F4 |
| Nói chuyện bằng micro, nghe trả lời, chú ý thay đổi giọng | Dự kiến F9–F10 |

Các mốc trên là kế hoạch. Xem [backlog](planning/backlog.md) để biết trạng thái mới nhất.

## 3. Cách đặt câu hỏi để MIMO hiểu rõ

**Mẫu cho giai đoạn có chat AI; chưa dùng được trong F1.**

Bạn có thể nói tự nhiên, không cần nhớ cú pháp lệnh. Khi cần kết quả cụ thể, hãy cho biết ba điều: muốn làm gì, bối cảnh và cách muốn nhận câu trả lời.

```text
MIMO, giúp tôi chia công việc hôm nay thành 3 việc ưu tiên.
Tôi còn 2 giờ và phải hoàn thành bản báo cáo trước 17 giờ.
Trả lời ngắn, mỗi việc có thời lượng dự kiến.
```

| Mục đích | Câu mẫu |
|---|---|
| Trò chuyện nhẹ nhàng | “Hôm nay tôi hơi mệt. Nói chuyện với tôi một chút, chưa cần đưa lời khuyên.” |
| Học một chủ đề | “Giải thích mạng neuron bằng một ví dụ dễ hiểu, rồi hỏi tôi một câu kiểm tra.” |
| So sánh lựa chọn | “So sánh hai phương án này theo chi phí, tốc độ và khả năng chạy offline.” |
| Tóm tắt | “Tóm tắt đoạn dưới thành 5 ý. Giữ nguyên các con số và thời hạn.” |
| Cần thông tin mới | “Hãy kiểm tra thông tin hiện tại và ghi nguồn cùng thời điểm tra cứu. Nếu chưa tra cứu được, nói rõ.” |
| Chỉ muốn trao đổi | “Tôi đang cân nhắc thôi, chưa thực hiện thao tác nào.” |

Nếu câu trả lời chưa đúng ý, tiếp tục ngay trong cuộc trò chuyện:

```text
Ngắn hơn, chỉ giữ 3 ý chính.
Giải thích kỹ hơn ý thứ hai bằng một ví dụ.
Bạn đang hiểu sai: tôi muốn đổi thời gian, không phải xóa việc đó.
Thông tin vừa rồi chỉ áp dụng cho hôm nay.
```

## 4. Yêu cầu MIMO làm việc

**Mẫu cho giai đoạn có công cụ qua hội thoại; chưa dùng được trong F1.**

Nêu đối tượng và các thông tin cần thiết. Với thời gian, nên ghi ngày/giờ rõ khi có thể nhầm.

| Công việc | Câu mẫu |
|---|---|
| Ghi chú | “Tạo ghi chú tên ‘Ý tưởng MIMO’, nội dung: thêm chế độ tập trung ít biểu cảm.” |
| Tìm ghi chú | “Tìm ghi chú về cách chọn model local mà tôi đã lưu.” |
| Nhắc việc | “Nhắc tôi gọi điện lúc 15:30 ngày 10/12/2026, theo giờ Việt Nam.” |
| Tập trung | “Bắt đầu phiên tập trung 25 phút cho việc viết báo cáo.” |
| Mở ứng dụng | “Mở VS Code trong danh sách ứng dụng tôi đã cho phép.” |
| Hủy yêu cầu còn chờ | “Hủy yêu cầu vừa rồi nếu chưa thực hiện; cho tôi biết trạng thái hiện tại.” |

Mẫu trao đổi kỳ vọng khi thiếu thông tin:

> **Bạn:** Nhắc tôi gửi báo cáo ngày mai.
>
> **MIMO:** Bạn muốn được nhắc lúc mấy giờ ngày mai?
>
> **Bạn:** Lúc 9 giờ sáng, theo giờ Việt Nam.
>
> **MIMO:** [Hiển thị ngày/giờ đã hiểu và kết quả tạo lời nhắc thực tế.]

Với tác vụ có lưu dữ liệu hoặc tạo lịch, kết quả cần thể hiện đối tượng và thời gian đã lưu. Khuôn mặt “thành công” hoặc một câu trả lời chung không thay cho kết quả thực thi. Nếu chưa rõ tác vụ đã chạy hay chưa, hãy hỏi trạng thái trước khi yêu cầu làm lại.

## 5. Cho MIMO biết phong cách bạn thích

**Mẫu cho bộ nhớ/phong cách ở các đợt sau; F1 chưa áp dụng những câu này.**

Bạn có thể chọn cách xưng hô, độ dài, emoji và cách giải thích. Nói rõ phạm vi: chỉ cuộc trò chuyện này, một ngữ cảnh hay sở thích lâu dài.

```text
Gọi tôi là Chinh, xưng là MIMO.
Thông thường hãy trả lời ngắn trước; khi tôi hỏi “vì sao” thì giải thích kỹ.
Khi bàn chuyện công việc, dùng giọng rõ ràng và ít emoji.
Khi trò chuyện thư giãn, có thể vui vẻ và dùng emoji vừa phải 🙂
Chỉ áp dụng cách nói trang trọng trong cuộc trò chuyện này.
```

Mẫu mô tả sở thích để dùng lại sau này:

```text
Cách xưng hô: MIMO – Chinh.
Ngôn ngữ: tiếng Việt; giữ thuật ngữ kỹ thuật khi cần.
Độ dài: kết luận ngắn trước, chi tiết sau nếu được yêu cầu.
Emoji: ít khi làm việc, thoải mái hơn khi trò chuyện nhẹ nhàng.
Khi chưa rõ: hỏi lại thay vì tự đoán thông tin quan trọng.
Khi tôi đang tâm sự: hỏi xem tôi muốn được lắng nghe hay muốn tìm giải pháp.
```

Hiện bạn có thể lưu mẫu này thành ghi chú để chuẩn bị; chưa có tính năng nhập mẫu thành cấu hình tự động.

## 6. Hướng dẫn MIMO ghi nhớ và học từ phản hồi

**Đây là cách tương tác dự kiến cho bộ nhớ thích nghi, chưa hoạt động trong F1.**

| Ý định | Câu mẫu |
|---|---|
| Yêu cầu lưu sở thích | “Hãy ghi nhớ rằng tôi thích câu trả lời ngắn khi đang làm việc.” |
| Nói phạm vi tạm thời | “Tôi đang bận trong hôm nay; đây không phải sở thích lâu dài.” |
| Sửa thông tin | “Sửa lại sở thích vừa lưu: tôi chỉ muốn ít emoji khi bàn công việc.” |
| Xem dữ liệu nhớ | “Bạn đang nhớ những gì về cách tôi muốn trò chuyện? Nêu nguồn nếu có.” |
| Quên một mục | “Quên sở thích về cách xưng hô mà tôi đã nói trước đó.” |
| Giữ điều quan trọng | “Mục này ít dùng nhưng quan trọng. Hãy cho tôi lựa chọn ghim lại.” |
| Góp ý câu trả lời | “Câu này hữu ích vì ví dụ cụ thể. Giữ cách giải thích đó cho chủ đề kỹ thuật.” |

Hướng thiết kế là học bằng thông tin có nguồn, sở thích và phản hồi có thể sửa/hoàn tác. Không phải mỗi tin nhắn đều được dùng để train model. Hội thoại được dùng hữu ích nhiều lần có thể được ưu tiên hơn; một thông tin ít dùng vẫn có thể quan trọng hoặc là lời sửa đúng. Không coi số lần lặp là bằng chứng thông tin đúng.

Các yêu cầu về ghi nhớ/quên cần có kết quả rõ trong giao diện bộ nhớ khi tính năng được triển khai. Xóa một mục nhớ và xóa lịch sử hội thoại là hai thao tác có phạm vi khác nhau; hãy chỉ rõ phần bạn muốn xử lý.

## 7. Diễn đạt điểm nhấn bằng văn bản và giọng nói

**Khả năng phân tích điểm nhấn và giọng nói chưa có trong F1.**

Khi muốn nhấn một điều, cách rõ nhất là nói trực tiếp điều quan trọng:

```text
Ưu tiên số một là giữ nguyên dữ liệu ghi chú.
Tôi cần bản nháp, CHƯA gửi cho ai.
Từ “khẩn” trong đoạn trích là lời người khác, không phải yêu cầu của tôi.
Tôi đang nói nhỏ hơn vì cần yên tĩnh; hãy trả lời nhẹ nhàng và ngắn.
```

CAPS, dấu nháy, chữ đậm, emoji và sự thay đổi giọng có thể bổ sung ngữ cảnh. Chúng không tự thay thế nội dung, quyền thực hiện hoặc thời hạn. Ví dụ, “AI”, “API” là thuật ngữ viết hoa, không tự mang nghĩa người dùng đang nhấn mạnh hay tức giận.

Khi có voice, hướng sử dụng dự kiến là chủ động bật thu, kiểm tra/sửa transcript nếu nhận sai và yêu cầu hủy khi cần. Nói rõ tên, con số và thời gian quan trọng. Nếu giọng đột ngột nhẹ hơn, MIMO nên cân nhắc bối cảnh hoặc hỏi lại khi cần, thay vì tự kết luận cảm xúc.

## 8. Nói rõ phạm vi local và API

**Các mẫu dưới dành cho giai đoạn có provider AI; F1 chưa kết nối Ollama/Gemini.**

```text
Nội dung này chỉ xử lý local. Nếu model local không làm được thì báo lại.
Bạn có thể dùng API cho phần kiến thức chung, nhưng không gửi ghi chú cá nhân này.
Nếu cần đưa thêm dữ liệu cá nhân lên API, hãy nói rõ phần dữ liệu cần dùng.
Thông tin này có thể đã thay đổi; đừng dùng lại câu trả lời cũ khi chưa kiểm tra.
```

Lựa chọn trong cài đặt và chính sách dữ liệu của ứng dụng phải hỗ trợ những yêu cầu này. Một câu nhắn riêng lẻ không tự bật provider hoặc thay thế cài đặt. Hiện F1 chỉ có màn hình giả lập điều phối, chưa có luồng gửi hội thoại tới AI.

## 9. Khi muốn báo lỗi hoặc đề xuất cải tiến

Bạn có thể dùng mẫu sau để gửi phản hồi cho người phát triển:

```text
Phiên bản/commit đang dùng:
Tôi đã làm gì:
Tôi mong đợi điều gì:
Điều thực tế xảy ra:
Lỗi có lặp lại không:
Tính năng/kiểu trò chuyện tôi muốn bổ sung:
```

Nếu đang ở F1 mà không thấy ô nhập chat hoặc nút micro, đó là chức năng chưa triển khai. Để kiểm tra bản hiện tại, dùng biểu cảm, tùy chỉnh desktop và tab Ghi chú local.

Tài liệu liên quan: [Cách dùng desktop F1](development/desktop-avatar.md), [kế hoạch tổng](planning/roadmap.md), [phong cách và tự học](architecture/personality-and-learning.md), [hướng dẫn model](mimo-ai-model-guide.md).
