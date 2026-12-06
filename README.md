# MIMO · Windows AI Assistant

Trợ lý trên Windows với khuôn mặt MIMO, dịch vụ local cho việc cá nhân và kiến trúc kết hợp AI local/API.

Repository: https://github.com/Chinh304/Windows-AI-Assistant

## Trạng thái hiện tại

Bản foundation có thể build/chạy: giao diện WPF, danh mục 32 pose vector phác thảo có nháy mắt, màn hình mô phỏng chính sách hybrid và ghi chú SQLite lưu qua lần mở lại.

Chưa có kết nối Ollama/Gemini, chat thật, scheduler/báo thức, tray hoặc mascot nổi. Bật lựa chọn giả lập trên màn hình điều phối không gửi yêu cầu mạng. Các interface provider/tool là hợp đồng cho đợt phát triển tiếp theo.

## Chạy nhanh

Yêu cầu Windows và .NET SDK 10.0.302 (hoặc patch cùng feature band theo global.json).

```powershell
./scripts/verify.ps1
./scripts/run.ps1
```

Chạy lần đầu từ clone mới: `dotnet restore Mimo.slnx --locked-mode`. Ghi chú mặc định ở `%LOCALAPPDATA%\MimoAssistant\mimo.db`; có thể đặt `MIMO_DATA_DIR` riêng cho phiên phát triển. Không cần API key hoặc model để chạy foundation.

## Tổ chức repository

```text
.worktrees/                Worktree cục bộ, gitignored
.github/                   CI Windows và mẫu pull request
assets/mimo/               Danh mục biểu cảm dùng lúc chạy
config/                    Cấu hình mẫu, không chứa key
datasets/                  Tình huống đánh giá và hướng dẫn dữ liệu
models/                    Hướng dẫn model, không lưu weights
docs/
  planning/                Roadmap và backlog hybrid hiện hành
  architecture/            Định tuyến, quyền thực thi và dữ liệu
  development/             Setup, worktree, kiểm thử
  decisions/               Quyết định kiến trúc
  mimo-expressions-v1/     Bộ concept MIMO đã chọn
  archive/                 Kế hoạch cũ để tham khảo
prompts/                   Prompt phiên bản hóa cho tích hợp sau
scripts/                   Verify, chạy app, publish, tạo worktree
src/
  Mimo.App/                WPF, MVVM, preview avatar
  Mimo.Core/               Model dữ liệu và kiểu định tuyến
  Mimo.Application/        HybridRouter và hợp đồng provider/tool
  Mimo.Infrastructure/     SQLite, cấu hình và catalog
tests/
  Mimo.Application.Tests/  Quy tắc định tuyến và giới hạn cloud
  Mimo.Infrastructure.Tests/ Persistence, cấu hình, asset catalog
Mimo.slnx
```

## Tài liệu

- [Kế hoạch tổng v3](docs/planning/roadmap.md)
- [Ma trận yêu cầu](docs/planning/requirements.md)
- [Backlog và Definition of Done](docs/planning/backlog.md)
- [Kiến trúc hybrid](docs/architecture/hybrid.md)
- [Setup và lệnh phát triển](docs/development/setup.md)
- [Quy trình worktree/GitHub](docs/development/worktrees.md)
- [Kiểm thử](docs/development/testing.md)
- [Bộ biểu cảm MIMO](docs/mimo-expressions-v1/index.html)
- [Hướng dẫn chọn model/fine-tune](docs/mimo-ai-model-guide.md)

## Phân vai chính

Dịch vụ local lưu/thực thi → AI local hiểu yêu cầu đơn giản → API hỗ trợ phân tích khó khi được phép. Cache chỉ dành cho câu trả lời đã duyệt còn hạn, đúng người dùng và ngữ cảnh. Kết quả thực thi không được phát lại từ cache.

Xem [AGENTS.md](AGENTS.md): viết tính năng trong worktree, build/test trước merge main. Video Data/, ghi chú thực, key, model weights và artifact build không đưa lên GitHub.
