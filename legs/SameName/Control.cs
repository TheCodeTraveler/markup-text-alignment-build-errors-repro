using CommunityToolkit.Maui.Markup;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Repro.Cart
{
	public class Badge : View, ITextAlignment
	{
		public TextAlignment HorizontalTextAlignment { get; set; }
		public TextAlignment VerticalTextAlignment { get; set; }
	}
}

namespace Repro.Profile
{
	public class Badge : View, ITextAlignment
	{
		public TextAlignment HorizontalTextAlignment { get; set; }
		public TextAlignment VerticalTextAlignment { get; set; }
	}
}

namespace Repro
{
	public static class Usage
	{
		public static Cart.Badge CreateBadge() => new Cart.Badge().TextCenter();

		public static Label CreateLabel() => new Label().TextCenter();
	}
}
