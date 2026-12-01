namespace Yoyo.Elevator.Social;

/// <summary>
/// A social media site: its icon's id in the sprite, its name, and optionally a sprite of its own, used instead of
/// <see cref="SocialIconOptions.SpritePath"/>.
/// </summary>
public sealed record SocialSite(string Icon, string Name, string? SpritePath = null);
