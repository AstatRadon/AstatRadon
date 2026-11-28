using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Mail;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AstatRadon.Core.Models;
using AstatRadon.Desktop.ViewModels;
using AstatRadon.Infrastructure.Networking;
using Microsoft.UI.Composition;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.AstatRadon_DesktopVtableClasses;
using WinRT.Interop;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.System;
using Windows.UI.ViewManagement;

namespace AstatRadon.Desktop;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(AstatRadon_Desktop_MainWindowWinRTTypeDetails))]
public sealed class MainWindow : Window, IComponentConnector
{
	private bool ready;

	private bool closeReady;

	private Microsoft.UI.Dispatching.DispatcherQueueTimer? moderationTimer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid Root;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid TitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private NavigationView Navigation;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private PasswordBox RestrictionPassword;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border ContextPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel ToolsPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel GeneratorPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel NotesPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel PlansPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel ProfilePage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel LoginPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel RegisterPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel AdminPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel ContactsPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel GitHubPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel SettingsPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox GithubOwnerBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox ContactCategory;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox ContactSubject;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox ContactBody;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private PasswordBox RegisterPassword;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private PasswordBox Confirmation;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private CheckBox Terms;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private PasswordBox LoginPassword;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox NoteSearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox PackageUrlBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	public ShellViewModel VM { get; }

