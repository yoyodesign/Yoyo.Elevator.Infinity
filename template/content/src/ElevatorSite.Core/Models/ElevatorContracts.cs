using Yoyo.Elevator.Errors;

namespace ElevatorSite.Core.Models;

// How this site's models plug into Yoyo.Elevator.Core. Each line gives a generated model one of Core's interfaces, whose
// members it already has by name, so Core's features (registered by its own composers) can read the site's content.
// Renaming one of those properties breaks the build here, rather than a feature quietly at runtime.

/// <summary>The Errors tab's Not found page and Error page, for Core's error pages.</summary>
public partial class Settings : IErrorSettings;
