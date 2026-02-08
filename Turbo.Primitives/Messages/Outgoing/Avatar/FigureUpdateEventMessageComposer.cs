using Orleans;
using Turbo.Primitives.Networking;

namespace Turbo.Primitives.Messages.Outgoing.Avatar;

[GenerateSerializer, Immutable]
public sealed record FigureUpdateEventMessageComposer : IComposer
{
    [Id(0)]
    public required string Figure { get; init; }

    [Id(1)]
    public required string Gender { get; init; }
}
