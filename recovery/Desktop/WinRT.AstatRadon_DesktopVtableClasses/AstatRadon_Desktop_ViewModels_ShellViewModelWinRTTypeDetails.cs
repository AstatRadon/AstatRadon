using System.Runtime.InteropServices;
using ABI.System.ComponentModel;

namespace WinRT.AstatRadon_DesktopVtableClasses;

internal sealed class AstatRadon_Desktop_ViewModels_ShellViewModelWinRTTypeDetails : IWinRTExposedTypeDetails
{
	public ComWrappers.ComInterfaceEntry[] GetExposedInterfaces()
	{
		return new ComWrappers.ComInterfaceEntry[1]
		{
			new ComWrappers.ComInterfaceEntry
			{
				IID = INotifyPropertyChangedMethods.IID,
				Vtable = INotifyPropertyChangedMethods.AbiToProjectionVftablePtr
			}
		};
	}
}
