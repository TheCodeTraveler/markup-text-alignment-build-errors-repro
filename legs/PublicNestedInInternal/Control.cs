using CommunityToolkit.Maui.Markup;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Repro;

internal class ProfilePage : ContentPage
{
	public class Badge : View, ITextAlignment
	{
		public TextAlignment HorizontalTextAlignment { get; set; }
		public TextAlignment VerticalTextAlignment { get; set; }
	}

	public static void Create() => new Badge().TextCenter();
}
