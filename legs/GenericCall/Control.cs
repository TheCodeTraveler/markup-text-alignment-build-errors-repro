using CommunityToolkit.Maui.Markup;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Repro;

public class Box<T> : View, ITextAlignment
{
	public TextAlignment HorizontalTextAlignment { get; set; }
	public TextAlignment VerticalTextAlignment { get; set; }
}

public static class Usage
{
	public static Box<int> Create() => new Box<int>().TextCenter();
}
