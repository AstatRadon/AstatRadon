using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AstatRadon.Application.Tools;
using AstatRadon.Core.Models;
using AstatRadon.Core.Tools;
using AstatRadon.Core.Validation;
using AstatRadon.Desktop.Services;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Infrastructure.Persistence;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.AstatRadon_DesktopVtableClasses;
using Windows.Storage;

namespace AstatRadon.Desktop.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(AstatRadon_Desktop_ViewModels_ShellViewModelWinRTTypeDetails))]
public class ShellViewModel(LocalStore store, GitHubClient github, AccountClient account, SessionVault vault, ToolViewModel tool, AuthorizedHttpHeaderChecker headerChecker, ToolPackageStore packageStore, LinuxToolRunner linuxToolRunner, AvatarStore avatarStore, ILogger<ShellViewModel> logger) : ObservableObject
{
	private readonly SemaphoreSlim accountGate = new SemaphoreSlim(1, 1);

	private int activeOperations;

	private string noteId = Guid.NewGuid().ToString();

	private bool loadingNote;

	private readonly Dictionary<string, CancellationTokenSource> pendingSaves = new Dictionary<string, CancellationTokenSource>();

	private readonly List<Task> saveTasks = new List<Task>();

	private readonly Dictionary<string, Note> failedNotes = new Dictionary<string, Note>();

