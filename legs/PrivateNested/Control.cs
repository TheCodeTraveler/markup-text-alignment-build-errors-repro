using CommunityToolkit.Maui.Markup;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Repro;

public class ProfilePage : ContentPage
{
	private class Badge : View, ITextAlignment
	{
		public TextAlignment HorizontalTextAlignment { get; set; }
		public TextAlignment VerticalTextAlignment { get; set; }
	}

	public static void Create() => new Badge().TextCenter();
}
