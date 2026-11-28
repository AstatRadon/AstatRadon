using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using AstatRadon.Desktop.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.XamlTypeInfo;
using Windows.ApplicationModel.Contacts;
using Windows.Globalization.NumberFormatting;
using Windows.UI;

namespace AstatRadon.Desktop.AstatRadon_Desktop_XamlTypeInfo;

[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
[DebuggerNonUserCode]
internal class XamlTypeInfoProvider
{
	private Dictionary<string, IXamlType> _xamlTypeCacheByName = new Dictionary<string, IXamlType>();

	private Dictionary<Type, IXamlType> _xamlTypeCacheByType = new Dictionary<Type, IXamlType>();

	private Dictionary<string, IXamlMember> _xamlMembers = new Dictionary<string, IXamlMember>();

	private string[] _typeNameTable;

	private Type[] _typeTable;

	private List<IXamlMetadataProvider> _otherProviders;

	private List<IXamlMetadataProvider> OtherProviders
	{
		get
		{
			if (_otherProviders == null)
			{
				List<IXamlMetadataProvider> list = new List<IXamlMetadataProvider>();
				IXamlMetadataProvider item = new XamlControlsXamlMetaDataProvider();
				list.Add(item);
				_otherProviders = list;
			}
			return _otherProviders;
		}
	}

	public IXamlType GetXamlTypeByType(Type type)
	{
		IXamlType value;
		lock (_xamlTypeCacheByType)
		{
			if (_xamlTypeCacheByType.TryGetValue(type, out value))
			{
				return value;
			}
			int num = LookupTypeIndexByType(type);
			if (num != -1)
			{
				value = CreateXamlType(num);
			}
			XamlUserType xamlUserType = value as XamlUserType;
			if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
			{
				IXamlType xamlType = CheckOtherMetadataProvidersForType(type);
				if (xamlType != null && (xamlType.IsConstructible || value == null))
				{
					value = xamlType;
				}
			}
			if (value != null)
			{
				_xamlTypeCacheByName.Add(value.FullName, value);
				_xamlTypeCacheByType.Add(value.UnderlyingType, value);
			}
		}
		return value;
	}

	public IXamlType GetXamlTypeByName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return null;
		}
		IXamlType value;
		lock (_xamlTypeCacheByType)
		{
			if (_xamlTypeCacheByName.TryGetValue(typeName, out value))
			{
				return value;
			}
			int num = LookupTypeIndexByName(typeName);
			if (num != -1)
			{
				value = CreateXamlType(num);
			}
			XamlUserType xamlUserType = value as XamlUserType;
			if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
			{
				IXamlType xamlType = CheckOtherMetadataProvidersForName(typeName);
				if (xamlType != null && (xamlType.IsConstructible || value == null))
				{
					value = xamlType;
				}
			}
			if (value != null)
			{
				_xamlTypeCacheByName.Add(value.FullName, value);
				_xamlTypeCacheByType.Add(value.UnderlyingType, value);
			}
		}
		return value;
	}

	public IXamlMember GetMemberByLongName(string longMemberName)
	{
		if (string.IsNullOrEmpty(longMemberName))
		{
			return null;
		}
		IXamlMember value;
		lock (_xamlMembers)
		{
			if (_xamlMembers.TryGetValue(longMemberName, out value))
			{
				return value;
			}
			value = CreateXamlMember(longMemberName);
			if (value != null)
			{
				_xamlMembers.Add(longMemberName, value);
			}
		}
		return value;
	}

	private void InitTypeTables()
	{
		_typeNameTable = new string[64];
		_typeNameTable[0] = "Microsoft.UI.Xaml.Controls.XamlControlsResources";
		_typeNameTable[1] = "Microsoft.UI.Xaml.ResourceDictionary";
		_typeNameTable[2] = "Object";
		_typeNameTable[3] = "Boolean";
		_typeNameTable[4] = "Microsoft.UI.Xaml.Controls.NavigationView";
		_typeNameTable[5] = "Microsoft.UI.Xaml.Controls.ContentControl";
		_typeNameTable[6] = "Microsoft.UI.Xaml.Controls.NavigationViewPaneDisplayMode";
		_typeNameTable[7] = "System.Enum";
		_typeNameTable[8] = "System.ValueType";
		_typeNameTable[9] = "Double";
		_typeNameTable[10] = "Microsoft.UI.Xaml.Controls.NavigationViewBackButtonVisible";
		_typeNameTable[11] = "System.Collections.Generic.IList`1<Object>";
		_typeNameTable[12] = "Microsoft.UI.Xaml.UIElement";
		_typeNameTable[13] = "Microsoft.UI.Xaml.Controls.AutoSuggestBox";
		_typeNameTable[14] = "Microsoft.UI.Xaml.Controls.NavigationViewDisplayMode";
		_typeNameTable[15] = "Microsoft.UI.Xaml.DataTemplate";
		_typeNameTable[16] = "Microsoft.UI.Xaml.Style";
		_typeNameTable[17] = "Microsoft.UI.Xaml.Controls.StyleSelector";
		_typeNameTable[18] = "Microsoft.UI.Xaml.Controls.DataTemplateSelector";
		_typeNameTable[19] = "Microsoft.UI.Xaml.Controls.NavigationViewOverflowLabelMode";
		_typeNameTable[20] = "String";
		_typeNameTable[21] = "Microsoft.UI.Xaml.Controls.NavigationViewSelectionFollowsFocus";
		_typeNameTable[22] = "Microsoft.UI.Xaml.Controls.NavigationViewShoulderNavigationEnabled";
		_typeNameTable[23] = "Microsoft.UI.Xaml.Controls.NavigationViewTemplateSettings";
		_typeNameTable[24] = "Microsoft.UI.Xaml.DependencyObject";
		_typeNameTable[25] = "Microsoft.UI.Xaml.Controls.ProgressRing";
		_typeNameTable[26] = "Microsoft.UI.Xaml.Controls.Control";
		_typeNameTable[27] = "Microsoft.UI.Xaml.Controls.ProgressRingTemplateSettings";
		_typeNameTable[28] = "Microsoft.UI.Xaml.Controls.NavigationViewItem";
		_typeNameTable[29] = "Microsoft.UI.Xaml.Controls.NavigationViewItemBase";
		_typeNameTable[30] = "Microsoft.UI.Xaml.Controls.IconElement";
		_typeNameTable[31] = "Microsoft.UI.Xaml.Controls.InfoBadge";
		_typeNameTable[32] = "Microsoft.UI.Xaml.Controls.NumberBox";
		_typeNameTable[33] = "Microsoft.UI.Xaml.Controls.NumberBoxSpinButtonPlacementMode";
		_typeNameTable[34] = "Windows.Globalization.NumberFormatting.INumberFormatter2";
		_typeNameTable[35] = "Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase";
		_typeNameTable[36] = "Microsoft.UI.Xaml.Media.SolidColorBrush";
		_typeNameTable[37] = "Microsoft.UI.Xaml.TextReadingOrder";
		_typeNameTable[38] = "Microsoft.UI.Xaml.Controls.NumberBoxValidationMode";
		_typeNameTable[39] = "Microsoft.UI.Xaml.Controls.InfoBar";
		_typeNameTable[40] = "Microsoft.UI.Xaml.Controls.InfoBarSeverity";
		_typeNameTable[41] = "Microsoft.UI.Xaml.Controls.Primitives.ButtonBase";
		_typeNameTable[42] = "System.Windows.Input.ICommand";
		_typeNameTable[43] = "Microsoft.UI.Xaml.Controls.IconSource";
		_typeNameTable[44] = "Microsoft.UI.Xaml.Controls.InfoBarTemplateSettings";
		_typeNameTable[45] = "Microsoft.UI.Xaml.Controls.Expander";
		_typeNameTable[46] = "Microsoft.UI.Xaml.Controls.ExpandDirection";
		_typeNameTable[47] = "Microsoft.UI.Xaml.Controls.ExpanderTemplateSettings";
		_typeNameTable[48] = "Microsoft.UI.Xaml.Controls.PersonPicture";
		_typeNameTable[49] = "Microsoft.UI.Xaml.Media.ImageSource";
		_typeNameTable[50] = "Int32";
		_typeNameTable[51] = "Windows.ApplicationModel.Contacts.Contact";
		_typeNameTable[52] = "Microsoft.UI.Xaml.Controls.PersonPictureTemplateSettings";
		_typeNameTable[53] = "Microsoft.UI.Xaml.Controls.ProgressBar";
		_typeNameTable[54] = "Microsoft.UI.Xaml.Controls.Primitives.RangeBase";
		_typeNameTable[55] = "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings";
		_typeNameTable[56] = "AstatRadon.Desktop.MainWindow";
		_typeNameTable[57] = "Microsoft.UI.Xaml.Window";
		_typeNameTable[58] = "AstatRadon.Desktop.ViewModels.ShellViewModel";
		_typeNameTable[59] = "CommunityToolkit.Mvvm.ComponentModel.ObservableObject";
		_typeNameTable[60] = "Windows.UI.Color";
		_typeNameTable[61] = "Byte";
		_typeNameTable[62] = "Microsoft.UI.Xaml.Controls.TreeViewNode";
		_typeNameTable[63] = "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>";
		_typeTable = new Type[64];
		_typeTable[0] = typeof(XamlControlsResources);
		_typeTable[1] = typeof(ResourceDictionary);
		_typeTable[2] = typeof(object);
		_typeTable[3] = typeof(bool);
		_typeTable[4] = typeof(NavigationView);
		_typeTable[5] = typeof(ContentControl);
		_typeTable[6] = typeof(NavigationViewPaneDisplayMode);
		_typeTable[7] = typeof(Enum);
		_typeTable[8] = typeof(ValueType);
		_typeTable[9] = typeof(double);
		_typeTable[10] = typeof(NavigationViewBackButtonVisible);
		_typeTable[11] = typeof(IList<object>);
		_typeTable[12] = typeof(UIElement);
		_typeTable[13] = typeof(AutoSuggestBox);
		_typeTable[14] = typeof(NavigationViewDisplayMode);
		_typeTable[15] = typeof(DataTemplate);
		_typeTable[16] = typeof(Style);
		_typeTable[17] = typeof(StyleSelector);
		_typeTable[18] = typeof(DataTemplateSelector);
		_typeTable[19] = typeof(NavigationViewOverflowLabelMode);
		_typeTable[20] = typeof(string);
		_typeTable[21] = typeof(NavigationViewSelectionFollowsFocus);
		_typeTable[22] = typeof(NavigationViewShoulderNavigationEnabled);
		_typeTable[23] = typeof(NavigationViewTemplateSettings);
		_typeTable[24] = typeof(DependencyObject);
		_typeTable[25] = typeof(ProgressRing);
		_typeTable[26] = typeof(Control);
		_typeTable[27] = typeof(ProgressRingTemplateSettings);
		_typeTable[28] = typeof(NavigationViewItem);
		_typeTable[29] = typeof(NavigationViewItemBase);
		_typeTable[30] = typeof(IconElement);
		_typeTable[31] = typeof(InfoBadge);
		_typeTable[32] = typeof(NumberBox);
		_typeTable[33] = typeof(NumberBoxSpinButtonPlacementMode);
		_typeTable[34] = typeof(INumberFormatter2);
		_typeTable[35] = typeof(FlyoutBase);
		_typeTable[36] = typeof(SolidColorBrush);
		_typeTable[37] = typeof(TextReadingOrder);
		_typeTable[38] = typeof(NumberBoxValidationMode);
		_typeTable[39] = typeof(InfoBar);
		_typeTable[40] = typeof(InfoBarSeverity);
		_typeTable[41] = typeof(ButtonBase);
		_typeTable[42] = typeof(ICommand);
		_typeTable[43] = typeof(IconSource);
		_typeTable[44] = typeof(InfoBarTemplateSettings);
		_typeTable[45] = typeof(Expander);
		_typeTable[46] = typeof(ExpandDirection);
		_typeTable[47] = typeof(ExpanderTemplateSettings);
		_typeTable[48] = typeof(PersonPicture);
		_typeTable[49] = typeof(ImageSource);
		_typeTable[50] = typeof(int);
		_typeTable[51] = typeof(Contact);
		_typeTable[52] = typeof(PersonPictureTemplateSettings);
		_typeTable[53] = typeof(ProgressBar);
		_typeTable[54] = typeof(RangeBase);
		_typeTable[55] = typeof(ProgressBarTemplateSettings);
		_typeTable[56] = typeof(MainWindow);
		_typeTable[57] = typeof(Window);
		_typeTable[58] = typeof(ShellViewModel);
		_typeTable[59] = typeof(ObservableObject);
		_typeTable[60] = typeof(Color);
		_typeTable[61] = typeof(byte);
		_typeTable[62] = typeof(TreeViewNode);
		_typeTable[63] = typeof(IList<TreeViewNode>);
	}

	private int LookupTypeIndexByName(string typeName)
	{
		if (_typeNameTable == null)
		{
			InitTypeTables();
		}
		for (int i = 0; i < _typeNameTable.Length; i++)
		{
			if (string.CompareOrdinal(_typeNameTable[i], typeName) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	private int LookupTypeIndexByType(Type type)
	{
		if (_typeTable == null)
		{
			InitTypeTables();
		}
		for (int i = 0; i < _typeTable.Length; i++)
		{
			if (type == _typeTable[i])
			{
				return i;
			}
		}
		return -1;
	}

	private object Activate_0_XamlControlsResources()
	{
		return new XamlControlsResources();
	}

	private object Activate_4_NavigationView()
	{
		return new NavigationView();
	}

	private object Activate_23_NavigationViewTemplateSettings()
	{
		return new NavigationViewTemplateSettings();
	}

	private object Activate_25_ProgressRing()
	{
		return new ProgressRing();
	}

	private object Activate_28_NavigationViewItem()
	{
		return new NavigationViewItem();
	}

	private object Activate_31_InfoBadge()
	{
		return new InfoBadge();
	}

	private object Activate_32_NumberBox()
	{
		return new NumberBox();
	}

	private object Activate_39_InfoBar()
	{
		return new InfoBar();
	}

	private object Activate_44_InfoBarTemplateSettings()
	{
		return new InfoBarTemplateSettings();
	}

	private object Activate_45_Expander()
	{
		return new Expander();
	}

	private object Activate_48_PersonPicture()
	{
		return new PersonPicture();
	}

	private object Activate_51_Contact()
	{
		return new Contact();
	}

	private object Activate_53_ProgressBar()
	{
		return new ProgressBar();
	}

	private object Activate_62_TreeViewNode()
	{
		return new TreeViewNode();
	}

	private void StaticInitializer_0_XamlControlsResources()
	{
		RuntimeHelpers.RunClassConstructor(typeof(XamlControlsResources).TypeHandle);
	}

	private void StaticInitializer_4_NavigationView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationView).TypeHandle);
	}

	private void StaticInitializer_6_NavigationViewPaneDisplayMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewPaneDisplayMode).TypeHandle);
	}

	private void StaticInitializer_7_Enum()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
	}

	private void StaticInitializer_8_ValueType()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ValueType).TypeHandle);
	}

	private void StaticInitializer_10_NavigationViewBackButtonVisible()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewBackButtonVisible).TypeHandle);
	}

	private void StaticInitializer_11_IList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IList<object>).TypeHandle);
	}

	private void StaticInitializer_14_NavigationViewDisplayMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewDisplayMode).TypeHandle);
	}

	private void StaticInitializer_19_NavigationViewOverflowLabelMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewOverflowLabelMode).TypeHandle);
	}

	private void StaticInitializer_21_NavigationViewSelectionFollowsFocus()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewSelectionFollowsFocus).TypeHandle);
	}

	private void StaticInitializer_22_NavigationViewShoulderNavigationEnabled()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewShoulderNavigationEnabled).TypeHandle);
	}

	private void StaticInitializer_23_NavigationViewTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_25_ProgressRing()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressRing).TypeHandle);
	}

	private void StaticInitializer_27_ProgressRingTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressRingTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_28_NavigationViewItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewItem).TypeHandle);
	}

	private void StaticInitializer_29_NavigationViewItemBase()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewItemBase).TypeHandle);
	}

	private void StaticInitializer_31_InfoBadge()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBadge).TypeHandle);
	}

	private void StaticInitializer_32_NumberBox()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBox).TypeHandle);
	}

	private void StaticInitializer_33_NumberBoxSpinButtonPlacementMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBoxSpinButtonPlacementMode).TypeHandle);
	}

	private void StaticInitializer_34_INumberFormatter2()
	{
		RuntimeHelpers.RunClassConstructor(typeof(INumberFormatter2).TypeHandle);
	}

	private void StaticInitializer_38_NumberBoxValidationMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBoxValidationMode).TypeHandle);
	}

	private void StaticInitializer_39_InfoBar()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBar).TypeHandle);
	}

	private void StaticInitializer_40_InfoBarSeverity()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBarSeverity).TypeHandle);
	}

	private void StaticInitializer_42_ICommand()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ICommand).TypeHandle);
	}

	private void StaticInitializer_44_InfoBarTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBarTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_45_Expander()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Expander).TypeHandle);
	}

	private void StaticInitializer_46_ExpandDirection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ExpandDirection).TypeHandle);
	}

	private void StaticInitializer_47_ExpanderTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ExpanderTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_48_PersonPicture()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PersonPicture).TypeHandle);
	}

	private void StaticInitializer_51_Contact()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Contact).TypeHandle);
	}

	private void StaticInitializer_52_PersonPictureTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PersonPictureTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_53_ProgressBar()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressBar).TypeHandle);
	}

	private void StaticInitializer_55_ProgressBarTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressBarTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_56_MainWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MainWindow).TypeHandle);
	}

	private void StaticInitializer_58_ShellViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ShellViewModel).TypeHandle);
	}

	private void StaticInitializer_59_ObservableObject()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableObject).TypeHandle);
	}

	private void StaticInitializer_60_Color()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Color).TypeHandle);
	}

	private void StaticInitializer_61_Byte()
	{
		RuntimeHelpers.RunClassConstructor(typeof(byte).TypeHandle);
	}

	private void StaticInitializer_62_TreeViewNode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TreeViewNode).TypeHandle);
	}

	private void StaticInitializer_63_IList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IList<TreeViewNode>).TypeHandle);
	}

	private void MapAdd_0_XamlControlsResources(object instance, object key, object item)
	{
		((IDictionary<object, object>)instance).Add(key, item);
	}

	private void VectorAdd_11_IList(object instance, object item)
	{
		((ICollection<object>)instance).Add(item);
	}

	private void VectorAdd_63_IList(object instance, object item)
	{
		ICollection<TreeViewNode> collection = (ICollection<TreeViewNode>)instance;
		TreeViewNode item2 = (TreeViewNode)item;
		collection.Add(item2);
	}

	private IXamlType CreateXamlType(int typeIndex)
	{
		XamlSystemBaseType result = null;
		string fullName = _typeNameTable[typeIndex];
		Type type = _typeTable[typeIndex];
		switch (typeIndex)
		{
		case 0:
		{
			XamlUserType xamlUserType37 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.ResourceDictionary"));
			xamlUserType37.Activator = Activate_0_XamlControlsResources;
			xamlUserType37.StaticInitializer = StaticInitializer_0_XamlControlsResources;
			xamlUserType37.DictionaryAdd = MapAdd_0_XamlControlsResources;
			xamlUserType37.AddMemberName("UseCompactResources");
			result = xamlUserType37;
			break;
		}
		case 1:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 2:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 3:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 4:
		{
			XamlUserType xamlUserType36 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentControl"));
			xamlUserType36.Activator = Activate_4_NavigationView;
			xamlUserType36.StaticInitializer = StaticInitializer_4_NavigationView;
			xamlUserType36.AddMemberName("PaneDisplayMode");
			xamlUserType36.AddMemberName("OpenPaneLength");
			xamlUserType36.AddMemberName("CompactPaneLength");
			xamlUserType36.AddMemberName("IsBackButtonVisible");
			xamlUserType36.AddMemberName("IsSettingsVisible");
			xamlUserType36.AddMemberName("AlwaysShowHeader");
			xamlUserType36.AddMemberName("MenuItems");
			xamlUserType36.AddMemberName("PaneFooter");
			xamlUserType36.AddMemberName("AutoSuggestBox");
			xamlUserType36.AddMemberName("CompactModeThresholdWidth");
			xamlUserType36.AddMemberName("ContentOverlay");
			xamlUserType36.AddMemberName("DisplayMode");
			xamlUserType36.AddMemberName("ExpandedModeThresholdWidth");
			xamlUserType36.AddMemberName("FooterMenuItems");
			xamlUserType36.AddMemberName("FooterMenuItemsSource");
			xamlUserType36.AddMemberName("Header");
			xamlUserType36.AddMemberName("HeaderTemplate");
			xamlUserType36.AddMemberName("IsBackEnabled");
			xamlUserType36.AddMemberName("IsPaneOpen");
			xamlUserType36.AddMemberName("IsPaneToggleButtonVisible");
			xamlUserType36.AddMemberName("IsPaneVisible");
			xamlUserType36.AddMemberName("IsTitleBarAutoPaddingEnabled");
			xamlUserType36.AddMemberName("MenuItemContainerStyle");
			xamlUserType36.AddMemberName("MenuItemContainerStyleSelector");
			xamlUserType36.AddMemberName("MenuItemTemplate");
			xamlUserType36.AddMemberName("MenuItemTemplateSelector");
			xamlUserType36.AddMemberName("MenuItemsSource");
			xamlUserType36.AddMemberName("OverflowLabelMode");
			xamlUserType36.AddMemberName("PaneCustomContent");
			xamlUserType36.AddMemberName("PaneHeader");
			xamlUserType36.AddMemberName("PaneTitle");
			xamlUserType36.AddMemberName("PaneToggleButtonStyle");
			xamlUserType36.AddMemberName("SelectedItem");
			xamlUserType36.AddMemberName("SelectionFollowsFocus");
			xamlUserType36.AddMemberName("SettingsItem");
			xamlUserType36.AddMemberName("ShoulderNavigationEnabled");
			xamlUserType36.AddMemberName("TemplateSettings");
			result = xamlUserType36;
			break;
		}
		case 5:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 6:
		{
			XamlUserType xamlUserType35 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType35.StaticInitializer = StaticInitializer_6_NavigationViewPaneDisplayMode;
			xamlUserType35.AddEnumValue("Auto", NavigationViewPaneDisplayMode.Auto);
			xamlUserType35.AddEnumValue("Left", NavigationViewPaneDisplayMode.Left);
			xamlUserType35.AddEnumValue("Top", NavigationViewPaneDisplayMode.Top);
			xamlUserType35.AddEnumValue("LeftCompact", NavigationViewPaneDisplayMode.LeftCompact);
			xamlUserType35.AddEnumValue("LeftMinimal", NavigationViewPaneDisplayMode.LeftMinimal);
			result = xamlUserType35;
			break;
		}
		case 7:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"))
			{
				StaticInitializer = StaticInitializer_7_Enum
			};
			break;
		case 8:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				StaticInitializer = StaticInitializer_8_ValueType
			};
			break;
		case 9:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 10:
		{
			XamlUserType xamlUserType34 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType34.StaticInitializer = StaticInitializer_10_NavigationViewBackButtonVisible;
			xamlUserType34.AddEnumValue("Collapsed", NavigationViewBackButtonVisible.Collapsed);
			xamlUserType34.AddEnumValue("Visible", NavigationViewBackButtonVisible.Visible);
			xamlUserType34.AddEnumValue("Auto", NavigationViewBackButtonVisible.Auto);
			result = xamlUserType34;
			break;
		}
		case 11:
		{
			XamlUserType xamlUserType33 = new XamlUserType(this, fullName, type, null);
			xamlUserType33.StaticInitializer = StaticInitializer_11_IList;
			xamlUserType33.CollectionAdd = VectorAdd_11_IList;
			xamlUserType33.SetIsReturnTypeStub();
			result = xamlUserType33;
			break;
		}
		case 12:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 13:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 14:
		{
			XamlUserType xamlUserType32 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType32.StaticInitializer = StaticInitializer_14_NavigationViewDisplayMode;
			xamlUserType32.AddEnumValue("Minimal", NavigationViewDisplayMode.Minimal);
			xamlUserType32.AddEnumValue("Compact", NavigationViewDisplayMode.Compact);
			xamlUserType32.AddEnumValue("Expanded", NavigationViewDisplayMode.Expanded);
			result = xamlUserType32;
			break;
		}
		case 15:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 16:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 17:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 18:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 19:
		{
			XamlUserType xamlUserType31 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType31.StaticInitializer = StaticInitializer_19_NavigationViewOverflowLabelMode;
			xamlUserType31.AddEnumValue("MoreLabel", NavigationViewOverflowLabelMode.MoreLabel);
			xamlUserType31.AddEnumValue("NoLabel", NavigationViewOverflowLabelMode.NoLabel);
			result = xamlUserType31;
			break;
		}
		case 20:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 21:
		{
			XamlUserType xamlUserType30 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType30.StaticInitializer = StaticInitializer_21_NavigationViewSelectionFollowsFocus;
			xamlUserType30.AddEnumValue("Disabled", NavigationViewSelectionFollowsFocus.Disabled);
			xamlUserType30.AddEnumValue("Enabled", NavigationViewSelectionFollowsFocus.Enabled);
			result = xamlUserType30;
			break;
		}
		case 22:
		{
			XamlUserType xamlUserType29 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType29.StaticInitializer = StaticInitializer_22_NavigationViewShoulderNavigationEnabled;
			xamlUserType29.AddEnumValue("WhenSelectionFollowsFocus", NavigationViewShoulderNavigationEnabled.WhenSelectionFollowsFocus);
			xamlUserType29.AddEnumValue("Always", NavigationViewShoulderNavigationEnabled.Always);
			xamlUserType29.AddEnumValue("Never", NavigationViewShoulderNavigationEnabled.Never);
			result = xamlUserType29;
			break;
		}
		case 23:
		{
			XamlUserType xamlUserType28 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType28.StaticInitializer = StaticInitializer_23_NavigationViewTemplateSettings;
			xamlUserType28.SetIsReturnTypeStub();
			result = xamlUserType28;
			break;
		}
		case 24:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 25:
		{
			XamlUserType xamlUserType27 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType27.Activator = Activate_25_ProgressRing;
			xamlUserType27.StaticInitializer = StaticInitializer_25_ProgressRing;
			xamlUserType27.AddMemberName("IsActive");
			xamlUserType27.AddMemberName("IsIndeterminate");
			xamlUserType27.AddMemberName("Maximum");
			xamlUserType27.AddMemberName("Minimum");
			xamlUserType27.AddMemberName("TemplateSettings");
			xamlUserType27.AddMemberName("Value");
			result = xamlUserType27;
			break;
		}
		case 26:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 27:
		{
			XamlUserType xamlUserType26 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType26.StaticInitializer = StaticInitializer_27_ProgressRingTemplateSettings;
			xamlUserType26.SetIsReturnTypeStub();
			result = xamlUserType26;
			break;
		}
		case 28:
		{
			XamlUserType xamlUserType25 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItemBase"));
			xamlUserType25.Activator = Activate_28_NavigationViewItem;
			xamlUserType25.StaticInitializer = StaticInitializer_28_NavigationViewItem;
			xamlUserType25.AddMemberName("Icon");
			xamlUserType25.AddMemberName("CompactPaneLength");
			xamlUserType25.AddMemberName("HasUnrealizedChildren");
			xamlUserType25.AddMemberName("InfoBadge");
			xamlUserType25.AddMemberName("IsChildSelected");
			xamlUserType25.AddMemberName("IsExpanded");
			xamlUserType25.AddMemberName("MenuItems");
			xamlUserType25.AddMemberName("MenuItemsSource");
			xamlUserType25.AddMemberName("SelectsOnInvoked");
			result = xamlUserType25;
			break;
		}
		case 29:
		{
			XamlUserType xamlUserType24 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentControl"));
			xamlUserType24.StaticInitializer = StaticInitializer_29_NavigationViewItemBase;
			xamlUserType24.AddMemberName("IsSelected");
			result = xamlUserType24;
			break;
		}
		case 30:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 31:
		{
			XamlUserType xamlUserType23 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType23.StaticInitializer = StaticInitializer_31_InfoBadge;
			xamlUserType23.SetIsReturnTypeStub();
			result = xamlUserType23;
			break;
		}
		case 32:
		{
			XamlUserType xamlUserType22 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType22.Activator = Activate_32_NumberBox;
			xamlUserType22.StaticInitializer = StaticInitializer_32_NumberBox;
			xamlUserType22.AddMemberName("Value");
			xamlUserType22.AddMemberName("Minimum");
			xamlUserType22.AddMemberName("Maximum");
			xamlUserType22.AddMemberName("SpinButtonPlacementMode");
			xamlUserType22.AddMemberName("Header");
			xamlUserType22.AddMemberName("AcceptsExpression");
			xamlUserType22.AddMemberName("Description");
			xamlUserType22.AddMemberName("HeaderTemplate");
			xamlUserType22.AddMemberName("IsWrapEnabled");
			xamlUserType22.AddMemberName("LargeChange");
			xamlUserType22.AddMemberName("NumberFormatter");
			xamlUserType22.AddMemberName("PlaceholderText");
			xamlUserType22.AddMemberName("PreventKeyboardDisplayOnProgrammaticFocus");
			xamlUserType22.AddMemberName("SelectionFlyout");
			xamlUserType22.AddMemberName("SelectionHighlightColor");
			xamlUserType22.AddMemberName("SmallChange");
			xamlUserType22.AddMemberName("Text");
			xamlUserType22.AddMemberName("TextReadingOrder");
			xamlUserType22.AddMemberName("ValidationMode");
			result = xamlUserType22;
			break;
		}
		case 33:
		{
			XamlUserType xamlUserType21 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType21.StaticInitializer = StaticInitializer_33_NumberBoxSpinButtonPlacementMode;
			xamlUserType21.AddEnumValue("Hidden", NumberBoxSpinButtonPlacementMode.Hidden);
			xamlUserType21.AddEnumValue("Compact", NumberBoxSpinButtonPlacementMode.Compact);
			xamlUserType21.AddEnumValue("Inline", NumberBoxSpinButtonPlacementMode.Inline);
			result = xamlUserType21;
			break;
		}
		case 34:
		{
			XamlUserType xamlUserType20 = new XamlUserType(this, fullName, type, null);
			xamlUserType20.StaticInitializer = StaticInitializer_34_INumberFormatter2;
			xamlUserType20.SetIsReturnTypeStub();
			result = xamlUserType20;
			break;
		}
		case 35:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 36:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 37:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 38:
		{
			XamlUserType xamlUserType19 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType19.StaticInitializer = StaticInitializer_38_NumberBoxValidationMode;
			xamlUserType19.AddEnumValue("InvalidInputOverwritten", NumberBoxValidationMode.InvalidInputOverwritten);
			xamlUserType19.AddEnumValue("Disabled", NumberBoxValidationMode.Disabled);
			result = xamlUserType19;
			break;
		}
		case 39:
		{
			XamlUserType xamlUserType18 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType18.Activator = Activate_39_InfoBar;
			xamlUserType18.StaticInitializer = StaticInitializer_39_InfoBar;
			xamlUserType18.SetContentPropertyName("Microsoft.UI.Xaml.Controls.InfoBar.Content");
			xamlUserType18.AddMemberName("Content");
			xamlUserType18.AddMemberName("IsOpen");
			xamlUserType18.AddMemberName("IsClosable");
			xamlUserType18.AddMemberName("Severity");
			xamlUserType18.AddMemberName("Title");
			xamlUserType18.AddMemberName("Message");
			xamlUserType18.AddMemberName("ActionButton");
			xamlUserType18.AddMemberName("CloseButtonCommand");
			xamlUserType18.AddMemberName("CloseButtonCommandParameter");
			xamlUserType18.AddMemberName("CloseButtonStyle");
			xamlUserType18.AddMemberName("ContentTemplate");
			xamlUserType18.AddMemberName("IconSource");
			xamlUserType18.AddMemberName("IsIconVisible");
			xamlUserType18.AddMemberName("TemplateSettings");
			result = xamlUserType18;
			break;
		}
		case 40:
		{
			XamlUserType xamlUserType17 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType17.StaticInitializer = StaticInitializer_40_InfoBarSeverity;
			xamlUserType17.AddEnumValue("Informational", InfoBarSeverity.Informational);
			xamlUserType17.AddEnumValue("Success", InfoBarSeverity.Success);
			xamlUserType17.AddEnumValue("Warning", InfoBarSeverity.Warning);
			xamlUserType17.AddEnumValue("Error", InfoBarSeverity.Error);
			result = xamlUserType17;
			break;
		}
		case 41:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 42:
		{
			XamlUserType xamlUserType16 = new XamlUserType(this, fullName, type, null);
			xamlUserType16.StaticInitializer = StaticInitializer_42_ICommand;
			xamlUserType16.SetIsReturnTypeStub();
			result = xamlUserType16;
			break;
		}
		case 43:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 44:
		{
			XamlUserType xamlUserType15 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType15.StaticInitializer = StaticInitializer_44_InfoBarTemplateSettings;
			xamlUserType15.SetIsReturnTypeStub();
			result = xamlUserType15;
			break;
		}
		case 45:
		{
			XamlUserType xamlUserType14 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentControl"));
			xamlUserType14.Activator = Activate_45_Expander;
			xamlUserType14.StaticInitializer = StaticInitializer_45_Expander;
			xamlUserType14.AddMemberName("ExpandDirection");
			xamlUserType14.AddMemberName("Header");
			xamlUserType14.AddMemberName("HeaderTemplate");
			xamlUserType14.AddMemberName("HeaderTemplateSelector");
			xamlUserType14.AddMemberName("IsExpanded");
			xamlUserType14.AddMemberName("TemplateSettings");
			result = xamlUserType14;
			break;
		}
		case 46:
		{
			XamlUserType xamlUserType13 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType13.StaticInitializer = StaticInitializer_46_ExpandDirection;
			xamlUserType13.AddEnumValue("Down", ExpandDirection.Down);
			xamlUserType13.AddEnumValue("Up", ExpandDirection.Up);
			result = xamlUserType13;
			break;
		}
		case 47:
		{
			XamlUserType xamlUserType12 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType12.StaticInitializer = StaticInitializer_47_ExpanderTemplateSettings;
			xamlUserType12.SetIsReturnTypeStub();
			result = xamlUserType12;
			break;
		}
		case 48:
		{
			XamlUserType xamlUserType11 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType11.Activator = Activate_48_PersonPicture;
			xamlUserType11.StaticInitializer = StaticInitializer_48_PersonPicture;
			xamlUserType11.AddMemberName("ProfilePicture");
			xamlUserType11.AddMemberName("DisplayName");
			xamlUserType11.AddMemberName("BadgeGlyph");
			xamlUserType11.AddMemberName("BadgeImageSource");
			xamlUserType11.AddMemberName("BadgeNumber");
			xamlUserType11.AddMemberName("BadgeText");
			xamlUserType11.AddMemberName("Contact");
			xamlUserType11.AddMemberName("Initials");
			xamlUserType11.AddMemberName("IsGroup");
			xamlUserType11.AddMemberName("PreferSmallImage");
			xamlUserType11.AddMemberName("TemplateSettings");
			result = xamlUserType11;
			break;
		}
		case 49:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 50:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 51:
		{
			XamlUserType xamlUserType10 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType10.StaticInitializer = StaticInitializer_51_Contact;
			xamlUserType10.SetIsReturnTypeStub();
			result = xamlUserType10;
			break;
		}
		case 52:
		{
			XamlUserType xamlUserType9 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType9.StaticInitializer = StaticInitializer_52_PersonPictureTemplateSettings;
			xamlUserType9.SetIsReturnTypeStub();
			result = xamlUserType9;
			break;
		}
		case 53:
		{
			XamlUserType xamlUserType8 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Primitives.RangeBase"));
			xamlUserType8.Activator = Activate_53_ProgressBar;
			xamlUserType8.StaticInitializer = StaticInitializer_53_ProgressBar;
			xamlUserType8.AddMemberName("IsIndeterminate");
			xamlUserType8.AddMemberName("ShowError");
			xamlUserType8.AddMemberName("ShowPaused");
			xamlUserType8.AddMemberName("TemplateSettings");
			result = xamlUserType8;
			break;
		}
		case 54:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 55:
		{
			XamlUserType xamlUserType7 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType7.StaticInitializer = StaticInitializer_55_ProgressBarTemplateSettings;
			xamlUserType7.SetIsReturnTypeStub();
			result = xamlUserType7;
			break;
		}
		case 56:
		{
			XamlUserType xamlUserType6 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType6.StaticInitializer = StaticInitializer_56_MainWindow;
			xamlUserType6.AddMemberName("VM");
			xamlUserType6.SetIsLocalType();
			result = xamlUserType6;
			break;
		}
		case 57:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 58:
		{
			XamlUserType xamlUserType5 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType5.StaticInitializer = StaticInitializer_58_ShellViewModel;
			xamlUserType5.SetIsReturnTypeStub();
			xamlUserType5.SetIsLocalType();
			result = xamlUserType5;
			break;
		}
		case 59:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				StaticInitializer = StaticInitializer_59_ObservableObject
			};
			break;
		case 60:
		{
			XamlUserType xamlUserType4 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType4.StaticInitializer = StaticInitializer_60_Color;
			xamlUserType4.AddMemberName("A");
			xamlUserType4.AddMemberName("R");
			xamlUserType4.AddMemberName("G");
			xamlUserType4.AddMemberName("B");
			result = xamlUserType4;
			break;
		}
		case 61:
		{
			XamlUserType xamlUserType3 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType3.StaticInitializer = StaticInitializer_61_Byte;
			xamlUserType3.SetIsReturnTypeStub();
			result = xamlUserType3;
			break;
		}
		case 62:
		{
			XamlUserType xamlUserType2 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType2.Activator = Activate_62_TreeViewNode;
			xamlUserType2.StaticInitializer = StaticInitializer_62_TreeViewNode;
			xamlUserType2.AddMemberName("Children");
			xamlUserType2.AddMemberName("Content");
			xamlUserType2.AddMemberName("Depth");
			xamlUserType2.AddMemberName("HasChildren");
			xamlUserType2.AddMemberName("HasUnrealizedChildren");
			xamlUserType2.AddMemberName("IsExpanded");
			xamlUserType2.AddMemberName("Parent");
			xamlUserType2.SetIsBindable();
			result = xamlUserType2;
			break;
		}
		case 63:
		{
			XamlUserType xamlUserType = new XamlUserType(this, fullName, type, null);
			xamlUserType.StaticInitializer = StaticInitializer_63_IList;
			xamlUserType.CollectionAdd = VectorAdd_63_IList;
			xamlUserType.SetIsReturnTypeStub();
			result = xamlUserType;
			break;
		}
		}
		return result;
	}

	private IXamlType CheckOtherMetadataProvidersForName(string typeName)
	{
		IXamlType xamlType = null;
		IXamlType result = null;
		foreach (IXamlMetadataProvider otherProvider in OtherProviders)
		{
			xamlType = otherProvider.GetXamlType(typeName);
			if (xamlType != null)
			{
				if (xamlType.IsConstructible)
				{
					return xamlType;
				}
				result = xamlType;
			}
		}
		return result;
	}

	private IXamlType CheckOtherMetadataProvidersForType(Type type)
	{
		IXamlType xamlType = null;
		IXamlType result = null;
		foreach (IXamlMetadataProvider otherProvider in OtherProviders)
		{
			xamlType = otherProvider.GetXamlType(type);
			if (xamlType != null)
			{
				if (xamlType.IsConstructible)
				{
					return xamlType;
				}
				result = xamlType;
			}
		}
		return result;
	}

	private object get_0_XamlControlsResources_UseCompactResources(object instance)
	{
		return ((XamlControlsResources)instance).UseCompactResources;
	}

	private void set_0_XamlControlsResources_UseCompactResources(object instance, object Value)
	{
		((XamlControlsResources)instance).UseCompactResources = (bool)Value;
	}

	private object get_1_NavigationView_PaneDisplayMode(object instance)
	{
		return ((NavigationView)instance).PaneDisplayMode;
	}

	private void set_1_NavigationView_PaneDisplayMode(object instance, object Value)
	{
		((NavigationView)instance).PaneDisplayMode = (NavigationViewPaneDisplayMode)Value;
	}

	private object get_2_NavigationView_OpenPaneLength(object instance)
	{
		return ((NavigationView)instance).OpenPaneLength;
	}

	private void set_2_NavigationView_OpenPaneLength(object instance, object Value)
	{
		((NavigationView)instance).OpenPaneLength = (double)Value;
	}

	private object get_3_NavigationView_CompactPaneLength(object instance)
	{
		return ((NavigationView)instance).CompactPaneLength;
	}

	private void set_3_NavigationView_CompactPaneLength(object instance, object Value)
	{
		((NavigationView)instance).CompactPaneLength = (double)Value;
	}

	private object get_4_NavigationView_IsBackButtonVisible(object instance)
	{
		return ((NavigationView)instance).IsBackButtonVisible;
	}

	private void set_4_NavigationView_IsBackButtonVisible(object instance, object Value)
	{
		((NavigationView)instance).IsBackButtonVisible = (NavigationViewBackButtonVisible)Value;
	}

	private object get_5_NavigationView_IsSettingsVisible(object instance)
	{
		return ((NavigationView)instance).IsSettingsVisible;
	}

	private void set_5_NavigationView_IsSettingsVisible(object instance, object Value)
	{
		((NavigationView)instance).IsSettingsVisible = (bool)Value;
	}

	private object get_6_NavigationView_AlwaysShowHeader(object instance)
	{
		return ((NavigationView)instance).AlwaysShowHeader;
	}

	private void set_6_NavigationView_AlwaysShowHeader(object instance, object Value)
	{
		((NavigationView)instance).AlwaysShowHeader = (bool)Value;
	}

	private object get_7_NavigationView_MenuItems(object instance)
	{
		return ((NavigationView)instance).MenuItems;
	}

	private object get_8_NavigationView_PaneFooter(object instance)
	{
		return ((NavigationView)instance).PaneFooter;
	}

	private void set_8_NavigationView_PaneFooter(object instance, object Value)
	{
		((NavigationView)instance).PaneFooter = (UIElement)Value;
	}

	private object get_9_NavigationView_AutoSuggestBox(object instance)
	{
		return ((NavigationView)instance).AutoSuggestBox;
	}

	private void set_9_NavigationView_AutoSuggestBox(object instance, object Value)
	{
		((NavigationView)instance).AutoSuggestBox = (AutoSuggestBox)Value;
	}

	private object get_10_NavigationView_CompactModeThresholdWidth(object instance)
	{
		return ((NavigationView)instance).CompactModeThresholdWidth;
	}

	private void set_10_NavigationView_CompactModeThresholdWidth(object instance, object Value)
	{
		((NavigationView)instance).CompactModeThresholdWidth = (double)Value;
	}

	private object get_11_NavigationView_ContentOverlay(object instance)
	{
		return ((NavigationView)instance).ContentOverlay;
	}

	private void set_11_NavigationView_ContentOverlay(object instance, object Value)
	{
		((NavigationView)instance).ContentOverlay = (UIElement)Value;
	}

	private object get_12_NavigationView_DisplayMode(object instance)
	{
		return ((NavigationView)instance).DisplayMode;
	}

	private object get_13_NavigationView_ExpandedModeThresholdWidth(object instance)
	{
		return ((NavigationView)instance).ExpandedModeThresholdWidth;
	}

	private void set_13_NavigationView_ExpandedModeThresholdWidth(object instance, object Value)
	{
		((NavigationView)instance).ExpandedModeThresholdWidth = (double)Value;
	}

	private object get_14_NavigationView_FooterMenuItems(object instance)
	{
		return ((NavigationView)instance).FooterMenuItems;
	}

	private object get_15_NavigationView_FooterMenuItemsSource(object instance)
	{
		return ((NavigationView)instance).FooterMenuItemsSource;
	}

	private void set_15_NavigationView_FooterMenuItemsSource(object instance, object Value)
	{
		((NavigationView)instance).FooterMenuItemsSource = Value;
	}

	private object get_16_NavigationView_Header(object instance)
	{
		return ((NavigationView)instance).Header;
	}

	private void set_16_NavigationView_Header(object instance, object Value)
	{
		((NavigationView)instance).Header = Value;
	}

	private object get_17_NavigationView_HeaderTemplate(object instance)
	{
		return ((NavigationView)instance).HeaderTemplate;
	}

	private void set_17_NavigationView_HeaderTemplate(object instance, object Value)
	{
		((NavigationView)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_18_NavigationView_IsBackEnabled(object instance)
	{
		return ((NavigationView)instance).IsBackEnabled;
	}

	private void set_18_NavigationView_IsBackEnabled(object instance, object Value)
	{
		((NavigationView)instance).IsBackEnabled = (bool)Value;
	}

	private object get_19_NavigationView_IsPaneOpen(object instance)
	{
		return ((NavigationView)instance).IsPaneOpen;
	}

	private void set_19_NavigationView_IsPaneOpen(object instance, object Value)
	{
		((NavigationView)instance).IsPaneOpen = (bool)Value;
	}

	private object get_20_NavigationView_IsPaneToggleButtonVisible(object instance)
	{
		return ((NavigationView)instance).IsPaneToggleButtonVisible;
	}

	private void set_20_NavigationView_IsPaneToggleButtonVisible(object instance, object Value)
	{
		((NavigationView)instance).IsPaneToggleButtonVisible = (bool)Value;
	}

	private object get_21_NavigationView_IsPaneVisible(object instance)
	{
		return ((NavigationView)instance).IsPaneVisible;
	}

	private void set_21_NavigationView_IsPaneVisible(object instance, object Value)
	{
		((NavigationView)instance).IsPaneVisible = (bool)Value;
	}

	private object get_22_NavigationView_IsTitleBarAutoPaddingEnabled(object instance)
	{
		return ((NavigationView)instance).IsTitleBarAutoPaddingEnabled;
	}

	private void set_22_NavigationView_IsTitleBarAutoPaddingEnabled(object instance, object Value)
	{
		((NavigationView)instance).IsTitleBarAutoPaddingEnabled = (bool)Value;
	}

	private object get_23_NavigationView_MenuItemContainerStyle(object instance)
	{
		return ((NavigationView)instance).MenuItemContainerStyle;
	}

	private void set_23_NavigationView_MenuItemContainerStyle(object instance, object Value)
	{
		((NavigationView)instance).MenuItemContainerStyle = (Style)Value;
	}

	private object get_24_NavigationView_MenuItemContainerStyleSelector(object instance)
	{
		return ((NavigationView)instance).MenuItemContainerStyleSelector;
	}

	private void set_24_NavigationView_MenuItemContainerStyleSelector(object instance, object Value)
	{
		((NavigationView)instance).MenuItemContainerStyleSelector = (StyleSelector)Value;
	}

	private object get_25_NavigationView_MenuItemTemplate(object instance)
	{
		return ((NavigationView)instance).MenuItemTemplate;
	}

	private void set_25_NavigationView_MenuItemTemplate(object instance, object Value)
	{
		((NavigationView)instance).MenuItemTemplate = (DataTemplate)Value;
	}

	private object get_26_NavigationView_MenuItemTemplateSelector(object instance)
	{
		return ((NavigationView)instance).MenuItemTemplateSelector;
	}

	private void set_26_NavigationView_MenuItemTemplateSelector(object instance, object Value)
	{
		((NavigationView)instance).MenuItemTemplateSelector = (DataTemplateSelector)Value;
	}

	private object get_27_NavigationView_MenuItemsSource(object instance)
	{
		return ((NavigationView)instance).MenuItemsSource;
	}

	private void set_27_NavigationView_MenuItemsSource(object instance, object Value)
	{
		((NavigationView)instance).MenuItemsSource = Value;
	}

	private object get_28_NavigationView_OverflowLabelMode(object instance)
	{
		return ((NavigationView)instance).OverflowLabelMode;
	}

	private void set_28_NavigationView_OverflowLabelMode(object instance, object Value)
	{
		((NavigationView)instance).OverflowLabelMode = (NavigationViewOverflowLabelMode)Value;
	}

	private object get_29_NavigationView_PaneCustomContent(object instance)
	{
		return ((NavigationView)instance).PaneCustomContent;
	}

	private void set_29_NavigationView_PaneCustomContent(object instance, object Value)
	{
		((NavigationView)instance).PaneCustomContent = (UIElement)Value;
	}

	private object get_30_NavigationView_PaneHeader(object instance)
	{
		return ((NavigationView)instance).PaneHeader;
	}

	private void set_30_NavigationView_PaneHeader(object instance, object Value)
	{
		((NavigationView)instance).PaneHeader = (UIElement)Value;
	}

	private object get_31_NavigationView_PaneTitle(object instance)
	{
		return ((NavigationView)instance).PaneTitle;
	}

	private void set_31_NavigationView_PaneTitle(object instance, object Value)
	{
		((NavigationView)instance).PaneTitle = (string)Value;
	}

	private object get_32_NavigationView_PaneToggleButtonStyle(object instance)
	{
		return ((NavigationView)instance).PaneToggleButtonStyle;
	}

	private void set_32_NavigationView_PaneToggleButtonStyle(object instance, object Value)
	{
		((NavigationView)instance).PaneToggleButtonStyle = (Style)Value;
	}

	private object get_33_NavigationView_SelectedItem(object instance)
	{
		return ((NavigationView)instance).SelectedItem;
	}

	private void set_33_NavigationView_SelectedItem(object instance, object Value)
	{
		((NavigationView)instance).SelectedItem = Value;
	}

	private object get_34_NavigationView_SelectionFollowsFocus(object instance)
	{
		return ((NavigationView)instance).SelectionFollowsFocus;
	}

	private void set_34_NavigationView_SelectionFollowsFocus(object instance, object Value)
	{
		((NavigationView)instance).SelectionFollowsFocus = (NavigationViewSelectionFollowsFocus)Value;
	}

	private object get_35_NavigationView_SettingsItem(object instance)
	{
		return ((NavigationView)instance).SettingsItem;
	}

	private object get_36_NavigationView_ShoulderNavigationEnabled(object instance)
	{
		return ((NavigationView)instance).ShoulderNavigationEnabled;
	}

	private void set_36_NavigationView_ShoulderNavigationEnabled(object instance, object Value)
	{
		((NavigationView)instance).ShoulderNavigationEnabled = (NavigationViewShoulderNavigationEnabled)Value;
	}

	private object get_37_NavigationView_TemplateSettings(object instance)
	{
		return ((NavigationView)instance).TemplateSettings;
	}

	private object get_38_ProgressRing_IsActive(object instance)
	{
		return ((ProgressRing)instance).IsActive;
	}

	private void set_38_ProgressRing_IsActive(object instance, object Value)
	{
		((ProgressRing)instance).IsActive = (bool)Value;
	}

	private object get_39_ProgressRing_IsIndeterminate(object instance)
	{
		return ((ProgressRing)instance).IsIndeterminate;
	}

	private void set_39_ProgressRing_IsIndeterminate(object instance, object Value)
	{
		((ProgressRing)instance).IsIndeterminate = (bool)Value;
	}

	private object get_40_ProgressRing_Maximum(object instance)
	{
		return ((ProgressRing)instance).Maximum;
	}

	private void set_40_ProgressRing_Maximum(object instance, object Value)
	{
		((ProgressRing)instance).Maximum = (double)Value;
	}

	private object get_41_ProgressRing_Minimum(object instance)
	{
		return ((ProgressRing)instance).Minimum;
	}

	private void set_41_ProgressRing_Minimum(object instance, object Value)
	{
		((ProgressRing)instance).Minimum = (double)Value;
	}

	private object get_42_ProgressRing_TemplateSettings(object instance)
	{
		return ((ProgressRing)instance).TemplateSettings;
	}

	private object get_43_ProgressRing_Value(object instance)
	{
		return ((ProgressRing)instance).Value;
	}

	private void set_43_ProgressRing_Value(object instance, object Value)
	{
		((ProgressRing)instance).Value = (double)Value;
	}

	private object get_44_NavigationViewItem_Icon(object instance)
	{
		return ((NavigationViewItem)instance).Icon;
	}

	private void set_44_NavigationViewItem_Icon(object instance, object Value)
	{
		((NavigationViewItem)instance).Icon = (IconElement)Value;
	}

	private object get_45_NavigationViewItem_CompactPaneLength(object instance)
	{
		return ((NavigationViewItem)instance).CompactPaneLength;
	}

	private object get_46_NavigationViewItem_HasUnrealizedChildren(object instance)
	{
		return ((NavigationViewItem)instance).HasUnrealizedChildren;
	}

	private void set_46_NavigationViewItem_HasUnrealizedChildren(object instance, object Value)
	{
		((NavigationViewItem)instance).HasUnrealizedChildren = (bool)Value;
	}

	private object get_47_NavigationViewItem_InfoBadge(object instance)
	{
		return ((NavigationViewItem)instance).InfoBadge;
	}

	private void set_47_NavigationViewItem_InfoBadge(object instance, object Value)
	{
		((NavigationViewItem)instance).InfoBadge = (InfoBadge)Value;
	}

	private object get_48_NavigationViewItem_IsChildSelected(object instance)
	{
		return ((NavigationViewItem)instance).IsChildSelected;
	}

	private void set_48_NavigationViewItem_IsChildSelected(object instance, object Value)
	{
		((NavigationViewItem)instance).IsChildSelected = (bool)Value;
	}

	private object get_49_NavigationViewItem_IsExpanded(object instance)
	{
		return ((NavigationViewItem)instance).IsExpanded;
	}

	private void set_49_NavigationViewItem_IsExpanded(object instance, object Value)
	{
		((NavigationViewItem)instance).IsExpanded = (bool)Value;
	}

	private object get_50_NavigationViewItem_MenuItems(object instance)
	{
		return ((NavigationViewItem)instance).MenuItems;
	}

	private object get_51_NavigationViewItem_MenuItemsSource(object instance)
	{
		return ((NavigationViewItem)instance).MenuItemsSource;
	}

	private void set_51_NavigationViewItem_MenuItemsSource(object instance, object Value)
	{
		((NavigationViewItem)instance).MenuItemsSource = Value;
	}

	private object get_52_NavigationViewItem_SelectsOnInvoked(object instance)
	{
		return ((NavigationViewItem)instance).SelectsOnInvoked;
	}

	private void set_52_NavigationViewItem_SelectsOnInvoked(object instance, object Value)
	{
		((NavigationViewItem)instance).SelectsOnInvoked = (bool)Value;
	}

	private object get_53_NavigationViewItemBase_IsSelected(object instance)
	{
		return ((NavigationViewItemBase)instance).IsSelected;
	}

	private void set_53_NavigationViewItemBase_IsSelected(object instance, object Value)
	{
		((NavigationViewItemBase)instance).IsSelected = (bool)Value;
	}

	private object get_54_NumberBox_Value(object instance)
	{
		return ((NumberBox)instance).Value;
	}

	private void set_54_NumberBox_Value(object instance, object Value)
	{
		((NumberBox)instance).Value = (double)Value;
	}

	private object get_55_NumberBox_Minimum(object instance)
	{
		return ((NumberBox)instance).Minimum;
	}

	private void set_55_NumberBox_Minimum(object instance, object Value)
	{
		((NumberBox)instance).Minimum = (double)Value;
	}

	private object get_56_NumberBox_Maximum(object instance)
	{
		return ((NumberBox)instance).Maximum;
	}

	private void set_56_NumberBox_Maximum(object instance, object Value)
	{
		((NumberBox)instance).Maximum = (double)Value;
	}

	private object get_57_NumberBox_SpinButtonPlacementMode(object instance)
	{
		return ((NumberBox)instance).SpinButtonPlacementMode;
	}

	private void set_57_NumberBox_SpinButtonPlacementMode(object instance, object Value)
	{
		((NumberBox)instance).SpinButtonPlacementMode = (NumberBoxSpinButtonPlacementMode)Value;
	}

	private object get_58_NumberBox_Header(object instance)
	{
		return ((NumberBox)instance).Header;
	}

	private void set_58_NumberBox_Header(object instance, object Value)
	{
		((NumberBox)instance).Header = Value;
	}

	private object get_59_NumberBox_AcceptsExpression(object instance)
	{
		return ((NumberBox)instance).AcceptsExpression;
	}

	private void set_59_NumberBox_AcceptsExpression(object instance, object Value)
	{
		((NumberBox)instance).AcceptsExpression = (bool)Value;
	}

	private object get_60_NumberBox_Description(object instance)
	{
		return ((NumberBox)instance).Description;
	}

	private void set_60_NumberBox_Description(object instance, object Value)
	{
		((NumberBox)instance).Description = Value;
	}

	private object get_61_NumberBox_HeaderTemplate(object instance)
	{
		return ((NumberBox)instance).HeaderTemplate;
	}

	private void set_61_NumberBox_HeaderTemplate(object instance, object Value)
	{
		((NumberBox)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_62_NumberBox_IsWrapEnabled(object instance)
	{
		return ((NumberBox)instance).IsWrapEnabled;
	}

	private void set_62_NumberBox_IsWrapEnabled(object instance, object Value)
	{
		((NumberBox)instance).IsWrapEnabled = (bool)Value;
	}

	private object get_63_NumberBox_LargeChange(object instance)
	{
		return ((NumberBox)instance).LargeChange;
	}

	private void set_63_NumberBox_LargeChange(object instance, object Value)
	{
		((NumberBox)instance).LargeChange = (double)Value;
	}

	private object get_64_NumberBox_NumberFormatter(object instance)
	{
		return ((NumberBox)instance).NumberFormatter;
	}

	private void set_64_NumberBox_NumberFormatter(object instance, object Value)
	{
		((NumberBox)instance).NumberFormatter = (INumberFormatter2)Value;
	}

	private object get_65_NumberBox_PlaceholderText(object instance)
	{
		return ((NumberBox)instance).PlaceholderText;
	}

	private void set_65_NumberBox_PlaceholderText(object instance, object Value)
	{
		((NumberBox)instance).PlaceholderText = (string)Value;
	}

	private object get_66_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus(object instance)
	{
		return ((NumberBox)instance).PreventKeyboardDisplayOnProgrammaticFocus;
	}

	private void set_66_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus(object instance, object Value)
	{
		((NumberBox)instance).PreventKeyboardDisplayOnProgrammaticFocus = (bool)Value;
	}

	private object get_67_NumberBox_SelectionFlyout(object instance)
	{
		return ((NumberBox)instance).SelectionFlyout;
	}

	private void set_67_NumberBox_SelectionFlyout(object instance, object Value)
	{
		((NumberBox)instance).SelectionFlyout = (FlyoutBase)Value;
	}

	private object get_68_NumberBox_SelectionHighlightColor(object instance)
	{
		return ((NumberBox)instance).SelectionHighlightColor;
	}

	private void set_68_NumberBox_SelectionHighlightColor(object instance, object Value)
	{
		((NumberBox)instance).SelectionHighlightColor = (SolidColorBrush)Value;
	}

	private object get_69_NumberBox_SmallChange(object instance)
	{
		return ((NumberBox)instance).SmallChange;
	}

	private void set_69_NumberBox_SmallChange(object instance, object Value)
	{
		((NumberBox)instance).SmallChange = (double)Value;
	}

	private object get_70_NumberBox_Text(object instance)
	{
		return ((NumberBox)instance).Text;
	}

	private void set_70_NumberBox_Text(object instance, object Value)
	{
		((NumberBox)instance).Text = (string)Value;
	}

	private object get_71_NumberBox_TextReadingOrder(object instance)
	{
		return ((NumberBox)instance).TextReadingOrder;
	}

	private void set_71_NumberBox_TextReadingOrder(object instance, object Value)
	{
		((NumberBox)instance).TextReadingOrder = (TextReadingOrder)Value;
	}

	private object get_72_NumberBox_ValidationMode(object instance)
	{
		return ((NumberBox)instance).ValidationMode;
	}

	private void set_72_NumberBox_ValidationMode(object instance, object Value)
	{
		((NumberBox)instance).ValidationMode = (NumberBoxValidationMode)Value;
	}

	private object get_73_InfoBar_Content(object instance)
	{
		return ((InfoBar)instance).Content;
	}

	private void set_73_InfoBar_Content(object instance, object Value)
	{
		((InfoBar)instance).Content = Value;
	}

	private object get_74_InfoBar_IsOpen(object instance)
	{
		return ((InfoBar)instance).IsOpen;
	}

	private void set_74_InfoBar_IsOpen(object instance, object Value)
	{
		((InfoBar)instance).IsOpen = (bool)Value;
	}

	private object get_75_InfoBar_IsClosable(object instance)
	{
		return ((InfoBar)instance).IsClosable;
	}

	private void set_75_InfoBar_IsClosable(object instance, object Value)
	{
		((InfoBar)instance).IsClosable = (bool)Value;
	}

	private object get_76_InfoBar_Severity(object instance)
	{
		return ((InfoBar)instance).Severity;
	}

	private void set_76_InfoBar_Severity(object instance, object Value)
	{
		((InfoBar)instance).Severity = (InfoBarSeverity)Value;
	}

	private object get_77_InfoBar_Title(object instance)
	{
		return ((InfoBar)instance).Title;
	}

	private void set_77_InfoBar_Title(object instance, object Value)
	{
		((InfoBar)instance).Title = (string)Value;
	}

	private object get_78_InfoBar_Message(object instance)
	{
		return ((InfoBar)instance).Message;
	}

	private void set_78_InfoBar_Message(object instance, object Value)
	{
		((InfoBar)instance).Message = (string)Value;
	}

	private object get_79_InfoBar_ActionButton(object instance)
	{
		return ((InfoBar)instance).ActionButton;
	}

	private void set_79_InfoBar_ActionButton(object instance, object Value)
	{
		((InfoBar)instance).ActionButton = (ButtonBase)Value;
	}

	private object get_80_InfoBar_CloseButtonCommand(object instance)
	{
		return ((InfoBar)instance).CloseButtonCommand;
	}

	private void set_80_InfoBar_CloseButtonCommand(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonCommand = (ICommand)Value;
	}

	private object get_81_InfoBar_CloseButtonCommandParameter(object instance)
	{
		return ((InfoBar)instance).CloseButtonCommandParameter;
	}

	private void set_81_InfoBar_CloseButtonCommandParameter(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonCommandParameter = Value;
	}

	private object get_82_InfoBar_CloseButtonStyle(object instance)
	{
		return ((InfoBar)instance).CloseButtonStyle;
	}

	private void set_82_InfoBar_CloseButtonStyle(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonStyle = (Style)Value;
	}

	private object get_83_InfoBar_ContentTemplate(object instance)
	{
		return ((InfoBar)instance).ContentTemplate;
	}

	private void set_83_InfoBar_ContentTemplate(object instance, object Value)
	{
		((InfoBar)instance).ContentTemplate = (DataTemplate)Value;
	}

	private object get_84_InfoBar_IconSource(object instance)
	{
		return ((InfoBar)instance).IconSource;
	}

	private void set_84_InfoBar_IconSource(object instance, object Value)
	{
		((InfoBar)instance).IconSource = (IconSource)Value;
	}

	private object get_85_InfoBar_IsIconVisible(object instance)
	{
		return ((InfoBar)instance).IsIconVisible;
	}

	private void set_85_InfoBar_IsIconVisible(object instance, object Value)
	{
		((InfoBar)instance).IsIconVisible = (bool)Value;
	}

	private object get_86_InfoBar_TemplateSettings(object instance)
	{
		return ((InfoBar)instance).TemplateSettings;
	}

	private object get_87_Expander_ExpandDirection(object instance)
	{
		return ((Expander)instance).ExpandDirection;
	}

	private void set_87_Expander_ExpandDirection(object instance, object Value)
	{
		((Expander)instance).ExpandDirection = (ExpandDirection)Value;
	}

	private object get_88_Expander_Header(object instance)
	{
		return ((Expander)instance).Header;
	}

	private void set_88_Expander_Header(object instance, object Value)
	{
		((Expander)instance).Header = Value;
	}

	private object get_89_Expander_HeaderTemplate(object instance)
	{
		return ((Expander)instance).HeaderTemplate;
	}

	private void set_89_Expander_HeaderTemplate(object instance, object Value)
	{
		((Expander)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_90_Expander_HeaderTemplateSelector(object instance)
	{
		return ((Expander)instance).HeaderTemplateSelector;
	}

	private void set_90_Expander_HeaderTemplateSelector(object instance, object Value)
	{
		((Expander)instance).HeaderTemplateSelector = (DataTemplateSelector)Value;
	}

	private object get_91_Expander_IsExpanded(object instance)
	{
		return ((Expander)instance).IsExpanded;
	}

	private void set_91_Expander_IsExpanded(object instance, object Value)
	{
		((Expander)instance).IsExpanded = (bool)Value;
	}

	private object get_92_Expander_TemplateSettings(object instance)
	{
		return ((Expander)instance).TemplateSettings;
	}

	private object get_93_PersonPicture_ProfilePicture(object instance)
	{
		return ((PersonPicture)instance).ProfilePicture;
	}

	private void set_93_PersonPicture_ProfilePicture(object instance, object Value)
	{
		((PersonPicture)instance).ProfilePicture = (ImageSource)Value;
	}

	private object get_94_PersonPicture_DisplayName(object instance)
	{
		return ((PersonPicture)instance).DisplayName;
	}

	private void set_94_PersonPicture_DisplayName(object instance, object Value)
	{
		((PersonPicture)instance).DisplayName = (string)Value;
	}

	private object get_95_PersonPicture_BadgeGlyph(object instance)
	{
		return ((PersonPicture)instance).BadgeGlyph;
	}

	private void set_95_PersonPicture_BadgeGlyph(object instance, object Value)
	{
		((PersonPicture)instance).BadgeGlyph = (string)Value;
	}

	private object get_96_PersonPicture_BadgeImageSource(object instance)
	{
		return ((PersonPicture)instance).BadgeImageSource;
	}

	private void set_96_PersonPicture_BadgeImageSource(object instance, object Value)
	{
		((PersonPicture)instance).BadgeImageSource = (ImageSource)Value;
	}

	private object get_97_PersonPicture_BadgeNumber(object instance)
	{
		return ((PersonPicture)instance).BadgeNumber;
	}

	private void set_97_PersonPicture_BadgeNumber(object instance, object Value)
	{
		((PersonPicture)instance).BadgeNumber = (int)Value;
	}

	private object get_98_PersonPicture_BadgeText(object instance)
	{
		return ((PersonPicture)instance).BadgeText;
	}

	private void set_98_PersonPicture_BadgeText(object instance, object Value)
	{
		((PersonPicture)instance).BadgeText = (string)Value;
	}

	private object get_99_PersonPicture_Contact(object instance)
	{
		return ((PersonPicture)instance).Contact;
	}

	private void set_99_PersonPicture_Contact(object instance, object Value)
	{
		((PersonPicture)instance).Contact = (Contact)Value;
	}

	private object get_100_PersonPicture_Initials(object instance)
	{
		return ((PersonPicture)instance).Initials;
	}

	private void set_100_PersonPicture_Initials(object instance, object Value)
	{
		((PersonPicture)instance).Initials = (string)Value;
	}

	private object get_101_PersonPicture_IsGroup(object instance)
	{
		return ((PersonPicture)instance).IsGroup;
	}

	private void set_101_PersonPicture_IsGroup(object instance, object Value)
	{
		((PersonPicture)instance).IsGroup = (bool)Value;
	}

	private object get_102_PersonPicture_PreferSmallImage(object instance)
	{
		return ((PersonPicture)instance).PreferSmallImage;
	}

	private void set_102_PersonPicture_PreferSmallImage(object instance, object Value)
	{
		((PersonPicture)instance).PreferSmallImage = (bool)Value;
	}

	private object get_103_PersonPicture_TemplateSettings(object instance)
	{
		return ((PersonPicture)instance).TemplateSettings;
	}

	private object get_104_ProgressBar_IsIndeterminate(object instance)
	{
		return ((ProgressBar)instance).IsIndeterminate;
	}

	private void set_104_ProgressBar_IsIndeterminate(object instance, object Value)
	{
		((ProgressBar)instance).IsIndeterminate = (bool)Value;
	}

	private object get_105_ProgressBar_ShowError(object instance)
	{
		return ((ProgressBar)instance).ShowError;
	}

	private void set_105_ProgressBar_ShowError(object instance, object Value)
	{
		((ProgressBar)instance).ShowError = (bool)Value;
	}

	private object get_106_ProgressBar_ShowPaused(object instance)
	{
		return ((ProgressBar)instance).ShowPaused;
	}

	private void set_106_ProgressBar_ShowPaused(object instance, object Value)
	{
		((ProgressBar)instance).ShowPaused = (bool)Value;
	}

	private object get_107_ProgressBar_TemplateSettings(object instance)
	{
		return ((ProgressBar)instance).TemplateSettings;
	}

	private object get_108_MainWindow_VM(object instance)
	{
		return ((MainWindow)instance).VM;
	}

	private object get_109_Color_A(object instance)
	{
		return ((Color)instance).A;
	}

	private void set_109_Color_A(object instance, object Value)
	{
		Color color = (Color)instance;
		color.A = (byte)Value;
	}

	private object get_110_Color_R(object instance)
	{
		return ((Color)instance).R;
	}

	private void set_110_Color_R(object instance, object Value)
	{
		Color color = (Color)instance;
		color.R = (byte)Value;
	}

	private object get_111_Color_G(object instance)
	{
		return ((Color)instance).G;
	}

	private void set_111_Color_G(object instance, object Value)
	{
		Color color = (Color)instance;
		color.G = (byte)Value;
	}

	private object get_112_Color_B(object instance)
	{
		return ((Color)instance).B;
	}

	private void set_112_Color_B(object instance, object Value)
	{
		Color color = (Color)instance;
		color.B = (byte)Value;
	}

	private object get_113_TreeViewNode_Children(object instance)
	{
		return ((TreeViewNode)instance).Children;
	}

	private object get_114_TreeViewNode_Content(object instance)
	{
		return ((TreeViewNode)instance).Content;
	}

	private void set_114_TreeViewNode_Content(object instance, object Value)
	{
		((TreeViewNode)instance).Content = Value;
	}

	private object get_115_TreeViewNode_Depth(object instance)
	{
		return ((TreeViewNode)instance).Depth;
	}

	private object get_116_TreeViewNode_HasChildren(object instance)
	{
		return ((TreeViewNode)instance).HasChildren;
	}

	private object get_117_TreeViewNode_HasUnrealizedChildren(object instance)
	{
		return ((TreeViewNode)instance).HasUnrealizedChildren;
	}

	private void set_117_TreeViewNode_HasUnrealizedChildren(object instance, object Value)
	{
		((TreeViewNode)instance).HasUnrealizedChildren = (bool)Value;
	}

	private object get_118_TreeViewNode_IsExpanded(object instance)
	{
		return ((TreeViewNode)instance).IsExpanded;
	}

	private void set_118_TreeViewNode_IsExpanded(object instance, object Value)
	{
		((TreeViewNode)instance).IsExpanded = (bool)Value;
	}

	private object get_119_TreeViewNode_Parent(object instance)
	{
		return ((TreeViewNode)instance).Parent;
	}

	private IXamlMember CreateXamlMember(string longMemberName)
	{
		XamlMember xamlMember = null;
		switch (longMemberName)
		{
		case "Microsoft.UI.Xaml.Controls.XamlControlsResources.UseCompactResources":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.XamlControlsResources");
			xamlMember = new XamlMember(this, "UseCompactResources", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_0_XamlControlsResources_UseCompactResources;
			xamlMember.Setter = set_0_XamlControlsResources_UseCompactResources;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneDisplayMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneDisplayMode", "Microsoft.UI.Xaml.Controls.NavigationViewPaneDisplayMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_1_NavigationView_PaneDisplayMode;
			xamlMember.Setter = set_1_NavigationView_PaneDisplayMode;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.OpenPaneLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "OpenPaneLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_2_NavigationView_OpenPaneLength;
			xamlMember.Setter = set_2_NavigationView_OpenPaneLength;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.CompactPaneLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "CompactPaneLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_3_NavigationView_CompactPaneLength;
			xamlMember.Setter = set_3_NavigationView_CompactPaneLength;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsBackButtonVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsBackButtonVisible", "Microsoft.UI.Xaml.Controls.NavigationViewBackButtonVisible");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_4_NavigationView_IsBackButtonVisible;
			xamlMember.Setter = set_4_NavigationView_IsBackButtonVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsSettingsVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsSettingsVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_5_NavigationView_IsSettingsVisible;
			xamlMember.Setter = set_5_NavigationView_IsSettingsVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.AlwaysShowHeader":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "AlwaysShowHeader", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_6_NavigationView_AlwaysShowHeader;
			xamlMember.Setter = set_6_NavigationView_AlwaysShowHeader;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItems", "System.Collections.Generic.IList`1<Object>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_7_NavigationView_MenuItems;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneFooter":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneFooter", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_8_NavigationView_PaneFooter;
			xamlMember.Setter = set_8_NavigationView_PaneFooter;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.AutoSuggestBox":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "AutoSuggestBox", "Microsoft.UI.Xaml.Controls.AutoSuggestBox");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_9_NavigationView_AutoSuggestBox;
			xamlMember.Setter = set_9_NavigationView_AutoSuggestBox;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.CompactModeThresholdWidth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "CompactModeThresholdWidth", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_10_NavigationView_CompactModeThresholdWidth;
			xamlMember.Setter = set_10_NavigationView_CompactModeThresholdWidth;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.ContentOverlay":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "ContentOverlay", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_11_NavigationView_ContentOverlay;
			xamlMember.Setter = set_11_NavigationView_ContentOverlay;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.DisplayMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "DisplayMode", "Microsoft.UI.Xaml.Controls.NavigationViewDisplayMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_12_NavigationView_DisplayMode;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.ExpandedModeThresholdWidth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "ExpandedModeThresholdWidth", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_13_NavigationView_ExpandedModeThresholdWidth;
			xamlMember.Setter = set_13_NavigationView_ExpandedModeThresholdWidth;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.FooterMenuItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "FooterMenuItems", "System.Collections.Generic.IList`1<Object>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_14_NavigationView_FooterMenuItems;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.FooterMenuItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "FooterMenuItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_15_NavigationView_FooterMenuItemsSource;
			xamlMember.Setter = set_15_NavigationView_FooterMenuItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_16_NavigationView_Header;
			xamlMember.Setter = set_16_NavigationView_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_17_NavigationView_HeaderTemplate;
			xamlMember.Setter = set_17_NavigationView_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsBackEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsBackEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_18_NavigationView_IsBackEnabled;
			xamlMember.Setter = set_18_NavigationView_IsBackEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsPaneOpen":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsPaneOpen", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_19_NavigationView_IsPaneOpen;
			xamlMember.Setter = set_19_NavigationView_IsPaneOpen;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsPaneToggleButtonVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsPaneToggleButtonVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_20_NavigationView_IsPaneToggleButtonVisible;
			xamlMember.Setter = set_20_NavigationView_IsPaneToggleButtonVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsPaneVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsPaneVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_21_NavigationView_IsPaneVisible;
			xamlMember.Setter = set_21_NavigationView_IsPaneVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsTitleBarAutoPaddingEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsTitleBarAutoPaddingEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_22_NavigationView_IsTitleBarAutoPaddingEnabled;
			xamlMember.Setter = set_22_NavigationView_IsTitleBarAutoPaddingEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemContainerStyle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemContainerStyle", "Microsoft.UI.Xaml.Style");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_23_NavigationView_MenuItemContainerStyle;
			xamlMember.Setter = set_23_NavigationView_MenuItemContainerStyle;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemContainerStyleSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemContainerStyleSelector", "Microsoft.UI.Xaml.Controls.StyleSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_24_NavigationView_MenuItemContainerStyleSelector;
			xamlMember.Setter = set_24_NavigationView_MenuItemContainerStyleSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_25_NavigationView_MenuItemTemplate;
			xamlMember.Setter = set_25_NavigationView_MenuItemTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemTemplateSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemTemplateSelector", "Microsoft.UI.Xaml.Controls.DataTemplateSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_26_NavigationView_MenuItemTemplateSelector;
			xamlMember.Setter = set_26_NavigationView_MenuItemTemplateSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_27_NavigationView_MenuItemsSource;
			xamlMember.Setter = set_27_NavigationView_MenuItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.OverflowLabelMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "OverflowLabelMode", "Microsoft.UI.Xaml.Controls.NavigationViewOverflowLabelMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_28_NavigationView_OverflowLabelMode;
			xamlMember.Setter = set_28_NavigationView_OverflowLabelMode;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneCustomContent":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneCustomContent", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_29_NavigationView_PaneCustomContent;
			xamlMember.Setter = set_29_NavigationView_PaneCustomContent;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneHeader":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneHeader", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_30_NavigationView_PaneHeader;
			xamlMember.Setter = set_30_NavigationView_PaneHeader;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneTitle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneTitle", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_31_NavigationView_PaneTitle;
			xamlMember.Setter = set_31_NavigationView_PaneTitle;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneToggleButtonStyle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneToggleButtonStyle", "Microsoft.UI.Xaml.Style");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_32_NavigationView_PaneToggleButtonStyle;
			xamlMember.Setter = set_32_NavigationView_PaneToggleButtonStyle;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.SelectedItem":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "SelectedItem", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_33_NavigationView_SelectedItem;
			xamlMember.Setter = set_33_NavigationView_SelectedItem;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.SelectionFollowsFocus":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "SelectionFollowsFocus", "Microsoft.UI.Xaml.Controls.NavigationViewSelectionFollowsFocus");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_34_NavigationView_SelectionFollowsFocus;
			xamlMember.Setter = set_34_NavigationView_SelectionFollowsFocus;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.SettingsItem":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "SettingsItem", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_35_NavigationView_SettingsItem;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.ShoulderNavigationEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "ShoulderNavigationEnabled", "Microsoft.UI.Xaml.Controls.NavigationViewShoulderNavigationEnabled");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_36_NavigationView_ShoulderNavigationEnabled;
			xamlMember.Setter = set_36_NavigationView_ShoulderNavigationEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.NavigationViewTemplateSettings");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_37_NavigationView_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.IsActive":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "IsActive", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_38_ProgressRing_IsActive;
			xamlMember.Setter = set_38_ProgressRing_IsActive;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.IsIndeterminate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_39_ProgressRing_IsIndeterminate;
			xamlMember.Setter = set_39_ProgressRing_IsIndeterminate;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Maximum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Maximum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_40_ProgressRing_Maximum;
			xamlMember.Setter = set_40_ProgressRing_Maximum;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Minimum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Minimum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_41_ProgressRing_Minimum;
			xamlMember.Setter = set_41_ProgressRing_Minimum;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressRingTemplateSettings");
			xamlMember.Getter = get_42_ProgressRing_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Value":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Value", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_43_ProgressRing_Value;
			xamlMember.Setter = set_43_ProgressRing_Value;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.Icon":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "Icon", "Microsoft.UI.Xaml.Controls.IconElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_44_NavigationViewItem_Icon;
			xamlMember.Setter = set_44_NavigationViewItem_Icon;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.CompactPaneLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "CompactPaneLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_45_NavigationViewItem_CompactPaneLength;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.HasUnrealizedChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "HasUnrealizedChildren", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_46_NavigationViewItem_HasUnrealizedChildren;
			xamlMember.Setter = set_46_NavigationViewItem_HasUnrealizedChildren;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.InfoBadge":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "InfoBadge", "Microsoft.UI.Xaml.Controls.InfoBadge");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_47_NavigationViewItem_InfoBadge;
			xamlMember.Setter = set_47_NavigationViewItem_InfoBadge;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.IsChildSelected":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "IsChildSelected", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_48_NavigationViewItem_IsChildSelected;
			xamlMember.Setter = set_48_NavigationViewItem_IsChildSelected;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_49_NavigationViewItem_IsExpanded;
			xamlMember.Setter = set_49_NavigationViewItem_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.MenuItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "MenuItems", "System.Collections.Generic.IList`1<Object>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_50_NavigationViewItem_MenuItems;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.MenuItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "MenuItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_51_NavigationViewItem_MenuItemsSource;
			xamlMember.Setter = set_51_NavigationViewItem_MenuItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.SelectsOnInvoked":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "SelectsOnInvoked", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_52_NavigationViewItem_SelectsOnInvoked;
			xamlMember.Setter = set_52_NavigationViewItem_SelectsOnInvoked;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItemBase.IsSelected":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItemBase");
			xamlMember = new XamlMember(this, "IsSelected", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_53_NavigationViewItemBase_IsSelected;
			xamlMember.Setter = set_53_NavigationViewItemBase_IsSelected;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Value":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Value", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_54_NumberBox_Value;
			xamlMember.Setter = set_54_NumberBox_Value;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Minimum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Minimum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_55_NumberBox_Minimum;
			xamlMember.Setter = set_55_NumberBox_Minimum;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Maximum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Maximum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_56_NumberBox_Maximum;
			xamlMember.Setter = set_56_NumberBox_Maximum;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SpinButtonPlacementMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SpinButtonPlacementMode", "Microsoft.UI.Xaml.Controls.NumberBoxSpinButtonPlacementMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_57_NumberBox_SpinButtonPlacementMode;
			xamlMember.Setter = set_57_NumberBox_SpinButtonPlacementMode;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_58_NumberBox_Header;
			xamlMember.Setter = set_58_NumberBox_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.AcceptsExpression":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "AcceptsExpression", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_59_NumberBox_AcceptsExpression;
			xamlMember.Setter = set_59_NumberBox_AcceptsExpression;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Description":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Description", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_60_NumberBox_Description;
			xamlMember.Setter = set_60_NumberBox_Description;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_61_NumberBox_HeaderTemplate;
			xamlMember.Setter = set_61_NumberBox_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.IsWrapEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "IsWrapEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_62_NumberBox_IsWrapEnabled;
			xamlMember.Setter = set_62_NumberBox_IsWrapEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.LargeChange":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "LargeChange", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_63_NumberBox_LargeChange;
			xamlMember.Setter = set_63_NumberBox_LargeChange;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.NumberFormatter":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "NumberFormatter", "Windows.Globalization.NumberFormatting.INumberFormatter2");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_64_NumberBox_NumberFormatter;
			xamlMember.Setter = set_64_NumberBox_NumberFormatter;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.PlaceholderText":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "PlaceholderText", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_65_NumberBox_PlaceholderText;
			xamlMember.Setter = set_65_NumberBox_PlaceholderText;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.PreventKeyboardDisplayOnProgrammaticFocus":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "PreventKeyboardDisplayOnProgrammaticFocus", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_66_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus;
			xamlMember.Setter = set_66_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SelectionFlyout":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SelectionFlyout", "Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_67_NumberBox_SelectionFlyout;
			xamlMember.Setter = set_67_NumberBox_SelectionFlyout;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SelectionHighlightColor":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SelectionHighlightColor", "Microsoft.UI.Xaml.Media.SolidColorBrush");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_68_NumberBox_SelectionHighlightColor;
			xamlMember.Setter = set_68_NumberBox_SelectionHighlightColor;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SmallChange":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SmallChange", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_69_NumberBox_SmallChange;
			xamlMember.Setter = set_69_NumberBox_SmallChange;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Text":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Text", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_70_NumberBox_Text;
			xamlMember.Setter = set_70_NumberBox_Text;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.TextReadingOrder":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "TextReadingOrder", "Microsoft.UI.Xaml.TextReadingOrder");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_71_NumberBox_TextReadingOrder;
			xamlMember.Setter = set_71_NumberBox_TextReadingOrder;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.ValidationMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "ValidationMode", "Microsoft.UI.Xaml.Controls.NumberBoxValidationMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_72_NumberBox_ValidationMode;
			xamlMember.Setter = set_72_NumberBox_ValidationMode;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Content":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Content", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_73_InfoBar_Content;
			xamlMember.Setter = set_73_InfoBar_Content;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsOpen":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsOpen", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_74_InfoBar_IsOpen;
			xamlMember.Setter = set_74_InfoBar_IsOpen;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsClosable":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsClosable", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_75_InfoBar_IsClosable;
			xamlMember.Setter = set_75_InfoBar_IsClosable;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Severity":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Severity", "Microsoft.UI.Xaml.Controls.InfoBarSeverity");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_76_InfoBar_Severity;
			xamlMember.Setter = set_76_InfoBar_Severity;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Title":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Title", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_77_InfoBar_Title;
			xamlMember.Setter = set_77_InfoBar_Title;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Message":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Message", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_78_InfoBar_Message;
			xamlMember.Setter = set_78_InfoBar_Message;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.ActionButton":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "ActionButton", "Microsoft.UI.Xaml.Controls.Primitives.ButtonBase");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_79_InfoBar_ActionButton;
			xamlMember.Setter = set_79_InfoBar_ActionButton;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonCommand":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonCommand", "System.Windows.Input.ICommand");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_80_InfoBar_CloseButtonCommand;
			xamlMember.Setter = set_80_InfoBar_CloseButtonCommand;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonCommandParameter":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonCommandParameter", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_81_InfoBar_CloseButtonCommandParameter;
			xamlMember.Setter = set_81_InfoBar_CloseButtonCommandParameter;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonStyle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonStyle", "Microsoft.UI.Xaml.Style");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_82_InfoBar_CloseButtonStyle;
			xamlMember.Setter = set_82_InfoBar_CloseButtonStyle;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.ContentTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "ContentTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_83_InfoBar_ContentTemplate;
			xamlMember.Setter = set_83_InfoBar_ContentTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IconSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IconSource", "Microsoft.UI.Xaml.Controls.IconSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_84_InfoBar_IconSource;
			xamlMember.Setter = set_84_InfoBar_IconSource;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsIconVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsIconVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_85_InfoBar_IsIconVisible;
			xamlMember.Setter = set_85_InfoBar_IsIconVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.InfoBarTemplateSettings");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_86_InfoBar_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.ExpandDirection":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "ExpandDirection", "Microsoft.UI.Xaml.Controls.ExpandDirection");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_87_Expander_ExpandDirection;
			xamlMember.Setter = set_87_Expander_ExpandDirection;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_88_Expander_Header;
			xamlMember.Setter = set_88_Expander_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_89_Expander_HeaderTemplate;
			xamlMember.Setter = set_89_Expander_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.HeaderTemplateSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "HeaderTemplateSelector", "Microsoft.UI.Xaml.Controls.DataTemplateSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_90_Expander_HeaderTemplateSelector;
			xamlMember.Setter = set_90_Expander_HeaderTemplateSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_91_Expander_IsExpanded;
			xamlMember.Setter = set_91_Expander_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ExpanderTemplateSettings");
			xamlMember.Getter = get_92_Expander_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.ProfilePicture":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "ProfilePicture", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_93_PersonPicture_ProfilePicture;
			xamlMember.Setter = set_93_PersonPicture_ProfilePicture;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.DisplayName":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "DisplayName", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_94_PersonPicture_DisplayName;
			xamlMember.Setter = set_94_PersonPicture_DisplayName;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.BadgeGlyph":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "BadgeGlyph", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_95_PersonPicture_BadgeGlyph;
			xamlMember.Setter = set_95_PersonPicture_BadgeGlyph;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.BadgeImageSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "BadgeImageSource", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_96_PersonPicture_BadgeImageSource;
			xamlMember.Setter = set_96_PersonPicture_BadgeImageSource;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.BadgeNumber":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "BadgeNumber", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_97_PersonPicture_BadgeNumber;
			xamlMember.Setter = set_97_PersonPicture_BadgeNumber;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.BadgeText":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "BadgeText", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_98_PersonPicture_BadgeText;
			xamlMember.Setter = set_98_PersonPicture_BadgeText;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.Contact":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "Contact", "Windows.ApplicationModel.Contacts.Contact");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_99_PersonPicture_Contact;
			xamlMember.Setter = set_99_PersonPicture_Contact;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.Initials":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "Initials", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_100_PersonPicture_Initials;
			xamlMember.Setter = set_100_PersonPicture_Initials;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.IsGroup":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "IsGroup", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_101_PersonPicture_IsGroup;
			xamlMember.Setter = set_101_PersonPicture_IsGroup;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.PreferSmallImage":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "PreferSmallImage", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_102_PersonPicture_PreferSmallImage;
			xamlMember.Setter = set_102_PersonPicture_PreferSmallImage;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.PersonPictureTemplateSettings");
			xamlMember.Getter = get_103_PersonPicture_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.IsIndeterminate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_104_ProgressBar_IsIndeterminate;
			xamlMember.Setter = set_104_ProgressBar_IsIndeterminate;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowError":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "ShowError", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_105_ProgressBar_ShowError;
			xamlMember.Setter = set_105_ProgressBar_ShowError;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowPaused":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "ShowPaused", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_106_ProgressBar_ShowPaused;
			xamlMember.Setter = set_106_ProgressBar_ShowPaused;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings");
			xamlMember.Getter = get_107_ProgressBar_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "AstatRadon.Desktop.MainWindow.VM":
			_ = (XamlUserType)GetXamlTypeByName("AstatRadon.Desktop.MainWindow");
			xamlMember = new XamlMember(this, "VM", "AstatRadon.Desktop.ViewModels.ShellViewModel");
			xamlMember.Getter = get_108_MainWindow_VM;
			xamlMember.SetIsReadOnly();
			break;
		case "Windows.UI.Color.A":
			_ = (XamlUserType)GetXamlTypeByName("Windows.UI.Color");
			xamlMember = new XamlMember(this, "A", "Byte");
			xamlMember.Getter = get_109_Color_A;
			xamlMember.Setter = set_109_Color_A;
			break;
		case "Windows.UI.Color.R":
			_ = (XamlUserType)GetXamlTypeByName("Windows.UI.Color");
			xamlMember = new XamlMember(this, "R", "Byte");
			xamlMember.Getter = get_110_Color_R;
			xamlMember.Setter = set_110_Color_R;
			break;
		case "Windows.UI.Color.G":
			_ = (XamlUserType)GetXamlTypeByName("Windows.UI.Color");
			xamlMember = new XamlMember(this, "G", "Byte");
			xamlMember.Getter = get_111_Color_G;
			xamlMember.Setter = set_111_Color_G;
			break;
		case "Windows.UI.Color.B":
			_ = (XamlUserType)GetXamlTypeByName("Windows.UI.Color");
			xamlMember = new XamlMember(this, "B", "Byte");
			xamlMember.Getter = get_112_Color_B;
			xamlMember.Setter = set_112_Color_B;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Children":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Children", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>");
			xamlMember.Getter = get_113_TreeViewNode_Children;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Content":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Content", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_114_TreeViewNode_Content;
			xamlMember.Setter = set_114_TreeViewNode_Content;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Depth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Depth", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_115_TreeViewNode_Depth;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "HasChildren", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_116_TreeViewNode_HasChildren;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasUnrealizedChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "HasUnrealizedChildren", "Boolean");
			xamlMember.Getter = get_117_TreeViewNode_HasUnrealizedChildren;
			xamlMember.Setter = set_117_TreeViewNode_HasUnrealizedChildren;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_118_TreeViewNode_IsExpanded;
			xamlMember.Setter = set_118_TreeViewNode_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Parent":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Parent", "Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember.Getter = get_119_TreeViewNode_Parent;
			xamlMember.SetIsReadOnly();
			break;
		}
		return xamlMember;
	}
}
