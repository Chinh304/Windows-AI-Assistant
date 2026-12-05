# Workspace Collaboration Guide (`AGENTS.md`)

Tài liệu này định nghĩa quy ước làm việc giữa bạn và AI agent trong dự án **Windows** để phối hợp nhanh, sạch và ít xung đột nhất.

## 1. Cấu trúc thư mục
- `main` (`d:\CODE\WORK\Windows`): Nhánh ổn định, chỉ chứa code đã kiểm tra/build pass.
- `.worktrees/` (bị gitignore trên `main`): Chứa các `git worktree` tách biệt cho từng tính năng hoặc ứng dụng đang phát triển.
- `src/`: Mã nguồn ứng dụng.
- `tests/`: Unit test / integration test.
- `docs/`: Tài liệu thiết kế, spec và ghi chú kỹ thuật.

## 2. Quy trình Git Worktree
- **Không code trực tiếp tính năng mới trên `main`**.
- Mỗi task/tính năng lớn làm trên 1 worktree riêng trong `.worktrees/<ten-nhanh>` (ví dụ `.worktrees/feat-windows-app` ứng với nhánh `feat/windows-app`).
- Khi hoàn thành và test pass trên worktree:
  1. Commit sạch trên nhánh feature.
  2. Merge vào `main` (`git merge --no-ff` hoặc squash tùy yêu cầu).
  3. Xóa worktree cũ nếu không dùng nữa (`git worktree remove .worktrees/<ten-nhanh>`).

## 3. Quy ước khi phối hợp với Agent
- **Nêu rõ mục tiêu & tiêu chí xong (Definition of Done)** cho từng task trong worktree.
- **Verify trước khi merge**: Mọi thay đổi code đều phải build và chạy test thành công trước khi đưa về `main`.
- **Giữ thay đổi gọn theo phạm vi**: Mỗi nhánh/worktree tập trung 1 mục tiêu rõ ràng.
