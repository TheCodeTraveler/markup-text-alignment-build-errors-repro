using CommunityToolkit.Maui.Markup;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Repro;

public class Badge : View, ITextAlignment
{
	public TextAlignment HorizontalTextAlignment => TextAlignment.Center;
	public TextAlignment VerticalTextAlignment => TextAlignment.Center;
}

public class Avatar : View, ITextAlignment
{
	TextAlignment ITextAlignment.HorizontalTextAlignment => TextAlignment.Center;
	TextAlignment ITextAlignment.VerticalTextAlignment => TextAlignment.Center;
}
