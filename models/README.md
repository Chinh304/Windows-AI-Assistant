# Model không nằm trong Git

Ollama quản lý model ngoài repository. Có thể dùng OLLAMA_MODELS cho ổ tải riêng. Lưu manifest chứa model ID, revision/digest, license, quantization, context và benchmark khi chọn model; không commit weights hoặc checkpoint.

Foundation không tải/chạy model. Lựa chọn đầu tiên để benchmark: qwen3.5:2b. Fine-tune là môi trường riêng, không chạy trong WPF.
