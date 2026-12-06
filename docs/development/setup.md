# Setup phát triển

## Môi trường

Windows, .NET SDK 10.0.302; global.json cho phép patch tương thích. Git và quyền ghi thư mục dữ liệu. Foundation không cần key/GPU/Ollama.

```powershell
git clone https://github.com/Chinh304/Windows-AI-Assistant.git
cd Windows-AI-Assistant
dotnet restore Mimo.slnx --locked-mode
./scripts/verify.ps1
./scripts/run.ps1
```

## Cấu hình

config/providers.example.json: hai provider disabled; không đặt key trong file. Test kiểm tra cấu hình mẫu; app chưa có adapter mạng. Trong bảng điều khiển, checkbox cloud chỉ tác động mô phỏng routing.

Đợt AI sẽ thêm cấu hình người dùng và key storage; dùng GEMINI_API_KEY cho phát triển. Ollama dự kiến 127.0.0.1:11434, model qwen3.5:2b; chưa cài runtime bằng script này.

## Dữ liệu phát triển

Mặc định %LOCALAPPDATA%/MimoAssistant/mimo.db. Trước khi chạy, có thể đặt MIMO_DATA_DIR sang thư mục riêng trong phiên PowerShell. Không dùng database người dùng để test migration; tests có thư mục tạm riêng.

F1 lưu thêm desktop.json cùng thư mục. App mặc định mở mascot; Ctrl+Alt+M hoặc nhấp mascot mở bảng, đóng bảng chỉ ẩn về tray. `./scripts/run.ps1 -Panel` mở bảng ngay; mở lại cùng profile chỉ kích hoạt tiến trình đang chạy. Xem [desktop/avatar](desktop-avatar.md) cho cấu hình và phục hồi.

## Đóng gói

```powershell
./scripts/publish.ps1
```

Output artifacts/publish/win-x64; bản self-contained folder. Đây chưa phải installer, update system hay release có code-signing. Script cần tải runtime pack khi publish lần đầu.
