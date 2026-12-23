using CommunityToolkit.Maui.Markup;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Maui.Demo;

public class Badge : View, ITextAlignment
{
	public TextAlignment HorizontalTextAlignment { get; set; }
	public TextAlignment VerticalTextAlignment { get; set; }
}

public static class Usage
{
	public static Badge Create() => new Badge().TextCenter();
}