	private bool catalogBound;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? renameCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? loadSessionsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? searchAdminUsersCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? assignRoleCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? renameManagedUserCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? moderateSelectedUserCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? saveSettingsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? loadRepositoriesCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? forgotCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? resendCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? refreshProfileCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? logoutCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? generateCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? clearGeneratedCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? newNoteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? searchNotesCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? saveNoteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? checkLinuxRuntimeCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? importToolUrlCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? removeImportedToolCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? toggleFavoriteCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? clearToolHistoryCommand;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NewUserName
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NewUserName);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NewUserName);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NewEmail
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NewEmail);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NewEmail);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SessionInfo? SelectedSession
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<SessionInfo>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedSession);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedSession);
			}
		}
	}

	public ObservableCollection<SessionInfo> Sessions { get; } = new ObservableCollection<SessionInfo>();

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool CanManageRoles
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CanManageRoles);
				field = value;
				OnCanManageRolesChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CanManageRoles);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility AdminPanelVisibility
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdminPanelVisibility);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdminPanelVisibility);
			}
		}
	} = Visibility.Collapsed;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsOwner
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsOwner);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsOwner);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AdminQuery
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdminQuery);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdminQuery);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AdminNewUserName
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdminNewUserName);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdminNewUserName);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AdminModerationReason
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdminModerationReason);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdminModerationReason);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int AdminModerationDurationDays
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AdminModerationDurationDays);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AdminModerationDurationDays);
			}
		}
	} = 1;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SelectedModerationAction
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedModerationAction);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedModerationAction);
			}
		}
	} = "warn";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SelectedRole
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedRole);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedRole);
			}
		}
	} = "Member";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public AdminUserInfo? SelectedAdminUser
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<AdminUserInfo>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedAdminUser);
				field = value;
				OnSelectedAdminUserChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedAdminUser);
			}
		}
	}

	public ObservableCollection<AdminUserInfo> AdminUsers { get; } = new ObservableCollection<AdminUserInfo>();

	public IReadOnlyList<ModerationOption> ModerationActions { get; } = new _003C_003Ez__ReadOnlyArray<ModerationOption>(new ModerationOption[9]
	{
		new ModerationOption("warn", "Выдать предупреждение"),
		new ModerationOption("block", "Заблокировать"),
		new ModerationOption("unblock", "Снять блокировку"),
		new ModerationOption("suspend", "Временная блокировка"),
		new ModerationOption("unsuspend", "Снять временную блокировку"),
		new ModerationOption("mute", "Мут"),
		new ModerationOption("unmute", "Снять мут"),
		new ModerationOption("review", "Вызвать на проверку"),
		new ModerationOption("review-pass", "Отметить проверку пройденной")
	});

	public IReadOnlyList<RoleOption> AvailableRoles { get; } = new _003C_003Ez__ReadOnlyArray<RoleOption>(new RoleOption[5]
	{
		new RoleOption("Admin", "Администратор", "#F97316"),
		new RoleOption("Moderator", "Модератор", "#EAB308"),
		new RoleOption("Analyst", "Аналитик", "#38BDF8"),
		new RoleOption("Member", "Участник", "#A78BFA"),
		new RoleOption("Guest", "Гость", "#94A3B8")
	});

	public ToolViewModel Tool { get; } = tool;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Status
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Status);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Status);
			}
		}
	} = "Локальные инструменты готовы к работе.";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsBusy
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsBusy);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsBusy);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ApiUrl
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ApiUrl);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ApiUrl);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GithubOwner
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GithubOwner);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GithubOwner);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SupportEmail
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SupportEmail);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SupportEmail);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowContext
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowContext);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowContext);
			}
		}
	} = true;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ReducedMotion
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ReducedMotion);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ReducedMotion);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RememberMe
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RememberMe);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RememberMe);
			}
		}
	} = true;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Email
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Email);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Email);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string UserName
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UserName);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UserName);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ProfileText
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProfileText);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProfileText);
			}
		}
	} = "Войдите, чтобы загрузить данные аккаунта.";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public BitmapImage? ProfileAvatar
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<BitmapImage>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProfileAvatar);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProfileAvatar);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasProfileAccount
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasProfileAccount);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasProfileAccount);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? ProfileAccountId
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProfileAccountId);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProfileAccountId);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsApplicationLocked
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsApplicationLocked);
				field = value;
				OnIsApplicationLockedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsApplicationLocked);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Visibility ApplicationLockVisibility
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<Visibility>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ApplicationLockVisibility);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ApplicationLockVisibility);
			}
		}
	} = Visibility.Collapsed;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ApplicationLockMessage
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ApplicationLockMessage);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ApplicationLockMessage);
			}
		}
	} = "Доступ приостановлен до проверки администрацией.";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsMuted
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsMuted);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsMuted);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ModerationWarningText
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ModerationWarningText);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ModerationWarningText);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ProfileRoleName
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProfileRoleName);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProfileRoleName);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Brush ProfileRoleBrush
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<Brush>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ProfileRoleBrush);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ProfileRoleBrush);
			}
		}
	} = RoleOption.CreateBrush("#94A3B8");

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NoteSearch
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoteSearch);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoteSearch);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public Note? SelectedNote
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<Note>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedNote);
				field = value;
				OnSelectedNoteChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedNote);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NoteTitle
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoteTitle);
				field = value;
				OnNoteTitleChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoteTitle);
			}
		}
	} = "Новая заметка";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string NoteContent
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoteContent);
				field = value;
				OnNoteContentChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoteContent);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NotePinned
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NotePinned);
				field = value;
				OnNotePinnedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NotePinned);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool NoteFavorite
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.NoteFavorite);
				field = value;
				OnNoteFavoriteChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.NoteFavorite);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int PasswordLength
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PasswordLength);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PasswordLength);
			}
		}
	} = 24;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int PasswordCount
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PasswordCount);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PasswordCount);
			}
		}
	} = 1;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Upper
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Upper);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Upper);
			}
		}
	} = true;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Lower
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Lower);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Lower);
			}
		}
	} = true;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Digits
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Digits);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Digits);
			}
		}
	} = true;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool Symbols
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Symbols);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Symbols);
			}
		}
	} = true;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ExcludeAmbiguous
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ExcludeAmbiguous);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ExcludeAmbiguous);
			}
		}
	} = true;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Generated
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Generated);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Generated);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string PackageUrl
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.PackageUrl);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.PackageUrl);
			}
		}
	} = "";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public ImportedToolPackage? SelectedImportedPackage
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<ImportedToolPackage>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedImportedPackage);
				field = value;
				OnSelectedImportedPackageChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedImportedPackage);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LinuxRuntimeStatus
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LinuxRuntimeStatus);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LinuxRuntimeStatus);
			}
		}
	} = "Проверьте наличие WSL для запуска Linux-инструментов.";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool LinuxAvailable
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LinuxAvailable);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LinuxAvailable);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? SelectedLinuxDistro
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedLinuxDistro);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedLinuxDistro);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string? SelectedLinuxEntryFile
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedLinuxEntryFile);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedLinuxEntryFile);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string SelectedLinuxRuntime
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedLinuxRuntime);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedLinuxRuntime);
			}
		}
	} = "python3";

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string LinuxToolOutput
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LinuxToolOutput);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LinuxToolOutput);
			}
		}
	} = "Вывод выбранного Linux-инструмента появится здесь.";

	public ObservableCollection<Note> Notes { get; } = new ObservableCollection<Note>();

	public ObservableCollection<RepositoryInfo> Repositories { get; } = new ObservableCollection<RepositoryInfo>();

	public ObservableCollection<ImportedToolPackage> ImportedPackages { get; } = new ObservableCollection<ImportedToolPackage>();

	public ObservableCollection<string> LinuxDistros { get; } = new ObservableCollection<string>();

	public ObservableCollection<string> LinuxEntryFiles { get; } = new ObservableCollection<string>();

	public ObservableCollection<ModerationNotice> ModerationWarnings { get; } = new ObservableCollection<ModerationNotice>();

	public bool NeedsWelcome { get; private set; }

	public bool HasUnsavedNotes => failedNotes.Count > 0;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ListMode
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ListMode);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ListMode);
			}
		}
	}

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RememberWindow
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RememberWindow);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RememberWindow);
			}
		}
	} = true;

	[ObservableProperty]
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RememberPage
	{
		get
		{
			return field;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(field, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RememberPage);
				field = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RememberPage);
			}
		}
	} = true;

	public ObservableCollection<ToolOperation> FavoriteOperations { get; } = new ObservableCollection<ToolOperation>();

	public ObservableCollection<ToolOperation> RecentOperations { get; } = new ObservableCollection<ToolOperation>();

	public int SavedWidth { get; private set; } = 1440;

	public int SavedHeight { get; private set; } = 900;

	public string LastPage { get; set; } = "tools";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RenameCommand => renameCommand ?? (renameCommand = new AsyncRelayCommand(RenameAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LoadSessionsCommand => loadSessionsCommand ?? (loadSessionsCommand = new AsyncRelayCommand(LoadSessionsAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SearchAdminUsersCommand => searchAdminUsersCommand ?? (searchAdminUsersCommand = new AsyncRelayCommand(SearchAdminUsersAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand AssignRoleCommand => assignRoleCommand ?? (assignRoleCommand = new AsyncRelayCommand(AssignRoleAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RenameManagedUserCommand => renameManagedUserCommand ?? (renameManagedUserCommand = new AsyncRelayCommand(RenameManagedUserAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ModerateSelectedUserCommand => moderateSelectedUserCommand ?? (moderateSelectedUserCommand = new AsyncRelayCommand(ModerateSelectedUserAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SaveSettingsCommand => saveSettingsCommand ?? (saveSettingsCommand = new AsyncRelayCommand(SaveSettingsAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LoadRepositoriesCommand => loadRepositoriesCommand ?? (loadRepositoriesCommand = new AsyncRelayCommand(LoadRepositoriesAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ForgotCommand => forgotCommand ?? (forgotCommand = new AsyncRelayCommand(ForgotAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ResendCommand => resendCommand ?? (resendCommand = new AsyncRelayCommand(ResendAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RefreshProfileCommand => refreshProfileCommand ?? (refreshProfileCommand = new AsyncRelayCommand(RefreshProfileAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand LogoutCommand => logoutCommand ?? (logoutCommand = new AsyncRelayCommand(LogoutAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand GenerateCommand => generateCommand ?? (generateCommand = new AsyncRelayCommand(GenerateAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ClearGeneratedCommand => clearGeneratedCommand ?? (clearGeneratedCommand = new RelayCommand(ClearGenerated));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand NewNoteCommand => newNoteCommand ?? (newNoteCommand = new RelayCommand(NewNote));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SearchNotesCommand => searchNotesCommand ?? (searchNotesCommand = new AsyncRelayCommand(SearchNotesAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand SaveNoteCommand => saveNoteCommand ?? (saveNoteCommand = new AsyncRelayCommand(SaveNoteAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CheckLinuxRuntimeCommand => checkLinuxRuntimeCommand ?? (checkLinuxRuntimeCommand = new AsyncRelayCommand(CheckLinuxRuntimeAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ImportToolUrlCommand => importToolUrlCommand ?? (importToolUrlCommand = new AsyncRelayCommand(ImportToolUrlAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RemoveImportedToolCommand => removeImportedToolCommand ?? (removeImportedToolCommand = new AsyncRelayCommand(RemoveImportedToolAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ToggleFavoriteCommand => toggleFavoriteCommand ?? (toggleFavoriteCommand = new AsyncRelayCommand(ToggleFavoriteAsync));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ClearToolHistoryCommand => clearToolHistoryCommand ?? (clearToolHistoryCommand = new AsyncRelayCommand(ClearToolHistoryAsync));

	private Task AccountAction(Func<Task> action, string? success = null)
	{
		return Guard(async () =>
		{
			await accountGate.WaitAsync();
			try
			{
				await action();
			}
			catch (AccountApiException ex) when (ex.StatusCode == HttpStatusCode.Locked)
			{
				ApplicationLockMessage = ex.Message;
				IsApplicationLocked = true;
				await store.SetSettingAsync("accountModerationLock", "true");
				throw;
			}
			catch (AccountApiException ex2) when (ex2.StatusCode == HttpStatusCode.Unauthorized)
			{
				account.Restore(null);
				ProfileText = "Сессия недействительна. Войдите снова.";
				Sessions.Clear();
				throw;
			}
			finally
			{
				try
				{
					await vault.SaveAsync(RememberMe ? account.Session : null);
				}
				finally
				{
					accountGate.Release();
				}
			}
		}, success);
	}

	[RelayCommand]
	private Task RenameAsync()
	{
		return AccountAction(async () =>
		{
			AccountValidation.ValidateUserName(NewUserName);
			await account.RenameAsync(NewUserName);
			await LoadProfile();
		}, "Имя пользователя изменено.");
	}

	[RelayCommand]
	private Task LoadSessionsAsync()
	{
		return AccountAction(async () =>
		{
			IReadOnlyList<SessionInfo> readOnlyList = await account.SessionsAsync();
			Sessions.Clear();
			foreach (SessionInfo item in readOnlyList)
			{
				Sessions.Add(item);
			}
		}, "Список активных сессий обновлён.");
	}

	public Task RevokeSelectedSessionAsync()
	{
		return AccountAction(async () =>
		{
			if ((object)SelectedSession != null)
			{
				SessionInfo selected = SelectedSession;
				await account.RevokeSessionAsync(selected);
				Sessions.Remove(selected);
				if (selected.IsCurrent)
				{
					ProfileText = "Текущая сессия отозвана. Войдите снова.";
				}
			}
		}, "Сессия отозвана на сервере.");
	}

	public Task RevokeAllSessionsAsync()
	{
		return AccountAction(async () =>
		{
			await account.RevokeAllAsync();
			Sessions.Clear();
			ProfileText = "Все сессии отозваны. Войдите снова.";
		}, "Все сессии отозваны.");
	}

	public Task ChangePasswordAsync(string current, string replacement, string confirmation)
	{
		return AccountAction(async () =>
		{
			AccountValidation.ValidateNewPassword(replacement);
			if (replacement != confirmation)
			{
				throw new ArgumentException("Пароли не совпадают.");
			}
			await account.ChangePasswordAsync(current, replacement);
			Sessions.Clear();
			ProfileText = "Пароль изменён. Войдите с новым паролем.";
		}, "Пароль изменён; старые сессии отозваны.");
	}

	public Task ChangeEmailAsync(string password)
	{
		return AccountAction(async () =>
		{
			AccountValidation.ValidateEmail(NewEmail);
			await account.ChangeEmailAsync(NewEmail, password);
		}, "Ссылка отправлена на новый адрес. До подтверждения прежний email остаётся действующим.");
	}

	public Task DeleteAccountAsync(string password, string confirmation)
	{
		return AccountAction(async () =>
		{
			await account.DeleteAccountAsync(password, confirmation);
			ProfileText = "Серверный аккаунт удалён. Локальные заметки сохранены.";
			Sessions.Clear();
		}, "Аккаунт удалён на сервере.");
	}

	[RelayCommand]
	private Task SearchAdminUsersAsync()
	{
		return AccountAction(async () =>
		{
			IReadOnlyList<AdminUserInfo> readOnlyList = await account.SearchUsersAsync(AdminQuery);
			AdminUsers.Clear();
			foreach (AdminUserInfo item in readOnlyList)
			{
				AdminUsers.Add(item);
			}
		}, "Список пользователей обновлён.");
	}

	[RelayCommand]
	private Task AssignRoleAsync()
	{
		return AccountAction(async () =>
		{
			if ((object)SelectedAdminUser == null)
			{
				throw new ArgumentException("Выберите пользователя.");
			}
			AdminUserInfo target = SelectedAdminUser;
			await account.AssignRoleAsync(target.UserName, SelectedRole);
			await RefreshAdminUsersAsync(target.UserName);
		}, "Роль пользователя обновлена.");
	}

	[RelayCommand]
	private Task RenameManagedUserAsync()
	{
		return AccountAction(async () =>
		{
			if ((object)SelectedAdminUser == null)
			{
				throw new ArgumentException("Выберите пользователя.");
			}
			AccountValidation.ValidateUserName(AdminNewUserName);
			await RefreshAdminUsersAsync((await account.RenameManagedUserAsync(SelectedAdminUser.UserName, AdminNewUserName)).UserName);
		}, "Профиль пользователя обновлён.");
	}

	[RelayCommand]
	private Task ModerateSelectedUserAsync()
	{
		return AccountAction(async () =>
		{
			if ((object)SelectedAdminUser == null)
			{
				throw new ArgumentException("Выберите пользователя.");
			}
			if (string.IsNullOrWhiteSpace(AdminModerationReason) || AdminModerationReason.Trim().Length < 5)
			{
				throw new ArgumentException("Укажите причину длиной не менее 5 символов.");
			}
			int? durationMinutes = null;
			string selectedModerationAction = SelectedModerationAction;
			if ((selectedModerationAction == "mute" || selectedModerationAction == "suspend") ? true : false)
			{
				int num = ((SelectedModerationAction == "mute") ? 30 : 365);
				if (AdminModerationDurationDays < 1 || AdminModerationDurationDays > num)
				{
					throw new ArgumentException($"Срок должен быть от 1 до {num} дней.");
				}
				durationMinutes = checked(AdminModerationDurationDays * 1440);
			}
			AdminUserInfo user = SelectedAdminUser;
			await account.ModerateUserAsync(new ModerationRequest(user.UserName, SelectedModerationAction, AdminModerationReason.Trim(), durationMinutes));
			AdminModerationReason = "";
			await RefreshAdminUsersAsync(user.UserName);
		}, "Действие модерации сохранено в журнале.");
	}

	private async Task RefreshAdminUsersAsync(string selectedName)
	{
		IReadOnlyList<AdminUserInfo> readOnlyList = await account.SearchUsersAsync(AdminQuery);
		AdminUsers.Clear();
		foreach (AdminUserInfo item in readOnlyList)
		{
			AdminUsers.Add(item);
		}
		SelectedAdminUser = AdminUsers.FirstOrDefault((AdminUserInfo user) => string.Equals(user.UserName, selectedName, StringComparison.OrdinalIgnoreCase));
	}

	public async Task PollModerationStatusAsync()
	{
		if (!HasProfileAccount || IsApplicationLocked || (object)account.Session == null)
		{
			return;
		}
		await accountGate.WaitAsync();
		try
		{
			ProfileResponse profileResponse = await account.ProfileAsync();
			ShellViewModel shellViewModel = this;
			DateTimeOffset? mutedUntil = profileResponse.MutedUntil;
			int isMuted;
			if (mutedUntil.HasValue)
			{
				DateTimeOffset valueOrDefault = mutedUntil.GetValueOrDefault();
				isMuted = ((valueOrDefault > DateTimeOffset.UtcNow) ? 1 : 0);
			}
			else
			{
				isMuted = 0;
			}
			shellViewModel.IsMuted = (byte)isMuted != 0;
			ModerationWarnings.Clear();
			foreach (ModerationNotice item in profileResponse.ModerationNotices ?? Array.Empty<ModerationNotice>())
			{
				ModerationWarnings.Add(item);
			}
			ModerationWarningText = ((ModerationWarnings.Count == 0) ? "" : $"Предупреждений: {ModerationWarnings.Count}. Последнее: {ModerationWarnings[0].Reason}");
		}
		catch (AccountApiException ex) when (ex.StatusCode == HttpStatusCode.Locked)
		{
			ApplicationLockMessage = ex.Message;
			IsApplicationLocked = true;
			await store.SetSettingAsync("accountModerationLock", "true");
		}
		catch (AccountApiException ex2) when (ex2.StatusCode == HttpStatusCode.Unauthorized)
		{
			account.Restore(null);
			HasProfileAccount = false;
			ProfileAvatar = null;
			ProfileText = "Сессия недействительна. Войдите снова.";
		}
		catch (HttpRequestException)
		{
		}
		finally
		{
			await vault.SaveAsync(RememberMe ? account.Session : null);
			accountGate.Release();
		}
	}

	public Task RetryRestrictedLoginAsync(string password)
	{
		return AccountAction(async () =>
		{
			AccountValidation.ValidateEmail(Email);
			if (string.IsNullOrEmpty(password))
			{
				throw new ArgumentException("Введите пароль.");
			}
			await account.LoginAsync(new LoginRequest(Email, password));
			await vault.SaveAsync(RememberMe ? account.Session : null);
			await LoadProfile();
		}, "Проверка пройдена, доступ восстановлен.");
	}

	private void ScheduleSave()
	{
		if (!loadingNote)
		{
			if (pendingSaves.Remove(noteId, out CancellationTokenSource value))
			{
				value.Cancel();
			}
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			pendingSaves[noteId] = cancellationTokenSource;
			Note snapshot = new Note(noteId, NoteTitle, NoteContent, NotePinned, NoteFavorite, DateTimeOffset.UtcNow);
			saveTasks.RemoveAll((Task t) => t.IsCompleted);
			saveTasks.Add(AutosaveAsync(snapshot, cancellationTokenSource));
		}
	}

	private async Task AutosaveAsync(Note snapshot, CancellationTokenSource cancellation)
	{
		_ = 1;
		try
		{
			await Task.Delay(600, cancellation.Token);
			await store.SaveNoteAsync(snapshot);
			failedNotes.Remove(snapshot.Id);
			Status = "Заметка сохранена автоматически.";
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			failedNotes[snapshot.Id] = snapshot;
			logger.LogWarning(new EventId(101), exception, "Autosave failed");
			Status = "Не удалось сохранить заметку. Текст остаётся в памяти; повторите сохранение или экспортируйте его.";
		}
		finally
		{
			if (pendingSaves.TryGetValue(snapshot.Id, out CancellationTokenSource value) && value == cancellation)
			{
				pendingSaves.Remove(snapshot.Id);
			}
			cancellation.Dispose();
		}
	}

	public Task FlushNotesAsync()
	{
		return Task.WhenAll(saveTasks.ToArray());
	}

	public async Task RunAuthorizedHeaderCheckAsync(string operation)
	{
		Tool.Message = "";
		try
		{
			ToolViewModel tool = Tool;
			string output;
			if (operation == "recon.dns")
			{
				output = await headerChecker.ResolveDnsAsync(Tool.Input);
			}
			else
			{
				output = ((!(operation == "security.tls-certificate")) ? (await headerChecker.InspectAsync(Tool.Input)) : (await headerChecker.InspectTlsAsync(Tool.Input)));
			}
			tool.RecordExternalResult(output);
		}
		catch (ArgumentException ex)
		{
			Tool.Message = ex.Message;
		}
		catch (HttpRequestException)
		{
			Tool.Message = "HTTPS-запрос не выполнен. Проверьте сертификат, доступность цели и настройки сети.";
		}
		catch (SocketException)
		{
			Tool.Message = "DNS-запрос не выполнен. Проверьте имя домена и доступность системного DNS.";
		}
		catch (TaskCanceledException)
		{
			Tool.Message = "Сетевая проверка превысила лимит времени 10 секунд.";
		}
	}

	public Task RetryFailedNotesAsync()
	{
		return Guard(async () =>
		{
			await FlushNotesAsync();
			Note[] array = failedNotes.Values.ToArray();
			foreach (Note note in array)
			{
				await store.SaveNoteAsync(note);
				failedNotes.Remove(note.Id);
			}
		}, "Ожидающие заметки сохранены.");
	}

	public async Task InitializeAsync()
	{
		await Guard(async () =>
		{
			await store.InitializeAsync();
			string deviceId = await store.GetSettingAsync("deviceId");
			if (string.IsNullOrWhiteSpace(deviceId))
			{
				deviceId = Guid.NewGuid().ToString("N");
				await store.SetSettingAsync("deviceId", deviceId);
			}
			account.SetDeviceIdentity(deviceId, Environment.MachineName);
			NeedsWelcome = await store.GetSettingAsync("welcomed") != "true";
			if (await store.GetSettingAsync("accountModerationLock") == "true")
			{
				IsApplicationLocked = true;
				ApplicationLockMessage = "Доступ приостановлен. Повторите вход после завершения проверки администрацией.";
			}
			ApiUrl = (await store.GetSettingAsync("api")) ?? "";
			GithubOwner = (await store.GetSettingAsync("github")) ?? "";
			SupportEmail = (await store.GetSettingAsync("support")) ?? "";
			ShowContext = await store.GetSettingAsync("context") != "false";
			ReducedMotion = await store.GetSettingAsync("motion") == "true";
			await LoadPreferences();
			await LoadNotes();
			await LoadImportedPackagesAsync();
		});
	}

	public async Task RestoreAccountAsync()
	{
		if (ApiUrl.Length <= 0)
		{
			return;
		}
		await AccountAction(async () =>
		{
			account.Configure(ApiUrl);
			AccountClient accountClient = account;
			accountClient.Restore(await vault.LoadAsync());
			if ((object)account.Session != null)
			{
				RememberMe = true;
				await account.RefreshAsync();
				await vault.SaveAsync(account.Session);
				await LoadProfile();
			}
		});
	}

	public async Task Guard(Func<Task> action, string? success = null)
	{
		activeOperations++;
		IsBusy = true;
		try
		{
			await action();
			if (success != null)
			{
				Status = success;
			}
		}
		catch (OperationCanceledException)
		{
			Status = "Операция отменена или время ожидания истекло.";
		}
		catch (HttpRequestException)
		{
			Status = "Нет соединения с сервером. Проверьте сеть и адрес API.";
		}
		catch (Exception ex3)
		{
			logger.LogWarning(new EventId(100), ex3, "Operation failed");
			bool flag = ((ex3 is ArgumentException || ex3 is InvalidOperationException || ex3 is InvalidDataException || ex3 is TimeoutException) ? true : false);
			Status = (flag ? ex3.Message : "Операция не выполнена. Данные не удалены. Проверьте настройки и доступ к файлам.");
		}
		finally
		{
			activeOperations--;
			IsBusy = activeOperations > 0;
		}
	}

	[RelayCommand]
	private Task SaveSettingsAsync()
	{
		return Guard(async () =>
		{
			if (ApiUrl.Length > 0 && (!Uri.TryCreate(ApiUrl, UriKind.Absolute, out Uri result) || result.Scheme != "https"))
			{
				throw new ArgumentException("API должен использовать HTTPS.");
			}
			await store.SetSettingAsync("api", ApiUrl);
			await store.SetSettingAsync("github", GithubOwner);
			await store.SetSettingAsync("support", SupportEmail);
			await store.SetSettingAsync("context", ShowContext ? "true" : "false");
			await store.SetSettingAsync("motion", ReducedMotion ? "true" : "false");
			await store.SetSettingAsync("rememberWindow", RememberWindow ? "true" : "false");
			await store.SetSettingAsync("rememberPage", RememberPage ? "true" : "false");
		}, "Настройки сохранены. Новый адрес API применяется после перезапуска.");
	}

	[RelayCommand]
	private Task LoadRepositoriesAsync()
	{
		return Guard(async () =>
		{
			IReadOnlyList<RepositoryInfo> readOnlyList = await github.GetRepositoriesAsync(GithubOwner);
			Repositories.Clear();
			foreach (RepositoryInfo item in readOnlyList)
			{
				Repositories.Add(item);
			}
			Status = ((readOnlyList.Count == 0) ? "Репозитории не найдены." : $"Загружено репозиториев: {readOnlyList.Count}");
		});
	}

	public Task LoginAsync(string password)
	{
		return AccountAction(async () =>
		{
			AccountValidation.ValidateEmail(Email);
			if (string.IsNullOrEmpty(password))
			{
				throw new ArgumentException("Введите пароль.");
			}
			await account.LoginAsync(new LoginRequest(Email, password));
			await vault.SaveAsync(RememberMe ? account.Session : null);
			await LoadProfile();
		}, "Вход выполнен.");
	}

	public Task RegisterAsync(string password, string confirmation, bool accepted)
	{
		return Guard(async () =>
		{
			AccountValidation.ValidateUserName(UserName);
			AccountValidation.ValidateEmail(Email);
			AccountValidation.ValidateNewPassword(password);
			if (password != confirmation)
			{
				throw new ArgumentException("Пароли не совпадают.");
			}
			if (!accepted)
			{
				throw new ArgumentException("Необходимо принять условия использования.");
			}
			await account.RegisterAsync(new RegisterRequest(UserName, Email, password, accepted));
		}, "Если регистрация доступна, письмо отправлено. Подтвердите почту перед входом.");
	}

	[RelayCommand]
	private Task ForgotAsync()
	{
		return Guard(() => account.RequestResetAsync(Email), "Если адрес зарегистрирован, письмо отправлено.");
	}

	[RelayCommand]
	private Task ResendAsync()
	{
		return Guard(() => account.ResendAsync(Email), "Если требуется подтверждение, письмо отправлено.");
	}

	[RelayCommand]
	private Task RefreshProfileAsync()
	{
		return AccountAction(LoadProfile);
	}

	private async Task LoadProfile()
	{
		ProfileResponse p = await account.ProfileAsync();
		IReadOnlyList<string> source = p.Roles ?? Array.Empty<string>();
		IsOwner = source.Contains("Owner", StringComparer.Ordinal);
		CanManageRoles = IsOwner || source.Contains("Admin", StringComparer.Ordinal);
		string role = source.FirstOrDefault() ?? "Guest";
		UserName = p.UserName;
		Email = p.Email;
		ProfileAccountId = p.Id;
		HasProfileAccount = true;
		ShellViewModel shellViewModel = this;
		DateTimeOffset? mutedUntil = p.MutedUntil;
		int isMuted;
		if (mutedUntil.HasValue)
		{
			DateTimeOffset valueOrDefault = mutedUntil.GetValueOrDefault();
			isMuted = ((valueOrDefault > DateTimeOffset.UtcNow) ? 1 : 0);
		}
		else
		{
			isMuted = 0;
		}
		shellViewModel.IsMuted = (byte)isMuted != 0;
		ModerationWarnings.Clear();
		foreach (ModerationNotice item in p.ModerationNotices ?? Array.Empty<ModerationNotice>())
		{
			ModerationWarnings.Add(item);
		}
		ModerationWarningText = ((ModerationWarnings.Count == 0) ? "" : $"Предупреждений: {ModerationWarnings.Count}. Последнее: {ModerationWarnings[0].Reason}");
		ProfileAvatar = await avatarStore.LoadAsync(p.Id);
		ProfileRoleName = RoleCatalog.RussianName(role);
		ProfileRoleBrush = RoleOption.CreateBrush(RoleCatalog.Color(role));
		ProfileText = $"{p.UserName}\n{p.Email}\nТариф: {p.Plan}\nПочта подтверждена\nДата регистрации: {p.CreatedAt:d}";
		IsApplicationLocked = false;
		await store.SetSettingAsync("accountModerationLock", "false");
		if (RememberMe)
		{
			await vault.SaveAsync(account.Session);
		}
	}

	[RelayCommand]
	private Task LogoutAsync()
	{
		return AccountAction(async () =>
		{
			await account.LogoutAsync();
			await vault.SaveAsync(null);
			CanManageRoles = false;
			IsOwner = false;
			HasProfileAccount = false;
			ProfileAccountId = null;
			ProfileAvatar = null;
			AdminUsers.Clear();
			ProfileText = "Вы вышли из аккаунта.";
		}, "Сессия отозвана на сервере.");
	}

	[RelayCommand]
	private Task GenerateAsync()
	{
		return Guard(async () =>
		{
			PasswordOptions options = new PasswordOptions(PasswordLength, PasswordCount, Upper, Lower, Digits, Symbols, ExcludeAmbiguous);
			Generated = await Task.Run(() => string.Join(Environment.NewLine, PasswordGenerator.Generate(options)));
		}, "Сгенерировано локально. Результат не сохраняется.");
	}

	[RelayCommand]
	private void ClearGenerated()
	{
		Generated = "";
	}

	[RelayCommand]
	private void NewNote()
	{
		loadingNote = true;
		try
		{
			SelectedNote = null;
			noteId = Guid.NewGuid().ToString();
			NoteTitle = "Новая заметка";
			NoteContent = "";
			NotePinned = false;
			NoteFavorite = false;
		}
		finally
		{
			loadingNote = false;
		}
	}

	[RelayCommand]
	private Task SearchNotesAsync()
	{
		return Guard(LoadNotes);
	}

	private async Task LoadNotes()
	{
		List<Note> list = await store.SearchNotesAsync(NoteSearch);
		Notes.Clear();
		foreach (Note item in list)
		{
			Notes.Add(item);
		}
	}

	[RelayCommand]
	private Task SaveNoteAsync()
	{
		return Guard(async () =>
		{
			await FlushNotesAsync();
			Note snapshot = new Note(noteId, NoteTitle, NoteContent, NotePinned, NoteFavorite, DateTimeOffset.UtcNow);
			failedNotes[snapshot.Id] = snapshot;
			await store.SaveNoteAsync(snapshot);
			failedNotes.Remove(snapshot.Id);
			await LoadNotes();
		}, "Заметка сохранена.");
	}

	public Task DeleteSelectedNoteAsync()
	{
		return Guard(async () =>
		{
			string id = SelectedNote?.Id;
			if (id != null)
			{
				await FlushNotesAsync();
				await store.DeleteNoteAsync(id);
				failedNotes.Remove(id);
				if (SelectedNote?.Id == id)
				{
					NewNote();
				}
				await LoadNotes();
			}
		}, "Заметка удалена.");
	}

	public Task ExportNoteAsync(string path)
	{
		return Guard(() => File.WriteAllTextAsync(path, NoteContent), "Заметка экспортирована.");
	}

	public Task ImportNoteAsync(string path)
	{
		return Guard(async () =>
		{
			if (new FileInfo(path).Length > 2000000)
			{
				throw new ArgumentException("Файл превышает 2 МБ.");
			}
			string noteContent = await File.ReadAllTextAsync(path);
			NewNote();
			NoteTitle = Path.GetFileNameWithoutExtension(path);
			NoteContent = noteContent;
		}, "Файл импортирован в редактор. Сохраните заметку.");
	}

	public Task BackupAsync(string path)
	{
		return Guard(() => store.BackupAsync(path), "Резервная копия сохранена.");
	}

	public Task RestoreAsync(string path)
	{
		return Guard(async () =>
		{
			await FlushNotesAsync();
			if (HasUnsavedNotes)
			{
				throw new InvalidOperationException("Сначала сохраните или экспортируйте заметки, для которых возникла ошибка записи.");
			}
			await store.RestoreAsync(path);
			NewNote();
			await LoadNotes();
		}, "Данные восстановлены. Предыдущая база сохранена рядом с local.db. Перезапустите приложение для применения настроек.");
	}

	public Task CompleteWelcomeAsync()
	{
		return store.SetSettingAsync("welcomed", "true");
	}

	public Task SaveProfileAvatarAsync(StorageFile file)
	{
		return AccountAction(async () =>
		{
			if (ProfileAccountId == null)
			{
				throw new InvalidOperationException("Войдите в профиль, чтобы добавить аватар.");
			}
			await avatarStore.SaveAsync(ProfileAccountId, file);
			BitmapImage profileAvatar = await avatarStore.LoadAsync(ProfileAccountId);
			ProfileAvatar = profileAvatar;
		}, "Аватар сохранён на этом компьютере.");
	}

	public Task RemoveProfileAvatarAsync()
	{
		return AccountAction(async () =>
		{
			if (ProfileAccountId == null)
			{
				throw new InvalidOperationException("Войдите в профиль, чтобы удалить аватар.");
			}
			await avatarStore.RemoveAsync(ProfileAccountId);
			ProfileAvatar = null;
		}, "Локальный аватар удалён.");
	}

	public async Task LoadImportedPackagesAsync()
	{
		IReadOnlyList<ImportedToolPackage> readOnlyList = await packageStore.LoadAsync();
		ImportedPackages.Clear();
		foreach (ImportedToolPackage item in readOnlyList)
		{
			ImportedPackages.Add(item);
		}
	}

	private async Task LoadLinuxEntryFilesAsync(ImportedToolPackage? package)
	{
		LinuxEntryFiles.Clear();
		SelectedLinuxEntryFile = null;
		if ((object)package == null)
		{
			return;
		}
		try
		{
			foreach (string item in await packageStore.ListLinuxEntryFilesAsync(package))
			{
				LinuxEntryFiles.Add(item);
			}
			SelectedLinuxEntryFile = LinuxEntryFiles.FirstOrDefault();
		}
		catch (Exception ex) when ((ex is IOException || ex is InvalidDataException || ex is ArgumentException) ? true : false)
		{
			Status = ex.Message;
		}
	}

	[RelayCommand]
	private Task CheckLinuxRuntimeAsync()
	{
		return Guard(async () =>
		{
			LinuxRuntimeInfo linuxRuntimeInfo = await linuxToolRunner.DetectAsync();
			LinuxDistros.Clear();
			foreach (string distribution in linuxRuntimeInfo.Distributions)
			{
				LinuxDistros.Add(distribution);
			}
			LinuxAvailable = linuxRuntimeInfo.IsAvailable;
			SelectedLinuxDistro = LinuxDistros.FirstOrDefault();
			LinuxRuntimeStatus = linuxRuntimeInfo.Status;
		});
	}

	public Task RefreshLinuxRuntimeAsync()
	{
		return CheckLinuxRuntimeAsync();
	}

	public Task RunSelectedLinuxToolAsync()
	{
		return Guard(async () =>
		{
			if ((object)SelectedImportedPackage == null || string.IsNullOrWhiteSpace(SelectedLinuxDistro) || string.IsNullOrWhiteSpace(SelectedLinuxEntryFile))
			{
				throw new ArgumentException("Выберите ZIP-пакет, дистрибутив WSL и файл запуска.");
			}
			LinuxToolOutput = "Запуск в WSL…";
			LinuxToolRunResult linuxToolRunResult = await linuxToolRunner.RunAsync(SelectedImportedPackage, SelectedLinuxDistro, SelectedLinuxEntryFile, SelectedLinuxRuntime);
			LinuxToolOutput = $"Код завершения: {linuxToolRunResult.ExitCode}\n\n{linuxToolRunResult.Output}";
			Status = ((linuxToolRunResult.ExitCode == 0) ? "Linux-инструмент завершился успешно." : $"Linux-инструмент завершился с кодом {linuxToolRunResult.ExitCode}. Проверьте зависимости и вывод.");
		});
	}

	public Task ImportToolArchiveAsync(string path)
	{
		return Guard(async () =>
		{
			ImportedToolPackage item = await packageStore.ImportFileAsync(path);
			await LoadImportedPackagesAsync();
			SelectedImportedPackage = ImportedPackages.FirstOrDefault((ImportedToolPackage p) => p.Id == item.Id);
		}, "ZIP добавлен в каталог. Код не распаковывался и не запускался.");
	}

	[RelayCommand]
	private Task ImportToolUrlAsync()
	{
		return Guard(async () =>
		{
			ImportedToolPackage item = await packageStore.ImportUrlAsync(PackageUrl);
			await LoadImportedPackagesAsync();
			SelectedImportedPackage = ImportedPackages.FirstOrDefault((ImportedToolPackage p) => p.Id == item.Id);
			PackageUrl = "";
		}, "Архив загружен в каталог. Код не распаковывался и не запускался.");
	}

	[RelayCommand]
	private Task RemoveImportedToolAsync()
	{
		return Guard(async () =>
		{
			if ((object)SelectedImportedPackage == null)
			{
				throw new ArgumentException("Выберите пакет в каталоге.");
			}
			await packageStore.RemoveAsync(SelectedImportedPackage);
			SelectedImportedPackage = null;
			await LoadImportedPackagesAsync();
		}, "Пакет удалён из каталога.");
	}

	private async Task LoadPreferences()
	{
		ListMode = await store.GetSettingAsync("listMode") == "true";
		RememberWindow = await store.GetSettingAsync("rememberWindow") != "false";
		RememberPage = await store.GetSettingAsync("rememberPage") != "false";
		if (int.TryParse(await store.GetSettingAsync("windowWidth"), out var result))
		{
			SavedWidth = Math.Clamp(result, 640, 7680);
		}
		if (int.TryParse(await store.GetSettingAsync("windowHeight"), out var result2))
		{
			SavedHeight = Math.Clamp(result2, 480, 4320);
		}
		LastPage = (await store.GetSettingAsync("lastPage")) ?? "tools";
		await LoadOperations("favoriteTools", FavoriteOperations);
		await LoadOperations("recentTools", RecentOperations);
		if (!catalogBound)
		{
			Tool.OperationCompleted += OnToolCompleted;
			catalogBound = true;
		}
	}

	private async Task LoadOperations(string key, ObservableCollection<ToolOperation> target)
	{
		string text = await store.GetSettingAsync(key);
		if (text == null)
		{
			return;
		}
		try
		{
			foreach (string id in (JsonSerializer.Deserialize<string[]>(text) ?? Array.Empty<string>()).Distinct().Take(100))
			{
				ToolOperation toolOperation = ToolEngine.Operations.FirstOrDefault((ToolOperation o) => o.Id == id);
				if ((object)toolOperation != null)
				{
					target.Add(toolOperation);
				}
			}
		}
		catch (JsonException exception)
		{
			logger.LogWarning(new EventId(110), exception, "Invalid tool preferences");
			Status = "Не удалось прочитать список инструментов из настроек.";
		}
	}

	private void OnToolCompleted(ToolOperation operation)
	{
		TrackRecentAsync(operation);
	}

	private async Task TrackRecentAsync(ToolOperation operation)
	{
		try
		{
			RecentOperations.Remove(operation);
			RecentOperations.Insert(0, operation);
			while (RecentOperations.Count > 12)
			{
				RecentOperations.RemoveAt(RecentOperations.Count - 1);
			}
			await store.SetSettingAsync("recentTools", JsonSerializer.Serialize(RecentOperations.Select((ToolOperation o) => o.Id)));
		}
		catch (Exception exception)
		{
			logger.LogWarning(new EventId(111), exception, "Recent tool metadata write failed");
			Status = "Результат готов, но список недавних инструментов не сохранён.";
		}
	}

	[RelayCommand]
	private Task ToggleFavoriteAsync()
	{
		return Guard(async () =>
		{
			ToolOperation selectedOperation = Tool.SelectedOperation;
			if ((object)selectedOperation != null)
			{
				if (!FavoriteOperations.Remove(selectedOperation))
				{
					FavoriteOperations.Add(selectedOperation);
				}
				await store.SetSettingAsync("favoriteTools", JsonSerializer.Serialize(FavoriteOperations.Select((ToolOperation o) => o.Id)));
			}
		}, "Избранное обновлено.");
	}

	[RelayCommand]
	private Task ClearToolHistoryAsync()
	{
		return Guard(async () =>
		{
			RecentOperations.Clear();
			await store.SetSettingAsync("recentTools", "[]");
		}, "Список недавних инструментов очищен.");
	}

	public Task SaveWindowAsync(int width, int height)
	{
		return Guard(async () =>
		{
			if (RememberWindow)
			{
				await store.SetSettingAsync("windowWidth", width.ToString());
				await store.SetSettingAsync("windowHeight", height.ToString());
			}
			if (RememberPage)
			{
				await store.SetSettingAsync("lastPage", LastPage);
			}
			await store.SetSettingAsync("listMode", ListMode ? "true" : "false");
		});
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnCanManageRolesChanged(bool value)
	{
		AdminPanelVisibility = ((!value) ? Visibility.Collapsed : Visibility.Visible);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedAdminUserChanged(AdminUserInfo? value)
	{
		AdminNewUserName = value?.UserName ?? "";
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsApplicationLockedChanged(bool value)
	{
		ApplicationLockVisibility = ((!value) ? Visibility.Collapsed : Visibility.Visible);
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedNoteChanged(Note? value)
	{
		if ((object)value == null)
		{
			return;
		}
		loadingNote = true;
		try
		{
			noteId = value.Id;
			NoteTitle = value.Title;
			NoteContent = value.Content;
			NotePinned = value.Pinned;
			NoteFavorite = value.Favorite;
		}
		finally
		{
			loadingNote = false;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNoteTitleChanged(string value)
	{
		ScheduleSave();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNoteContentChanged(string value)
	{
		ScheduleSave();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNotePinnedChanged(bool value)
	{
		ScheduleSave();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnNoteFavoriteChanged(bool value)
	{
		ScheduleSave();
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnSelectedImportedPackageChanged(ImportedToolPackage? value)
	{
		LoadLinuxEntryFilesAsync(value);
	}
}
