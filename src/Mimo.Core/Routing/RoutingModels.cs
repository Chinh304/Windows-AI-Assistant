namespace Mimo.Core.Routing;

public enum WorkloadKind
{
    PersonalMemory, LocalAction, StableKnowledge, SimpleConversation,
    ComplexReasoning, FreshInformation
}

public enum ProcessingRoute
{
    LocalService, CachedAnswer, LocalModel, CloudModel, NeedsClarification, Unavailable
}

public sealed record CachedAnswer(
    string UserId, string ContextVersion, string Text,
    DateTimeOffset ExpiresAtUtc, bool IsVerified);

public sealed record RoutingRequest(
    WorkloadKind Workload, string UserId, string ContextVersion,
    bool IsSensitive = false, bool MissingRequiredInformation = false,
    CachedAnswer? Cache = null);

public sealed record RoutingPolicy(
    bool LocalEnabled = true, bool CloudEnabled = false,
    bool AllowSensitiveCloudRequests = false);

public sealed record ProviderAvailability(bool LocalAvailable, bool CloudAvailable);

public sealed record RoutingDecision(
    ProcessingRoute Route, string Reason, bool RequiresFreshSource = false);
