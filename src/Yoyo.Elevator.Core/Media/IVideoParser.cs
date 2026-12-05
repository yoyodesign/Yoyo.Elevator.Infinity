namespace Yoyo.Elevator.Media;

/// <summary>Finds the video a link goes to, with the registered <see cref="IVideoProvider"/>s.</summary>
public interface IVideoParser
{
	/// <summary>The video a link (or ID) goes to, from the first provider that knows it, or nothing.</summary>
	Video? Parse(string? value);

	/// <summary>The names of the platforms it knows, e.g. ["Vimeo", "YouTube"].</summary>
	IReadOnlyList<string> Providers { get; }
}

/// <summary>Asks each <see cref="IVideoProvider"/> in the order they're registered.</summary>
public sealed class VideoParser(IEnumerable<IVideoProvider> providers) : IVideoParser
{
	public IReadOnlyList<string> Providers { get; } = providers.Select(provider => provider.Name).ToList();

	public Video? Parse(string? value)
	{
		value = value?.Trim();
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}

		var uri = Uri.TryCreate(value.Contains("://") ? value : $"https://{value}", UriKind.Absolute, out var parsed) ? parsed : null;

		return providers.Select(provider => provider.Parse(value, uri)).FirstOrDefault(video => video is not null);
	}
}
