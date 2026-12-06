# Kiểm thử

Chạy scripts/verify.ps1: restore --locked-mode, build Release (warnings thành errors), test và ghi TRX trong artifacts/test-results.

## Đã có

- HybridRouter: cache khác user/ngữ cảnh/hết hạn/chưa duyệt không được dùng; actions không replay; private cloud cần policy; source mới không dùng cache; unavailable/missing info.
- SQLite: ghi tiếng Việt và ký tự SQL như dữ liệu, mở lại giữ ghi chú, thứ tự mới nhất, input rỗng không ghi, schema mới không bị downgrade.
- Catalog: danh mục runtime đồng bộ 32 biểu cảm trong tài liệu.
- Cấu hình: provider mặc định tắt; URL local không trỏ ra server bên ngoài.
- Desktop: hình học đa màn hình/DPI và phục hồi vị trí; parser hotkey; lưu/chuẩn hóa/sao lưu cấu hình hỏng.
- WPF/native: 32 pose render khác nhau ở ba tổ hợp size/DPI; region góc click-through, resize, no-activate flags; giữ hotkey cũ khi trùng, giải phóng sau dispose; named-pipe activation nhiều lần.

Tổng sau F1: 60 tests (Application 38, Infrastructure 15, App 7). [Biên bản F1](desktop-avatar.md) tách kết quả tự động/UI và các matrix phần cứng còn cần kiểm tra trước release.

## Kiểm tra UI foundation

Mở studio; chọn pose, bật giảm chuyển động; chọn loại yêu cầu và checkbox giả lập, xem route; thử lưu một ghi chú, mở lại app và xác minh còn dữ liệu. Dùng MIMO_DATA_DIR riêng để không làm bẩn dữ liệu cá nhân.

## Bổ sung theo đợt

Provider stream chunks/invalid JSON/cancel/quota; tool idempotency; scheduler clock giả và crash recovery; DPI/đa màn hình/hotkey; session dài và máy phát hành sạch. Không dùng benchmark manual để tuyên bố unit test đã kiểm tra các tính năng chưa có.
