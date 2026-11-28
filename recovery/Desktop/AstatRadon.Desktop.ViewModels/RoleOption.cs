using System;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;

namespace AstatRadon.Desktop.ViewModels;

public sealed record RoleOption(string Id, string DisplayName, string Color)
{
	public Brush Brush => CreateBrush(Color);

	public static SolidColorBrush CreateBrush(string hex)
	{
		return new SolidColorBrush(ColorHelper.FromArgb(byte.MaxValue, Convert.ToByte(hex.Substring(1, 2), 16), Convert.ToByte(hex.Substring(3, 2), 16), Convert.ToByte(hex.Substring(5, 2), 16)));
	}
}