	private async void ChangePassword(object sender, RoutedEventArgs e)
	{
		PasswordBox current = new PasswordBox
		{
			Header = "Текущий пароль",
			MaxLength = 256,
			PasswordRevealMode = PasswordRevealMode.Peek
		};
		PasswordBox replacement = new PasswordBox
		{
			Header = "Новый пароль · 8–256 символов",
			MaxLength = 256,
			PasswordRevealMode = PasswordRevealMode.Peek
		};
		PasswordBox confirmation = new PasswordBox
		{
			Header = "Подтверждение нового пароля",
			MaxLength = 256,
			PasswordRevealMode = PasswordRevealMode.Peek
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		stackPanel.Children.Add(current);
		stackPanel.Children.Add(replacement);
		stackPanel.Children.Add(confirmation);
		stackPanel.Children.Add(new TextBlock
		{
			Text = "Все действующие сессии будут отозваны.",
			TextWrapping = TextWrapping.Wrap
		});
		if (await new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Изменить пароль",
			Content = stackPanel,
			PrimaryButtonText = "Изменить",
			CloseButtonText = "Отмена",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await VM.ChangePasswordAsync(current.Password, replacement.Password, confirmation.Password);
		}
		current.Password = "";
		replacement.Password = "";
		confirmation.Password = "";
	}

	private async void ChangeEmail(object sender, RoutedEventArgs e)
	{
		PasswordBox password = new PasswordBox
		{
			Header = "Текущий пароль",
			MaxLength = 256
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "Ссылка подтверждения будет отправлена на новый email. До подтверждения старый адрес остаётся действующим.",
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(password);
		if (await new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Изменить email",
			Content = stackPanel,
			PrimaryButtonText = "Отправить подтверждение",
			CloseButtonText = "Отмена",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await VM.ChangeEmailAsync(password.Password);
		}
		password.Password = "";
	}

	private async void DeleteAccount(object sender, RoutedEventArgs e)
	{
		PasswordBox password = new PasswordBox
		{
			Header = "Текущий пароль",
			MaxLength = 256
		};
		TextBox confirmation = new TextBox
		{
			Header = "Введите DELETE для подтверждения",
			MaxLength = 6
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "Серверный аккаунт и все сессии будут удалены без возможности восстановления. Локальные заметки останутся на устройстве.",
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(password);
		stackPanel.Children.Add(confirmation);
		if (await new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Удаление аккаунта",
			Content = stackPanel,
			PrimaryButtonText = "Удалить аккаунт",
			CloseButtonText = "Отмена",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await VM.DeleteAccountAsync(password.Password, confirmation.Text);
		}
		password.Password = "";
	}

	private async void RevokeSession(object sender, RoutedEventArgs e)
	{
		if ((object)VM.SelectedSession != null && await new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Отозвать выбранную сессию?",
			Content = (VM.SelectedSession.IsCurrent ? "Вы выйдете из текущего аккаунта." : "Устройство с этой сессией должно будет войти снова."),
			PrimaryButtonText = "Отозвать",
			CloseButtonText = "Отмена",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await VM.RevokeSelectedSessionAsync();
		}
	}

	private async void RevokeAllSessions(object sender, RoutedEventArgs e)
	{
		if (await new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Выйти на всех устройствах?",
			Content = "Включая текущую сессию. Для продолжения потребуется новый вход.",
			PrimaryButtonText = "Выйти везде",
			CloseButtonText = "Отмена",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await VM.RevokeAllSessionsAsync();
		}
	}

	public MainWindow(ShellViewModel vm)
	{
		VM = vm;
		InitializeComponent();
		Root.DataContext = VM;
		ExtendsContentIntoTitleBar = true;
		SetTitleBar(TitleBar);
		RectInt32 workArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
		int num = Math.Min(1440, workArea.Width);
		int num2 = Math.Min(900, workArea.Height);
		AppWindow.MoveAndResize(new RectInt32(workArea.X + (workArea.Width - num) / 2, workArea.Y + (workArea.Height - num2) / 2, num, num2));
		Navigation.SelectedItem = Navigation.MenuItems[0];
		AddShortcut(VirtualKey.F, () =>
		{
			if (NotesPage.Visibility == Visibility.Visible)
			{
				NoteSearchBox.Focus(FocusState.Keyboard);
			}
			else if (GitHubPage.Visibility == Visibility.Visible)
			{
				GithubOwnerBox.Focus(FocusState.Keyboard);
			}
			else if (ToolsPage.Visibility == Visibility.Visible)
			{
				PackageUrlBox.Focus(FocusState.Keyboard);
			}
		});
		AddShortcut(VirtualKey.Number1, () =>
		{
			SelectNavigation(0);
		});
		AddShortcut(VirtualKey.Number2, () =>
		{
			SelectNavigation(1);
		});
		AddShortcut(VirtualKey.Number3, () =>
		{
			SelectNavigation(2);
		});
		AddShortcut(VirtualKey.Number4, () =>
		{
			SelectNavigation(3);
		});
		AddShortcut(VirtualKey.Number5, () =>
		{
			SelectNavigation(4);
		});
		AddShortcut(VirtualKey.Number6, () =>
		{
			if (VM.CanManageRoles)
			{
				SelectNavigation(5);
			}
		});
		AddShortcut(VirtualKey.Number7, () =>
		{
			SelectNavigation(6);
		});
		AddShortcut(VirtualKey.Number8, () =>
		{
			SelectNavigation(7);
		});
		AddShortcut((VirtualKey)188, () =>
		{
			ShowPage(SettingsPage);
		});
		AddShortcut(VirtualKey.S, () =>
		{
			if (NotesPage.Visibility == Visibility.Visible)
			{
				VM.SaveNoteCommand.Execute(null);
			}
		});
		ready = true;
		AppWindow.Closing += async (AppWindow _, AppWindowClosingEventArgs e) =>
		{
			if (!closeReady)
			{
				e.Cancel = true;
				moderationTimer?.Stop();
				await VM.FlushNotesAsync();
				if (VM.HasUnsavedNotes)
				{
					if (await new ContentDialog
					{
						XamlRoot = Root.XamlRoot,
						Title = "Есть несохранённые заметки",
						Content = "Не удалось записать изменения. Повторите сохранение или вернитесь к редактору, чтобы экспортировать текст.",
						PrimaryButtonText = "Повторить сохранение",
						CloseButtonText = "Вернуться",
						DefaultButton = ContentDialogButton.Close
					}.ShowAsync() == ContentDialogResult.Primary)
					{
						await VM.RetryFailedNotesAsync();
					}
					if (VM.HasUnsavedNotes)
					{
						moderationTimer?.Start();
						return;
					}
				}
				await VM.SaveWindowAsync(AppWindow.Size.Width, AppWindow.Size.Height);
				closeReady = true;
				Close();
			}
		};
	}

	private void AddShortcut(VirtualKey key, Action action)
	{
		KeyboardAccelerator keyboardAccelerator = new KeyboardAccelerator
		{
			Key = key,
			Modifiers = VirtualKeyModifiers.Control
		};
		keyboardAccelerator.Invoked += (KeyboardAccelerator _, KeyboardAcceleratorInvokedEventArgs e) =>
		{
			action();
			e.Handled = true;
		};
		Root.KeyboardAccelerators.Add(keyboardAccelerator);
	}

	private async void OnLoaded(object sender, RoutedEventArgs e)
	{
		await VM.InitializeAsync();
		RestoreWindowAndPage();
		UpdateContext();
		VM.RefreshLinuxRuntimeAsync();
		moderationTimer = DispatcherQueue.CreateTimer();
		moderationTimer.Interval = TimeSpan.FromSeconds(30L);
		moderationTimer.Tick += (Microsoft.UI.Dispatching.DispatcherQueueTimer dispatcherQueueTimer, object args) =>
		{
			VM.PollModerationStatusAsync();
		};
		moderationTimer.Start();
		if (VM.NeedsWelcome)
		{
			await new ContentDialog
			{
				XamlRoot = Root.XamlRoot,
				Title = "Добро пожаловать в AstatRadon",
				Content = "Конвертеры, генератор, анализатор и заметки работают локально. Для аккаунта настройте HTTPS-адрес backend. Ваши тексты и пароли не отправляются на сервер.",
				CloseButtonText = "Начать работу"
			}.ShowAsync();
			await VM.Guard(VM.CompleteWelcomeAsync);
		}
		VM.RestoreAccountAsync();
	}

	private void SelectNavigation(int index)
	{
		if (index >= 0 && index < Navigation.MenuItems.Count)
		{
			Navigation.SelectedItem = Navigation.MenuItems[index];
			ShowPage(index switch
			{
				1 => PlansPage, 
				2 => ProfilePage, 
				3 => ContactsPage, 
				4 => GitHubPage, 
				5 => AdminPage, 
				6 => LoginPage, 
				7 => RegisterPage, 
				_ => ToolsPage, 
			});
		}
	}

	private void OnNavigationInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs e)
	{
		if (e.IsSettingsInvoked)
		{
			ShowPage(SettingsPage);
		}
		else if (e.InvokedItemContainer is NavigationViewItem item)
		{
			int num = Navigation.MenuItems.IndexOf(item);
			if (num >= 0)
			{
				SelectNavigation(num);
			}
		}
	}

	private void OnNavigation(NavigationView sender, NavigationViewSelectionChangedEventArgs e)
	{
		if (!ready)
		{
			return;
		}
		StackPanel stackPanel;
		if (e.IsSettingsSelected)
		{
			stackPanel = SettingsPage;
		}
		else
		{
			StackPanel stackPanel2;
			switch ((e.SelectedItem as NavigationViewItem)?.Tag as string)
			{
			case "plans":
				stackPanel2 = PlansPage;
				break;
			case "profile":
				stackPanel2 = ProfilePage;
				break;
			case "contacts":
				stackPanel2 = ContactsPage;
				break;
			case "github":
				stackPanel2 = GitHubPage;
				break;
			case "admin":
				if (VM.CanManageRoles)
				{
					stackPanel2 = AdminPage;
					break;
				}
				goto default;
			case "login":
				stackPanel2 = LoginPage;
				break;
			case "register":
				stackPanel2 = RegisterPage;
				break;
			default:
				stackPanel2 = ToolsPage;
				break;
			}
			stackPanel = stackPanel2;
		}
		StackPanel page = stackPanel;
		ShowPage(page);
	}

	private void ShowPage(StackPanel page)
	{
		ShellViewModel vM = VM;
		string lastPage;
		if (page == NotesPage)
		{
			lastPage = "notes";
		}
		else if (page == GeneratorPage)
		{
			lastPage = "generator";
		}
		else if (page == PlansPage)
		{
			lastPage = "plans";
		}
		else if (page == ProfilePage)
		{
			lastPage = "profile";
		}
		else if (page == ContactsPage)
		{
			lastPage = "contacts";
		}
		else if (page == GitHubPage)
		{
			lastPage = "github";
		}
		else if (page == AdminPage)
		{
			lastPage = "admin";
		}
		else if (page == LoginPage)
		{
			lastPage = "login";
		}
		else if (page == RegisterPage)
		{
			lastPage = "register";
		}
		else
		{
			lastPage = ((page == SettingsPage) ? "settings" : "tools");
		}
		vM.LastPage = lastPage;
		StackPanel[] array = new StackPanel[11]
		{
			ToolsPage, GeneratorPage, NotesPage, PlansPage, ProfilePage, AdminPage, LoginPage, RegisterPage, ContactsPage, GitHubPage,
			SettingsPage
		};
		foreach (StackPanel obj in array)
		{
			obj.Visibility = ((!(obj == page)) ? Visibility.Collapsed : Visibility.Visible);
		}
		AnimatePageEntrance(page);
	}

	private void AnimatePageEntrance(StackPanel page)
	{
		Visual elementVisual = ElementCompositionPreview.GetElementVisual(page);
		elementVisual.StopAnimation("Opacity");
		elementVisual.StopAnimation("Offset");
		if (VM.ReducedMotion || !new UISettings().AnimationsEnabled)
		{
			elementVisual.Opacity = 1f;
			return;
		}
		ScalarKeyFrameAnimation scalarKeyFrameAnimation = elementVisual.Compositor.CreateScalarKeyFrameAnimation();
		scalarKeyFrameAnimation.InsertKeyFrame(0f, 0f);
		scalarKeyFrameAnimation.InsertKeyFrame(1f, 1f);
		scalarKeyFrameAnimation.Duration = TimeSpan.FromMilliseconds(190L);
		elementVisual.StartAnimation("Opacity", scalarKeyFrameAnimation);
		Vector3 offset = elementVisual.Offset;
		Vector3KeyFrameAnimation vector3KeyFrameAnimation = elementVisual.Compositor.CreateVector3KeyFrameAnimation();
		vector3KeyFrameAnimation.InsertKeyFrame(0f, offset + new Vector3(10f, 0f, 0f));
		vector3KeyFrameAnimation.InsertKeyFrame(1f, offset);
		vector3KeyFrameAnimation.Duration = TimeSpan.FromMilliseconds(230L);
		elementVisual.StartAnimation("Offset", vector3KeyFrameAnimation);
	}

	private async void ImportToolZip(object sender, RoutedEventArgs e)
	{
		FileOpenPicker fileOpenPicker = new FileOpenPicker
		{
			SuggestedStartLocation = PickerLocationId.Downloads
		};
		fileOpenPicker.FileTypeFilter.Add(".zip");
		InitializeWithWindow.Initialize(fileOpenPicker, WindowNative.GetWindowHandle(this));
		try
		{
			StorageFile storageFile = await fileOpenPicker.PickSingleFileAsync();
			if ((object)storageFile != null)
			{
				await VM.ImportToolArchiveAsync(storageFile.Path);
			}
		}
		catch (Exception ex)
		{
			ShellViewModel vM = VM;
			bool flag = ((ex is InvalidDataException || ex is ArgumentException) ? true : false);
			vM.Status = (flag ? ex.Message : "Не удалось добавить ZIP-файл.");
		}
	}

	private async void RunLinuxTool(object sender, RoutedEventArgs e)
	{
		if ((object)VM.SelectedImportedPackage == null || string.IsNullOrWhiteSpace(VM.SelectedLinuxEntryFile) || string.IsNullOrWhiteSpace(VM.SelectedLinuxDistro))
		{
			VM.Status = "Выберите пакет, дистрибутив WSL и файл запуска.";
		}
		else if (await new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Запустить Linux-инструмент?",
			Content = $"Пакет: {VM.SelectedImportedPackage.Name}\nФайл: {VM.SelectedLinuxEntryFile}\nДистрибутив: {VM.SelectedLinuxDistro}\nСреда: {VM.SelectedLinuxRuntime}\n\nБудет выполнен выбранный код из ZIP в WSL до 90 секунд. Он работает с правами текущего Linux-пользователя, может обращаться в интернет и к доступным ему файлам Windows. Запускайте только проверенный код для целей, на которые у вас есть разрешение.",
			PrimaryButtonText = "Запустить",
			CloseButtonText = "Отмена",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await VM.RunSelectedLinuxToolAsync();
		}
	}

	private async void ChooseAvatar(object sender, RoutedEventArgs e)
	{
		FileOpenPicker fileOpenPicker = new FileOpenPicker
		{
			SuggestedStartLocation = PickerLocationId.PicturesLibrary
		};
		fileOpenPicker.FileTypeFilter.Add(".png");
		fileOpenPicker.FileTypeFilter.Add(".jpg");
		fileOpenPicker.FileTypeFilter.Add(".jpeg");
		InitializeWithWindow.Initialize(fileOpenPicker, WindowNative.GetWindowHandle(this));
		try
		{
			StorageFile storageFile = await fileOpenPicker.PickSingleFileAsync();
			if ((object)storageFile != null)
			{
				await VM.SaveProfileAvatarAsync(storageFile);
			}
		}
		catch (Exception)
		{
			VM.Status = "Не удалось загрузить изображение. Выберите PNG или JPG до 10 МБ.";
		}
	}

	private async void RemoveAvatar(object sender, RoutedEventArgs e)
	{
		if (await new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Удалить аватар?",
			Content = "Локальная копия аватара будет удалена с этого компьютера.",
			PrimaryButtonText = "Удалить",
			CloseButtonText = "Отмена",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await VM.RemoveProfileAvatarAsync();
		}
	}

	private void RestoreWindowAndPage()
	{
		if (VM.RememberWindow)
		{
			RectInt32 workArea = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).WorkArea;
			int num = Math.Min(VM.SavedWidth, workArea.Width);
			int num2 = Math.Min(VM.SavedHeight, workArea.Height);
			AppWindow.MoveAndResize(new RectInt32(workArea.X + (workArea.Width - num) / 2, workArea.Y + (workArea.Height - num2) / 2, num, num2));
		}
		if (!VM.RememberPage)
		{
			return;
		}
		string lastPage = VM.LastPage;
		switch (lastPage)
		{
		case "notes":
			ShowPage(NotesPage);
			return;
		case "generator":
			ShowPage(GeneratorPage);
			return;
		case "settings":
			ShowPage(SettingsPage);
			return;
		}
		int index;
		switch (lastPage)
		{
		case "plans":
			index = 1;
			break;
		case "profile":
			index = 2;
			break;
		case "contacts":
			index = 3;
			break;
		case "github":
			index = 4;
			break;
		case "admin":
			if (VM.CanManageRoles)
			{
				index = 5;
				break;
			}
			goto default;
		case "login":
			index = 6;
			break;
		case "register":
			index = 7;
			break;
		default:
			index = 0;
			break;
		}
		SelectNavigation(index);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateContext();
	}

	private void ContextToggled(object sender, RoutedEventArgs e)
	{
		UpdateContext();
	}

	private void UpdateContext()
	{
		if ((object)ContextPanel != null)
		{
			ContextPanel.Visibility = ((!VM.ShowContext || !(Root.ActualWidth >= 1350.0)) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void Copy(string value)
	{
		try
		{
			DataPackage dataPackage = new DataPackage();
			dataPackage.SetText(value);
			Clipboard.SetContent(dataPackage);
			VM.Status = "Скопировано в буфер обмена.";
		}
		catch (COMException)
		{
			VM.Status = "Буфер обмена занят. Повторите попытку.";
		}
	}

	private void CopyGenerated(object sender, RoutedEventArgs e)
	{
		Copy(VM.Generated);
	}

	private async Task<string?> PickSave(string name, string extension)
	{
		FileSavePicker fileSavePicker = new FileSavePicker
		{
			SuggestedFileName = name,
			FileTypeChoices = { 
			{
				"Файл",
				(IList<string>)new List<string> { extension }
			} }
		};
		InitializeWithWindow.Initialize(fileSavePicker, WindowNative.GetWindowHandle(this));
		return (await fileSavePicker.PickSaveFileAsync())?.Path;
	}

	private async Task<string?> PickOpen(params string[] extensions)
	{
		FileOpenPicker fileOpenPicker = new FileOpenPicker();
		foreach (string item in extensions)
		{
			fileOpenPicker.FileTypeFilter.Add(item);
		}
		InitializeWithWindow.Initialize(fileOpenPicker, WindowNative.GetWindowHandle(this));
		return (await fileOpenPicker.PickSingleFileAsync())?.Path;
	}

	private async void ImportNote(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			string text = await PickOpen(".txt", ".md");
			if (text != null)
			{
				await VM.ImportNoteAsync(text);
			}
		}
		catch (Exception)
		{
			VM.Status = "Не удалось открыть файл.";
		}
	}

	private async void ExportNote(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			string text = await PickSave("note", ".md");
			if (text != null)
			{
				await VM.ExportNoteAsync(text);
			}
		}
		catch (Exception)
		{
			VM.Status = "Не удалось экспортировать файл.";
		}
	}

	private async void Backup(object sender, RoutedEventArgs e)
	{
		_ = 1;
		try
		{
			string text = await PickSave("AstatRadon-backup", ".db");
			if (text != null)
			{
				await VM.BackupAsync(text);
			}
		}
		catch (Exception)
		{
			VM.Status = "Не удалось создать резервную копию.";
		}
	}

	private async void Restore(object sender, RoutedEventArgs e)
	{
		_ = 2;
		try
		{
			string path = await PickOpen(".db");
			if (path != null && await new ContentDialog
			{
				XamlRoot = Root.XamlRoot,
				Title = "Восстановить резервную копию?",
				Content = "Текущие заметки и настройки будут заменены. Перед заменой приложение сохранит отдельную копию текущей базы.",
				PrimaryButtonText = "Восстановить",
				CloseButtonText = "Отмена",
				DefaultButton = ContentDialogButton.Close
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				await VM.RestoreAsync(path);
			}
		}
		catch (Exception)
		{
			VM.Status = "Не удалось восстановить данные. Исходная база сохранена.";
		}
	}

	private async void DeleteNote(object sender, RoutedEventArgs e)
	{
		if ((object)VM.SelectedNote != null && await new ContentDialog
		{
			XamlRoot = Root.XamlRoot,
			Title = "Удалить заметку?",
			Content = "Это действие нельзя отменить.",
			PrimaryButtonText = "Удалить",
			CloseButtonText = "Отмена",
			DefaultButton = ContentDialogButton.Close
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await VM.DeleteSelectedNoteAsync();
		}
	}

	private async void Login(object sender, RoutedEventArgs e)
	{
		string password = LoginPassword.Password;
		LoginPassword.Password = "";
		await VM.LoginAsync(password);
	}

	private async void Register(object sender, RoutedEventArgs e)
	{
		string password = RegisterPassword.Password;
		string password2 = Confirmation.Password;
		RegisterPassword.Password = "";
		Confirmation.Password = "";
		await VM.RegisterAsync(password, password2, Terms.IsChecked == true);
	}

	private async void RetryRestrictedLogin(object sender, RoutedEventArgs e)
	{
		string password = RestrictionPassword.Password;
		RestrictionPassword.Password = "";
		await VM.RetryRestrictedLoginAsync(password);
	}

	private void QuickNote(object sender, RoutedEventArgs e)
	{
		VM.NewNoteCommand.Execute(null);
		ShowPage(NotesPage);
	}

	private void QuickGenerator(object sender, RoutedEventArgs e)
	{
		ShowPage(GeneratorPage);
	}

	private async void OpenRepository(object sender, ItemClickEventArgs e)
	{
		await VM.Guard(async () =>
		{
			RepositoryInfo repositoryInfo = (RepositoryInfo)e.ClickedItem;
			if (!GitHubClient.IsSafeUrl(repositoryInfo.HtmlUrl))
			{
				throw new ArgumentException("Недопустимый адрес репозитория.");
			}
			await Launcher.LaunchUriAsync(new Uri(repositoryInfo.HtmlUrl));
		});
	}

	private async void OpenSupport(object sender, RoutedEventArgs e)
	{
		if (VM.IsMuted)
		{
			VM.Status = "Отправка обращений отключена на время мута.";
			return;
		}
		await VM.Guard(async () =>
		{
			if (!MailAddress.TryCreate(VM.SupportEmail, out MailAddress result) || result.Address != VM.SupportEmail)
			{
				throw new ArgumentException("Адрес поддержки не настроен.");
			}
			await Launcher.LaunchUriAsync(new Uri($"mailto:{Uri.EscapeDataString(result.Address)}?subject={Uri.EscapeDataString(ContactCategory.SelectedItem?.ToString() + ": " + ContactSubject.Text)}&body={Uri.EscapeDataString(ContactBody.Text)}"));
		});
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///MainWindow.xaml");
			Microsoft.UI.Xaml.Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			Root = target.As<Grid>();
			Root.Loaded += OnLoaded;
			Root.SizeChanged += OnSizeChanged;
			break;
		case 3:
			TitleBar = target.As<Grid>();
			break;
		case 4:
			Navigation = target.As<NavigationView>();
			Navigation.SelectionChanged += OnNavigation;
			Navigation.ItemInvoked += OnNavigationInvoked;
			break;
		case 5:
			RestrictionPassword = target.As<PasswordBox>();
			break;
		case 6:
			target.As<Button>().Click += RetryRestrictedLogin;
			break;
		case 7:
			ContextPanel = target.As<Border>();
			break;
		case 8:
			target.As<Button>().Click += QuickNote;
			break;
		case 9:
			target.As<Button>().Click += QuickGenerator;
			break;
		case 10:
			ToolsPage = target.As<StackPanel>();
			break;
		case 11:
			GeneratorPage = target.As<StackPanel>();
			break;
		case 12:
			NotesPage = target.As<StackPanel>();
			break;
		case 13:
			PlansPage = target.As<StackPanel>();
			break;
		case 14:
			ProfilePage = target.As<StackPanel>();
			break;
		case 15:
			LoginPage = target.As<StackPanel>();
			break;
		case 16:
			RegisterPage = target.As<StackPanel>();
			break;
		case 17:
			AdminPage = target.As<StackPanel>();
			break;
		case 18:
			ContactsPage = target.As<StackPanel>();
			break;
		case 19:
			GitHubPage = target.As<StackPanel>();
			break;
		case 20:
			SettingsPage = target.As<StackPanel>();
			break;
		case 21:
			target.As<ToggleSwitch>().Toggled += ContextToggled;
			break;
		case 22:
			target.As<Button>().Click += Backup;
			break;
		case 23:
			target.As<Button>().Click += Restore;
			break;
		case 24:
			GithubOwnerBox = target.As<TextBox>();
			break;
		case 25:
			target.As<ListView>().ItemClick += OpenRepository;
			break;
		case 27:
			ContactCategory = target.As<ComboBox>();
			break;
		case 28:
			ContactSubject = target.As<TextBox>();
			break;
		case 29:
			ContactBody = target.As<TextBox>();
			break;
		case 30:
			target.As<Button>().Click += OpenSupport;
			break;
		case 34:
			RegisterPassword = target.As<PasswordBox>();
			break;
		case 35:
			Confirmation = target.As<PasswordBox>();
			break;
		case 36:
			Terms = target.As<CheckBox>();
			break;
		case 37:
			target.As<Button>().Click += Register;
			break;
		case 38:
			LoginPassword = target.As<PasswordBox>();
			break;
		case 39:
			target.As<Button>().Click += Login;
			break;
		case 40:
			target.As<Button>().Click += ChangeEmail;
			break;
		case 41:
			target.As<Button>().Click += ChangePassword;
			break;
		case 42:
			target.As<Button>().Click += DeleteAccount;
			break;
		case 43:
			target.As<Button>().Click += RevokeSession;
			break;
		case 44:
			target.As<Button>().Click += RevokeAllSessions;
			break;
		case 47:
			target.As<Button>().Click += ChooseAvatar;
			break;
		case 48:
			target.As<Button>().Click += RemoveAvatar;
			break;
		case 49:
			NoteSearchBox = target.As<TextBox>();
			break;
		case 50:
			target.As<Button>().Click += ImportNote;
			break;
		case 51:
			target.As<Button>().Click += ExportNote;
			break;
		case 52:
			target.As<Button>().Click += DeleteNote;
			break;
		case 53:
			target.As<Button>().Click += CopyGenerated;
			break;
		case 54:
			target.As<Button>().Click += RunLinuxTool;
			break;
		case 56:
			target.As<Button>().Click += ImportToolZip;
			break;
		case 57:
			PackageUrlBox = target.As<TextBox>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
