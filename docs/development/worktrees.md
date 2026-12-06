# Git worktree và GitHub

Remote origin: https://github.com/Chinh304/Windows-AI-Assistant.git. Main là bản ổn định sau verify. Không force-push.

## Tạo task mới

```powershell
./scripts/new-worktree.ps1 -Name mimo-notes-memory
```

Script tạo branch codex/mimo-notes-memory từ main trong .worktrees/mimo-notes-memory của repository chính, dù được gọi từ worktree khác. Không xóa hoặc dùng lại đường dẫn đã có.

## Làm việc và tích hợp

1. Chọn task/DoD trong docs/planning/backlog.md.
2. Làm và commit trong worktree feature. Chạy scripts/verify.ps1; xem UI nếu có thay đổi.
3. Push nhánh feature: git push -u origin codex/<ten-task>.
4. Có thể mở PR trên GitHub. Khi tích hợp local theo quy trình workspace: đứng ở main sạch, git merge --no-ff codex/<ten-task>, rồi git push origin main.
5. Chỉ dọn worktree đã sạch và tích hợp khi không cần tiếp tục. Giữ nhánh hoặc tag để truy vết theo nhu cầu.

Không stage dữ liệu riêng hoặc video Data/. Không tự nâng quyền, đổi visibility repo hoặc thêm collaborator. CI đọc source và chạy build/test, không có secrets.

## Worktree lịch sử

Kế hoạch tổng và backlog hiện hành ở [roadmap v3](../planning/roadmap.md). F1 dùng codex/mimo-desktop-avatar; F2 tiếp theo dùng codex/mimo-notes-memory. Không tái dùng nhánh đã merge để viết tính năng mới.

Liên kết feat/windows-app đã được repair về .worktrees/feat-windows-app khi thiết lập foundation. Giữ nguyên branch/starter cũ để tham khảo; không trộn mã WindowsApp cũ vào solution MIMO. git worktree list để xem đường dẫn hiện tại.
