using Turbo.Primitives.Networking;

namespace Turbo.Primitives.Messages.Incoming.Register;

/// <summary>
/// Message event used to update figure-related data for a user.
/// </summary>
public record UpdateFigureDataMessage : IMessageEvent
{
    /// <summary>
    /// Gets the gender associated with the figure data.
    /// Expected values are M or F.
    /// </summary>
    public required string Gender { get; init; }

    /// <summary>
    /// Gets the encoded appearance string describing the character's
    /// body structure and visual attributes.
    ///
    /// This value is a dot-separated list of component codes, for example:
    /// "sh-295-1408.fa-1201-0.lg-3116-1408-64.ch-235-64.hd-195-19.ha-1002-64"
    ///
    /// Each segment represents a specific body part or feature
    /// (e.g., shape, face, legs, chest, head, hair) along with
    /// associated variant and parameter identifiers.
    /// </summary>
    public required string Figure { get; init; }
}
