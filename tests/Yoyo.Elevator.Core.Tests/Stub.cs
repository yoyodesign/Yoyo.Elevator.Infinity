using System.Reflection;

namespace Yoyo.Elevator.Core.Tests;

/// <summary>
/// A stand-in for an interface, e.g. one of Umbraco's, that answers only what a test sets up. Everything else
/// returns null, so set up whatever the code under test reads.
/// </summary>
/// <example><c>Stub.Of&lt;IPublishedElement&gt;(("Key", key), ("ContentType", type))</c></example>
public class Stub : DispatchProxy
{
	private Func<MethodInfo, object?[]?, object?> _answer = (_, _) => null;

	/// <summary>A stub that answers property reads (by name) from the given values.</summary>
	public static T Of<T>(params (string Property, object? Value)[] values) where T : class =>
		Of<T>((method, _) => values.FirstOrDefault(v => method.Name == $"get_{v.Property}").Value);

	/// <summary>A stub that answers every call (properties as <c>get_Name</c>) with the given function.</summary>
	public static T Of<T>(Func<MethodInfo, object?[]?, object?> answer) where T : class
	{
		var stub = Create<T, Stub>();
		((Stub)(object)stub)._answer = answer;
		return stub;
	}

	protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) => _answer(targetMethod!, args);
}
