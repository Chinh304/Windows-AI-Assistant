using Mimo.Core.Routing;

namespace Mimo.Application.Routing;

/// <summary>Routes classified requests. This is a policy engine, not an AI classifier.</summary>
public sealed class HybridRouter
{
    public RoutingDecision Decide(
        RoutingRequest request, RoutingPolicy policy,
        ProviderAvailability availability, DateTimeOffset now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.UserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.ContextVersion);
        if (request.MissingRequiredInformation)
            return new(ProcessingRoute.NeedsClarification, "Cần làm rõ thông tin trước khi xử lý.");

        // Actions and personal records always read/execute against current local state.
        if (request.Workload is WorkloadKind.LocalAction or WorkloadKind.PersonalMemory)
            return new(ProcessingRoute.LocalService, "Đọc hoặc thực thi qua dịch vụ local; không phát lại kết quả cũ.");

        if (!Enum.IsDefined(request.Workload))
            return new(ProcessingRoute.Unavailable, "Loại yêu cầu chưa được hỗ trợ.");

        var requiresFreshSource = request.Workload == WorkloadKind.FreshInformation;
        var cache = request.Cache;
        if (request.Workload == WorkloadKind.StableKnowledge &&
            cache is { IsVerified: true } &&
            cache.UserId == request.UserId &&
            cache.ContextVersion == request.ContextVersion &&
            cache.ExpiresAtUtc > now && !string.IsNullOrWhiteSpace(cache.Text))
            return new(ProcessingRoute.CachedAnswer, "Câu trả lời đã duyệt còn hạn và đúng ngữ cảnh.");

        var cloudAllowed = policy.CloudEnabled && availability.CloudAvailable &&
            (!request.IsSensitive || policy.AllowSensitiveCloudRequests);
        var localAllowed = policy.LocalEnabled && availability.LocalAvailable;

        if (request.Workload is WorkloadKind.ComplexReasoning or WorkloadKind.FreshInformation)
            return cloudAllowed
                ? new(ProcessingRoute.CloudModel,
                    requiresFreshSource ? "Cần provider cùng nguồn dữ liệu mới." : "Phân tích chuyên sâu qua API.",
                    requiresFreshSource)
                : new(ProcessingRoute.Unavailable,
                    "Yêu cầu cần API được cho phép và sẵn sàng; không tự gửi dữ liệu hoặc trả lời từ cache cũ.",
                    requiresFreshSource);

        if (localAllowed)
            return new(ProcessingRoute.LocalModel, "Ưu tiên model local cho yêu cầu đơn giản.");
        if (cloudAllowed)
            return new(ProcessingRoute.CloudModel, "Local chưa sẵn sàng; cloud đã được cho phép.");
        return new(ProcessingRoute.Unavailable, "Chưa có provider phù hợp được bật và sẵn sàng.");
    }
}
