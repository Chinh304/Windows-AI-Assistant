using Mimo.Application.Routing;
using Mimo.Core.Routing;

namespace Mimo.Application.Tests;

public sealed class HybridRouterTests
{
    private readonly HybridRouter router = new();
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 8, 0, 0, TimeSpan.Zero);
    private static RoutingRequest Request(WorkloadKind kind, CachedAnswer? cache = null)
        => new(kind, "user-a", "notes-v2", Cache: cache);
    private static CachedAnswer ValidCache => new("user-a", "notes-v2", "Đáp án đã duyệt", Now.AddHours(1), true);

    [Theory]
    [InlineData(WorkloadKind.LocalAction)]
    [InlineData(WorkloadKind.PersonalMemory)]
    public void LocalStateIsAlwaysReadOrExecutedInsteadOfReplayingCachedSuccess(WorkloadKind kind)
    {
        var result = router.Decide(Request(kind, ValidCache), new(CloudEnabled: true), new(true, true), Now);
        Assert.Equal(ProcessingRoute.LocalService, result.Route);
    }
    [Fact]
    public void MissingInformationBlocksEveryRoute()
    {
        var request = Request(WorkloadKind.LocalAction) with { MissingRequiredInformation = true };
        Assert.Equal(ProcessingRoute.NeedsClarification, router.Decide(request, new(), new(true, true), Now).Route);
    }
    [Fact]
    public void VerifiedMatchingUnexpiredStableAnswerCanBypassModels()
    {
        Assert.Equal(ProcessingRoute.CachedAnswer,
            router.Decide(Request(WorkloadKind.StableKnowledge, ValidCache), new(), new(false, false), Now).Route);
    }
    [Theory]
    [InlineData("expired")]
    [InlineData("other-user")]
    [InlineData("other-context")]
    [InlineData("unverified")]
    [InlineData("empty")]
    public void InvalidCacheIsNotReused(string problem)
    {
        var cache = problem switch
        {
            "expired" => ValidCache with { ExpiresAtUtc = Now },
            "other-user" => ValidCache with { UserId = "user-b" },
            "other-context" => ValidCache with { ContextVersion = "notes-v1" },
            "unverified" => ValidCache with { IsVerified = false },
            _ => ValidCache with { Text = " " }
        };
        Assert.Equal(ProcessingRoute.LocalModel,
            router.Decide(Request(WorkloadKind.StableKnowledge, cache), new(), new(true, false), Now).Route);
    }
    [Fact]
    public void FreshInformationNeverUsesAnOldAnswerAndRequiresALiveSource()
    {
        var result = router.Decide(Request(WorkloadKind.FreshInformation, ValidCache),
            new(CloudEnabled: true), new(true, true), Now);
        Assert.Equal(ProcessingRoute.CloudModel, result.Route);
        Assert.True(result.RequiresFreshSource);
    }
    [Fact]
    public void CloudIsNotUsedJustBecauseItIsAvailable()
    {
        Assert.Equal(ProcessingRoute.Unavailable,
            router.Decide(Request(WorkloadKind.ComplexReasoning), new(), new(true, true), Now).Route);
    }
    [Fact]
    public void PrivateRequestsCannotSilentlyFallBackToCloud()
    {
        var request = Request(WorkloadKind.SimpleConversation) with { IsSensitive = true };
        Assert.Equal(ProcessingRoute.Unavailable,
            router.Decide(request, new(CloudEnabled: true), new(false, true), Now).Route);
    }
    [Fact]
    public void PrivateCloudRouteRequiresExplicitPolicy()
    {
        var request = Request(WorkloadKind.ComplexReasoning) with { IsSensitive = true };
        Assert.Equal(ProcessingRoute.CloudModel,
            router.Decide(request, new(CloudEnabled: true, AllowSensitiveCloudRequests: true), new(true, true), Now).Route);
    }
    [Theory]
    [InlineData(WorkloadKind.StableKnowledge)]
    [InlineData(WorkloadKind.SimpleConversation)]
    public void SimpleRequestsPreferLocalWhenBothProvidersAreReady(WorkloadKind kind)
    {
        Assert.Equal(ProcessingRoute.LocalModel,
            router.Decide(Request(kind), new(CloudEnabled: true), new(true, true), Now).Route);
    }
    [Fact]
    public void LocalFailureFallsBackOnlyToAnAllowedReadyCloudProvider()
    {
        Assert.Equal(ProcessingRoute.CloudModel,
            router.Decide(Request(WorkloadKind.SimpleConversation), new(CloudEnabled: true), new(false, true), Now).Route);
        Assert.Equal(ProcessingRoute.Unavailable,
            router.Decide(Request(WorkloadKind.SimpleConversation), new(CloudEnabled: true), new(false, false), Now).Route);
    }
    [Fact]
    public void UnknownWorkloadsAreRejected()
    {
        Assert.Equal(ProcessingRoute.Unavailable,
            router.Decide(Request((WorkloadKind)999), new(CloudEnabled: true), new(true, true), Now).Route);
    }
}
