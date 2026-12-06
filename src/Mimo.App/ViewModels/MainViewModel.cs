using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Data.Sqlite;
using Mimo.App.Mvvm;
using Mimo.Application.Abstractions;
using Mimo.Application.Routing;
using Mimo.Core.Avatar;
using Mimo.Core.Notes;
using Mimo.Core.Routing;
using System.IO;

namespace Mimo.App.ViewModels;

public sealed record WorkloadOption(WorkloadKind Kind, string Name);

public sealed class MainViewModel : ObservableObject
{
    private readonly INoteRepository notes;
    private ExpressionDefinition expression;
    private WorkloadOption workload;
    private bool cloudEnabled, sensitive, missing, reducedMotion;
    private string routeResult = "Chọn loại yêu cầu để xem chính sách. Chưa gọi model hoặc thực thi công cụ.";
    private string noteTitle = "", noteContent = "", status = "Ghi chú được lưu trên máy.";

    public MainViewModel(INoteRepository notes, IReadOnlyList<ExpressionDefinition> expressions)
    {
        this.notes = notes;
        Expressions = expressions;
        expression = expressions.First(x => x.Key == "smile");
        Workloads =
        [
            new(WorkloadKind.PersonalMemory, "Đọc hồ sơ / ghi chú cá nhân"),
            new(WorkloadKind.LocalAction, "Mở app / nhắc việc / bộ đếm"),
            new(WorkloadKind.StableKnowledge, "Câu hỏi kiến thức ổn định"),
            new(WorkloadKind.SimpleConversation, "Trò chuyện đơn giản"),
            new(WorkloadKind.ComplexReasoning, "Phân tích nhiều bước"),
            new(WorkloadKind.FreshInformation, "Tin tức / thời tiết hiện tại")
        ];
        workload = Workloads[0];
        PreviewRouteCommand = new RelayCommand(PreviewRoute);
        SaveNoteCommand = new RelayCommand(SaveNote);
        foreach (var note in notes.GetAll()) Notes.Add(note);
    }
    public IReadOnlyList<ExpressionDefinition> Expressions { get; }
    public IReadOnlyList<WorkloadOption> Workloads { get; }
    public ObservableCollection<Note> Notes { get; } = [];
    public ICommand PreviewRouteCommand { get; }
    public ICommand SaveNoteCommand { get; }
    public ExpressionDefinition SelectedExpression { get => expression; set => Set(ref expression, value); }
    public WorkloadOption SelectedWorkload { get => workload; set => Set(ref workload, value); }
    public bool CloudEnabled { get => cloudEnabled; set => Set(ref cloudEnabled, value); }
    public bool IsSensitive { get => sensitive; set => Set(ref sensitive, value); }
    public bool MissingInformation { get => missing; set => Set(ref missing, value); }
    public bool ReducedMotion { get => reducedMotion; set => Set(ref reducedMotion, value); }
    public string RouteResult { get => routeResult; private set => Set(ref routeResult, value); }
    public string NoteTitle { get => noteTitle; set => Set(ref noteTitle, value); }
    public string NoteContent { get => noteContent; set => Set(ref noteContent, value); }
    public string Status { get => status; private set => Set(ref status, value); }

    private void PreviewRoute()
    {
        var result = new HybridRouter().Decide(
            new(SelectedWorkload.Kind, "demo-user", "v1", IsSensitive, MissingInformation),
            new(CloudEnabled: CloudEnabled),
            new(LocalAvailable: true, CloudAvailable: CloudEnabled), DateTimeOffset.UtcNow);
        RouteResult = $"{result.Route}\n{result.Reason}\n\nMô phỏng provider sẵn sàng, chưa kết nối mạng.";
        var key = result.Route switch
        {
            ProcessingRoute.NeedsClarification => "confused",
            ProcessingRoute.Unavailable => "disconnected",
            ProcessingRoute.CloudModel => "thinking",
            _ => "happy"
        };
        SelectedExpression = Expressions.First(x => x.Key == key);
    }
    private void SaveNote()
    {
        try
        {
            Notes.Insert(0, notes.Save(NoteTitle, NoteContent));
            NoteTitle = ""; NoteContent = "";
            Status = "Đã lưu ghi chú vào SQLite trên máy.";
        }
        catch (Exception ex) when (ex is ArgumentException or SqliteException or IOException)
        {
            Status = ex is ArgumentException
                ? "Vui lòng nhập tiêu đề và nội dung ghi chú trong giới hạn cho phép."
                : "Không lưu được. Kiểm tra thư mục dữ liệu rồi thử lại.";
        }
    }
}
