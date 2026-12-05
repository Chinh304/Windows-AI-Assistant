# Windows Project

Workspace xây dựng các ứng dụng và công cụ trên nền tảng **Windows**, tổ chức theo mô hình **Git Worktree** để phát triển song song an toàn và giữ nhánh `main` luôn ổn định.

## Cấu trúc dự án

```text
Windows/
├── .worktrees/              # Các git worktree cho từng nhánh feature (gitignored)
│   └── feat-windows-app/    # Worktree phát triển Windows App đầu tiên (branch: feat/windows-app)
├── docs/                    # Tài liệu kiến trúc & đặc tả
├── src/                     # Mã nguồn chính
├── tests/                   # Kiểm thử tự động
├── AGENTS.md                # Quy ước phối hợp làm việc với AI agent
├── .editorconfig            # Chuẩn định dạng file
└── .gitignore               # Quy tắc loại trừ file tạm / build artifacts
```

## Làm việc với Git Worktree

Xem danh sách worktree đang hoạt động:

```powershell
git worktree list
```

Tạo thêm worktree cho tính năng mới:

```powershell
git worktree add -b feat/<ten-tinh-nang> .worktrees/feat-<ten-tinh-nang> main
```

Merge nhánh từ worktree về `main` sau khi hoàn thành:

```powershell
git checkout main
git merge --no-ff feat/windows-app
```

Dọn dẹp worktree khi xong việc:

```powershell
git worktree remove .worktrees/feat-windows-app
git branch -d feat/windows-app
```

## Lộ trình hiện tại
- [x] Khởi tạo cấu trúc project & Git Worktree
- [ ] **Phase 1:** Xây dựng Windows App đầu tiên trên nhánh `feat/windows-app`
