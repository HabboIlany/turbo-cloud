using System.Threading;
using System.Threading.Tasks;
using Turbo.Primitives.Action;
using Turbo.Primitives.Messages.Outgoing.Avatar;
using Turbo.Primitives.Messages.Outgoing.Room.Engine;
using Turbo.Primitives.Orleans;
using Turbo.Primitives.Rooms.Enums;

namespace Turbo.Players.Grains;

internal sealed partial class PlayerPresenceGrain
{
    public async Task SetFigureDataAsync(AvatarGenderType gender, string figure, CancellationToken ct)
    {
        var activeRoomId = _state.State.ActiveRoomId;

        await SendComposerAsync(new FigureUpdateEventMessageComposer
        {
            Figure = figure,
            Gender = gender.ToLegacyString()
        });

        if (_state.State.ActiveRoomId < 0) return;

        var playerGrain = _grainFactory
            .GetPlayerGrain(GetPlayerId());

        var playerSnapshot = await playerGrain
            .GetExtendedProfileSnapshotAsync(ct);

        await SendComposerAsync(new UserChangeMessageComposer
        {
            Id = -1,
            Figure = figure,
            Gender = gender.ToLegacyString(),
            CustomInfo = playerSnapshot.Motto,
            AchievementScore = playerSnapshot.AchievementScore
        });

        await _grainFactory
            .GetRoomGrain(activeRoomId)
            .SetAvatarFigureDataAsync(
                ActionContext.CreateForPlayer(GetPlayerId(), activeRoomId),
                gender,
                figure,
                ct
            ).ConfigureAwait(false);
    }
}
