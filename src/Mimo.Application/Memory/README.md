# Bộ nhớ cá nhân

Đợt tiếp theo: hồ sơ người dùng, thông tin đã xác nhận, thói quen suy ra và cache là bốn loại riêng. Lưu nguồn, ngày cập nhật, mức xác nhận; hỗ trợ sửa/quên.

Không tự train lại model từ hội thoại. Tìm bằng SQLite/FTS trước; chỉ thêm embeddings khi dữ liệu và benchmark cần tới. Không gửi toàn bộ bộ nhớ lên API.
