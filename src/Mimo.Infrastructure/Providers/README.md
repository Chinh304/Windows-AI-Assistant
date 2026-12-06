# AI provider adapters

Đợt foundation chỉ cung cấp IAssistantProvider và chính sách HybridRouter. Chưa có HTTP adapter hoặc yêu cầu mạng.

Thêm OllamaAssistantProvider và GeminiAssistantProvider tại đây trong đợt AI-01. Dùng HttpClient có timeout/cancellation; kiểm thử stream bị chia nhỏ, lỗi quota và hoàn thành tool call. Không thực thi tool trong adapter; chỉ phát event để Application kiểm tra và thực thi chung.
