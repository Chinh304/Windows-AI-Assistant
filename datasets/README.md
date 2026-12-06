# Dữ liệu đánh giá và training

Evaluation: tình huống công khai/giả lập để chấm intent, tool, freshness và quyền cloud. Training: chỉ thêm dữ liệu đã được duyệt, có quyền sử dụng và tách split theo nhóm kịch bản.

Dữ liệu thực để trong datasets/private (gitignored), không mặc định upload hoặc dùng train. Tập test độc lập không được đưa vào prompt hoặc train.
