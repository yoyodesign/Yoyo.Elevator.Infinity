using Umbraco.Forms.Core;
using Umbraco.Forms.Core.Attributes;
using Umbraco.Forms.Core.Models;

namespace ElevatorSite.Core.Forms;

/// <summary>
/// A Forms prevalue source whose values are typed in, in a textarea, one per line: "value", or "value, label" when the
/// label differs. As in CSV, a value with a comma goes in double quotes, e.g. "a,b,c", A, B, C, and "" is a quote in
/// quotes. Editors can set a list's values without a data type or a text file.
/// </summary>
public sealed class ListOfValuesPrevalueSource : FieldPreValueSourceType
{
	public ListOfValuesPrevalueSource()
	{
		Id = new Guid("7595D789-E060-4432-AD88-81EF6EB09BAA");
		Name = "List of values";
		Description = "Values typed in, one per line.";
		Icon = "icon-autofill";
	}

	[Setting("Values", Description = "One value per line. To show a different label, add it after a comma, e.g. \"uk, United Kingdom\". Put a value with a comma in double quotes, e.g. \"\"a,b,c\", A, B, C\".", View = "Umb.PropertyEditorUi.TextArea")]
	public string? Values { get; set; }

	public override Task<List<PreValue>> GetPreValuesAsync(Field? field, Form? form)
	{
		var lines = Values?.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [];

		return Task.FromResult(lines
			.Select((line, index) =>
			{
				var comma = FirstUnquotedComma(line);
				var value = Unquote(comma < 0 ? line : line[..comma]);
				var caption = comma < 0 ? value : Unquote(line[(comma + 1)..]);
				return new PreValue { Id = index.ToString(), Value = value, Caption = caption, SortOrder = index };
			})
			.ToList());
	}

	public override List<Exception> ValidateSettings() => [];

	// The value ends at the first comma outside double quotes, as in CSV, so "a,b,c", A, B, C has the value a,b,c.
	private static int FirstUnquotedComma(string line)
	{
		var quoted = false;
		for (var i = 0; i < line.Length; i++)
		{
			if (line[i] == '"') quoted = !quoted;
			else if (line[i] == ',' && !quoted) return i;
		}

		return -1;
	}

	// "a ""b"" c" becomes a "b" c, as in CSV.
	private static string Unquote(string text)
	{
		text = text.Trim();
		return text.Length >= 2 && text[0] == '"' && text[^1] == '"' ? text[1..^1].Replace("\"\"", "\"") : text;
	}
}
