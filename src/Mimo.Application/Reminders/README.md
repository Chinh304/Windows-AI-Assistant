# Lời nhắc và báo thức

Đợt tiếp theo: CreateReminder, SnoozeReminder, DismissReminder và ReminderScheduler; inject TimeProvider và notification sink. Dùng occurrence ID bền vững, phục hồi sau restart/sleep, không gọi model khi đến hạn.

Hiện chưa có scheduler hoặc báo thức hoạt động. MVP không đánh thức máy từ sleep hay chạy khi app đã thoát; xem docs/architecture/hybrid.md.
