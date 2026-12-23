using System.Numerics;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Repro;

public class Badge<T> : View, ITextAlignment where T : struct, INumber<T>
{
	public TextAlignment HorizontalTextAlignment { get; set; }
	public TextAlignment VerticalTextAlignment { get; set; }
}
