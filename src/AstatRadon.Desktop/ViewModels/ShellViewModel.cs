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
using System.Security.Cryptography;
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
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage;

namespace AstatRadon.Desktop.ViewModels;

public class ShellViewModel(LocalStore store, GitHubClient github, AccountClient account, SessionVault vault, DeviceTrustVault trustVault, ToolViewModel tool, AuthorizedHttpHeaderChecker headerChecker, ToolPackageStore packageStore, LinuxToolRunner linuxToolRunner, AvatarStore avatarStore, ILogger<ShellViewModel> logger) : ObservableObject
{
	private DispatcherQueue? uiDispatcher;

	public void SetUiDispatcher(DispatcherQueue dispatcher) => uiDispatcher = dispatcher;

	private Task OnUiThreadAsync(Action action)
	{
		var dispatcher = uiDispatcher;
		if (dispatcher is null || dispatcher.HasThreadAccess)
		{
			action();
			return Task.CompletedTask;
		}

		var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
		if (!dispatcher.TryEnqueue(() =>
		{
			try
			{
				action();
				completion.TrySetResult(true);
			}
			catch (Exception exception)
			{
				completion.TrySetException(exception);
			}
		}))
		{
			completion.TrySetException(new InvalidOperationException("Не удалось очистить состояние аккаунта в интерфейсе."));
		}
		return completion.Task;
	}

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
				OnPropertyChanging(nameof(NewUserName));
				field = value;
				OnPropertyChanged(nameof(NewUserName));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(NewEmail));
				field = value;
				OnPropertyChanged(nameof(NewEmail));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(SelectedSession));
				field = value;
				OnPropertyChanged(nameof(SelectedSession));
			}
		}
	}

	public ObservableCollection<SessionInfo> Sessions { get; } = new ObservableCollection<SessionInfo>();
	private bool canModerateCommunity;
	public bool CanModerateCommunity
	{
		get => canModerateCommunity;
		private set => SetProperty(ref canModerateCommunity, value);
	}
	private bool canManageUsers;
	private AccountCapabilities? serverCapabilities;
	public AccountCapabilities? ServerCapabilities
	{
		get => serverCapabilities;
		private set => SetProperty(ref serverCapabilities, value);
	}
	public bool CanManageUsers
	{
		get => canManageUsers;
		private set => SetProperty(ref canManageUsers, value);
	}
	private bool canViewAuditLogs;
	public bool CanViewAuditLogs
	{
		get => canViewAuditLogs;
		private set => SetProperty(ref canViewAuditLogs, value);
	}
	private bool canManageProfessionalStatuses;
	public bool CanManageProfessionalStatuses
	{
		get => canManageProfessionalStatuses;
		private set => SetProperty(ref canManageProfessionalStatuses, value);
	}
	private bool canManageSupport;
	public bool CanManageSupport
	{
		get => canManageSupport;
		private set => SetProperty(ref canManageSupport, value);
	}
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
				OnPropertyChanging(nameof(CanManageRoles));
				field = value;
				OnCanManageRolesChanged(value);
				OnPropertyChanged(nameof(CanManageRoles));
			}
		}
	}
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
				OnPropertyChanging(nameof(AdminPanelVisibility));
				field = value;
				OnPropertyChanged(nameof(AdminPanelVisibility));
			}
		}
	} = Visibility.Collapsed;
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
				OnPropertyChanging(nameof(IsOwner));
				field = value;
				OnPropertyChanged(nameof(IsOwner));
			}
		}
	}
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
				OnPropertyChanging(nameof(AdminQuery));
				field = value;
				OnPropertyChanged(nameof(AdminQuery));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(AdminNewUserName));
				field = value;
				OnPropertyChanged(nameof(AdminNewUserName));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(AdminModerationReason));
				field = value;
				OnPropertyChanged(nameof(AdminModerationReason));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(AdminModerationDurationDays));
				field = value;
				OnPropertyChanged(nameof(AdminModerationDurationDays));
			}
		}
	} = 1;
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
				OnPropertyChanging(nameof(SelectedModerationAction));
				field = value;
				OnPropertyChanged(nameof(SelectedModerationAction));
			}
		}
	} = "warn";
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
				OnPropertyChanging(nameof(SelectedRole));
				field = value;
				OnPropertyChanged(nameof(SelectedRole));
			}
		}
	} = "Member";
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
				OnPropertyChanging(nameof(SelectedAdminUser));
				field = value;
				OnSelectedAdminUserChanged(value);
				OnPropertyChanged(nameof(SelectedAdminUser));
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

	public ToolViewModel Tool { get; } = tool;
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
				OnPropertyChanging(nameof(Status));
				field = value;
				OnPropertyChanged(nameof(Status));
			}
		}
	} = "Локальные инструменты готовы к работе.";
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
				OnPropertyChanging(nameof(IsBusy));
				field = value;
				OnPropertyChanged(nameof(IsBusy));
			}
		}
	}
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
				OnPropertyChanging(nameof(ApiUrl));
				field = value;
				OnPropertyChanged(nameof(ApiUrl));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(GithubOwner));
				field = value;
				OnPropertyChanged(nameof(GithubOwner));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(SupportEmail));
				field = value;
				OnPropertyChanged(nameof(SupportEmail));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(ShowContext));
				field = value;
				OnPropertyChanged(nameof(ShowContext));
			}
		}
	} = true;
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
				OnPropertyChanging(nameof(ReducedMotion));
				field = value;
				OnPropertyChanged(nameof(ReducedMotion));
			}
		}
	}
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
				OnPropertyChanging(nameof(RememberMe));
				field = value;
				OnPropertyChanged(nameof(RememberMe));
			}
		}
	} = false;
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
				OnPropertyChanging(nameof(Email));
				field = value;
				OnPropertyChanged(nameof(Email));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(UserName));
				field = value;
				OnPropertyChanged(nameof(UserName));
			}
		}
	} = "";
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string ProfileText
	{
		get
		{
			string text = field;
			if (ProfileAccountId != null)
			{
				text = text + "\nID аккаунта: " + ProfileAccountId;
			}
			return text;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(nameof(ProfileText));
				field = value;
				OnPropertyChanged(nameof(ProfileText));
			}
		}
	} = "Войдите, чтобы загрузить данные аккаунта.";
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
				OnPropertyChanging(nameof(ProfileAvatar));
				field = value;
				OnPropertyChanged(nameof(ProfileAvatar));
			}
		}
	}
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
				OnPropertyChanging(nameof(HasProfileAccount));
				field = value;
				OnPropertyChanged(nameof(HasProfileAccount));
			}
		}
	}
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
				OnPropertyChanging(nameof(ProfileAccountId));
				field = value;
				OnPropertyChanged(nameof(ProfileAccountId));
			}
		}
	}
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
				OnPropertyChanging(nameof(IsApplicationLocked));
				field = value;
				OnIsApplicationLockedChanged(value);
				OnPropertyChanged(nameof(IsApplicationLocked));
			}
		}
	}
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
				OnPropertyChanging(nameof(ApplicationLockVisibility));
				field = value;
				OnPropertyChanged(nameof(ApplicationLockVisibility));
			}
		}
	} = Visibility.Collapsed;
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
				OnPropertyChanging(nameof(ApplicationLockMessage));
				field = value;
				OnPropertyChanged(nameof(ApplicationLockMessage));
			}
		}
	} = "Доступ приостановлен до проверки администрацией.";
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
				OnPropertyChanging(nameof(IsMuted));
				field = value;
				OnPropertyChanged(nameof(IsMuted));
			}
		}
	}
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
				OnPropertyChanging(nameof(ModerationWarningText));
				field = value;
				OnPropertyChanged(nameof(ModerationWarningText));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(ProfileRoleName));
				field = value;
				OnPropertyChanged(nameof(ProfileRoleName));
			}
		}
	} = "";
	public string AccountPlan
	{
		get => field;
		set
		{
			if (!EqualityComparer<string>.Default.Equals(field, value))
			{
				OnPropertyChanging(nameof(AccountPlan));
				field = value;
				OnPropertyChanged(nameof(AccountPlan));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(ProfileRoleBrush));
				field = value;
				OnPropertyChanged(nameof(ProfileRoleBrush));
			}
		}
	} = RoleOption.CreateBrush("#94A3B8");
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
				OnPropertyChanging(nameof(NoteSearch));
				field = value;
				OnPropertyChanged(nameof(NoteSearch));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(SelectedNote));
				field = value;
				OnSelectedNoteChanged(value);
				OnPropertyChanged(nameof(SelectedNote));
			}
		}
	}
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
				OnPropertyChanging(nameof(NoteTitle));
				field = value;
				OnNoteTitleChanged(value);
				OnPropertyChanged(nameof(NoteTitle));
			}
		}
	} = "Новая заметка";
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
				OnPropertyChanging(nameof(NoteContent));
				field = value;
				OnNoteContentChanged(value);
				OnPropertyChanged(nameof(NoteContent));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(NotePinned));
				field = value;
				OnNotePinnedChanged(value);
				OnPropertyChanged(nameof(NotePinned));
			}
		}
	}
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
				OnPropertyChanging(nameof(NoteFavorite));
				field = value;
				OnNoteFavoriteChanged(value);
				OnPropertyChanged(nameof(NoteFavorite));
			}
		}
	}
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
				OnPropertyChanging(nameof(PasswordLength));
				field = value;
				OnPropertyChanged(nameof(PasswordLength));
			}
		}
	} = 24;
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
				OnPropertyChanging(nameof(PasswordCount));
				field = value;
				OnPropertyChanged(nameof(PasswordCount));
			}
		}
	} = 1;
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
				OnPropertyChanging(nameof(Upper));
				field = value;
				OnPropertyChanged(nameof(Upper));
			}
		}
	} = true;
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
				OnPropertyChanging(nameof(Lower));
				field = value;
				OnPropertyChanged(nameof(Lower));
			}
		}
	} = true;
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
				OnPropertyChanging(nameof(Digits));
				field = value;
				OnPropertyChanged(nameof(Digits));
			}
		}
	} = true;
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
				OnPropertyChanging(nameof(Symbols));
				field = value;
				OnPropertyChanged(nameof(Symbols));
			}
		}
	} = true;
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
				OnPropertyChanging(nameof(ExcludeAmbiguous));
				field = value;
				OnPropertyChanged(nameof(ExcludeAmbiguous));
			}
		}
	} = true;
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
				OnPropertyChanging(nameof(Generated));
				field = value;
				OnPropertyChanged(nameof(Generated));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(PackageUrl));
				field = value;
				OnPropertyChanged(nameof(PackageUrl));
			}
		}
	} = "";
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
				OnPropertyChanging(nameof(SelectedImportedPackage));
				field = value;
				OnPropertyChanged(nameof(SelectedImportedPackage));
			}
		}
	}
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
				OnPropertyChanging(nameof(LinuxRuntimeStatus));
				field = value;
				OnPropertyChanged(nameof(LinuxRuntimeStatus));
			}
		}
	} = "Проверьте наличие WSL для запуска Linux-инструментов.";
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
				OnPropertyChanging(nameof(LinuxAvailable));
				field = value;
				OnPropertyChanged(nameof(LinuxAvailable));
			}
		}
	}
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
				OnPropertyChanging(nameof(SelectedLinuxDistro));
				field = value;
				OnPropertyChanged(nameof(SelectedLinuxDistro));
			}
		}
	}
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
				OnPropertyChanging(nameof(SelectedLinuxEntryFile));
				field = value;
				OnPropertyChanged(nameof(SelectedLinuxEntryFile));
			}
		}
	}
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
				OnPropertyChanging(nameof(SelectedLinuxRuntime));
				field = value;
				OnPropertyChanged(nameof(SelectedLinuxRuntime));
			}
		}
	} = "python3";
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
				OnPropertyChanging(nameof(LinuxToolOutput));
				field = value;
				OnPropertyChanged(nameof(LinuxToolOutput));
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
				OnPropertyChanging(nameof(ListMode));
				field = value;
				OnPropertyChanged(nameof(ListMode));
			}
		}
	}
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
				OnPropertyChanging(nameof(RememberWindow));
				field = value;
				OnPropertyChanged(nameof(RememberWindow));
			}
		}
	} = true;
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
				OnPropertyChanging(nameof(RememberPage));
				field = value;
				OnPropertyChanged(nameof(RememberPage));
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
				ClearAuthenticatedUiState("Сессия недействительна. Войдите снова.");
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
	private Task RenameAsync()
	{
		return AccountAction(async () =>
		{
			AccountValidation.ValidateUserName(NewUserName);
			await account.RenameAsync(NewUserName);
			await LoadProfile();
		}, "Имя пользователя изменено.");
	}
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
			if (SelectedSession is { } selected)
			{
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

	public Task DeleteAccountAsync(string password, string confirmation, string? totpCode)
	{
		return AccountAction(async () =>
		{
			try { await account.DeleteAccountAsync(password, confirmation, totpCode); }
            catch (AccountApiException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
            { throw new InvalidOperationException("Пароль или второй фактор отклонён. Проверьте данные и повторите.", ex); }
            account.Restore(null);
            await OnUiThreadAsync(() => ClearAuthenticatedUiState("Аккаунт удалён. Локальные заметки сохранены."));
            try { await vault.SaveAsync(null); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { throw new InvalidOperationException("Аккаунт удалён на сервере, но локальный файл сессии не удалось очистить. Проверьте доступ к папке приложения.", ex); }
		}, "Аккаунт удалён на сервере.");
	}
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
	private Task AssignRoleAsync()
	{
		return AccountAction(async () =>
		{
			if (SelectedAdminUser is not { } target)
			{
				throw new ArgumentException("Выберите пользователя.");
			}
			await account.AssignRoleAsync(target.UserName, SelectedRole);
			await RefreshAdminUsersAsync(target.UserName);
		}, "Роль пользователя обновлена.");
	}
	private Task RenameManagedUserAsync()
	{
		return AccountAction(async () =>
		{
			if (SelectedAdminUser is not { } target)
			{
				throw new ArgumentException("Выберите пользователя.");
			}
			AccountValidation.ValidateUserName(AdminNewUserName);
			await RefreshAdminUsersAsync((await account.RenameManagedUserAsync(target.UserName, AdminNewUserName)).UserName);
		}, "Профиль пользователя обновлён.");
	}
	private Task ModerateSelectedUserAsync()
	{
		return AccountAction(async () =>
		{
			if (SelectedAdminUser is not { } user)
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
		if (!HasProfileAccount || IsApplicationLocked || account.Session is null)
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
			ClearAuthenticatedUiState("Сессия недействительна. Войдите снова.");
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
			await AuthenticateAndLoadProfileAsync(new LoginRequest(Email, password));
		}, "Проверка пройдена, доступ восстановлен.");
	}

	private void ScheduleSave()
	{
		if (!loadingNote)
		{
			if (pendingSaves.Remove(noteId, out CancellationTokenSource? value) && value is not null)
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
			if (pendingSaves.TryGetValue(snapshot.Id, out CancellationTokenSource? value) && value == cancellation)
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
			string? deviceId = await store.GetSettingAsync("deviceId");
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

	public async Task RestoreAccountAsync(Func<Task<string?>>? requestTrustedSecondFactor = null)
	{
		if (ApiUrl.Length <= 0)
		{
			return;
		}
		await AccountAction(async () =>
		{
			account.Configure(ApiUrl);
			RememberMe = false;
			var handoff = await LoginHandoff.TakeAsync();
			account.Restore(handoff);
			await vault.SaveAsync(null);
			if (handoff is null)
			{
				if (await store.GetSettingAsync("deviceTrustEnabled") == "true")
				{
					var secondFactorRequested = false;
					try
					{
						try { await account.LoginTrustedDeviceAsync(trustVault); }
						catch (AccountApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized && ex.Message.Contains("двухфакторной", StringComparison.OrdinalIgnoreCase))
						{
							secondFactorRequested = true;
							var code = requestTrustedSecondFactor is null ? null : await requestTrustedSecondFactor();
							if (string.IsNullOrWhiteSpace(code))
							{
								account.Restore(null);
								Status = "Вход с доверенного устройства отменён. Можно войти через ASTAT Gateway.";
								return;
							}
							await account.LoginTrustedDeviceAsync(trustVault, code.Trim());
						}
						await LoadProfile();
						Status = "Вход выполнен с доверенного устройства по криптографической проверке.";
						return;
					}
					catch (AccountApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
					{
						account.Restore(null);
						if (secondFactorRequested)
							Status = "Код TOTP или резервный код не принят. Доверие устройства сохранено; повторите вход через Gateway или попробуйте снова.";
						else if (ex.Message.Contains("двухфакторной", StringComparison.OrdinalIgnoreCase))
							Status = "Для доверенного входа требуется свежий TOTP или резервный код.";
						else
						{
							trustVault.Delete(); await store.SetSettingAsync("deviceTrustEnabled", "false");
							Status = "Доверие устройства отозвано или изменились данные установки. Войдите через Gateway.";
						}
						return;
					}
					catch (HttpRequestException) { account.Restore(null); Status = "Сервер доверия недоступен. Проверьте соединение или войдите через Gateway."; return; }
					catch (Exception ex) when (ex is CryptographicException or NotSupportedException)
					{
						account.Restore(null);
						trustVault.Delete();
						await store.SetSettingAsync("deviceTrustEnabled", "false");
						Status = "Ключ доверенного устройства недоступен. Автоматический вход отключён; войдите через ASTAT Gateway.";
						return;
					}
				}
				Status = "Для входа в аккаунт введите email и пароль. Автоматический вход с доверенного устройства отключён.";
				return;
			}
			try
			{
				await LoadProfile();
				Status = "Вход подтверждён через ASTAT Gateway.";
			}
			catch
			{
				account.Restore(null);
				throw;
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
	private Task SaveSettingsAsync()
	{
		return Guard(async () =>
		{
			if (ApiUrl.Length > 0 && (!Uri.TryCreate(ApiUrl, UriKind.Absolute, out Uri? result) || result is null || result.Scheme != "https"))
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
			await AuthenticateAndLoadProfileAsync(new LoginRequest(Email, password));
		}, "Вход выполнен.");
	}

	public Task RegisterAsync(string password, string confirmation, bool acceptedTerms, bool acceptedPrivacy)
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
			if (!acceptedTerms)
			{
				throw new ArgumentException("Необходимо принять условия использования.");
			}
			if (!acceptedPrivacy)
			{
				throw new ArgumentException("Необходимо принять политику конфиденциальности.");
			}
			await account.RegisterAsync(new RegisterRequest(UserName, Email, password, true, true,
				LegalDocumentVersions.Terms, LegalDocumentVersions.Privacy));
		}, "Если регистрация доступна, письмо отправлено. Подтвердите почту перед входом.");
	}
	private Task ForgotAsync()
	{
		return Guard(() => account.RequestResetAsync(Email), "Если адрес зарегистрирован, письмо отправлено.");
	}
	private Task ResendAsync()
	{
		return Guard(() => account.ResendAsync(Email), "Если требуется подтверждение, письмо отправлено.");
	}
	private Task RefreshProfileAsync()
	{
		return AccountAction(LoadProfile);
	}

	private async Task AuthenticateAndLoadProfileAsync(LoginRequest request)
	{
		await account.LoginAsync(request);
		try
		{
			await LoadProfile();
		}
		catch
		{
			account.Restore(null);
			ClearAuthenticatedUiState("Не удалось загрузить профиль. Войдите снова.");
			await vault.SaveAsync(null);
			throw;
		}
	}

	private async Task LoadProfile()
	{
		ProfileResponse p = await account.ProfileAsync();
		var capabilities = p.Capabilities;
		ServerCapabilities = capabilities;
		IsOwner = capabilities?.IsOwner == true;
		CanModerateCommunity = capabilities?.CanModerateCommunity == true;
		CanManageUsers = capabilities?.CanManageUsers == true;
		CanViewAuditLogs = capabilities?.CanViewAuditLogs == true;
		CanManageRoles = capabilities?.CanManageRoles == true;
		CanManageProfessionalStatuses = capabilities?.CanManageProfessionalStatuses == true;
		CanManageSupport = capabilities?.CanManageSupport == true;
		IReadOnlyList<string> source = p.Roles ?? Array.Empty<string>();
		string role = source.FirstOrDefault() ?? "Guest";
		UserName = p.UserName;
		AccountPlan = p.Plan;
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
	private Task LogoutAsync()
	{
		return AccountAction(async () =>
		{
			try
			{
				await account.LogoutAsync();
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("Локальный выход выполнен, но сервер не подтвердил отзыв сессии. Проверьте активные сессии на сайте.", ex);
			}
			finally
			{
				account.Restore(null);
				try { await vault.SaveAsync(null); }
				finally { await OnUiThreadAsync(() => ClearAuthenticatedUiState("Вы вышли из аккаунта на этом устройстве.")); }
			}
		}, "Сессия отозвана на сервере.");
	}
	private void ClearAuthenticatedUiState(string profileMessage)
	{
		ServerCapabilities = null;
		CanManageRoles = false;
		CanManageProfessionalStatuses = false;
		CanManageSupport = false;
		CanModerateCommunity = false;
		CanManageUsers = false;
		CanViewAuditLogs = false;
		IsOwner = false;
		HasProfileAccount = false;
		ProfileAccountId = null;
		AccountPlan = "";
		UserName = "";
		Email = "";
		ProfileRoleName = "";
		ProfileRoleBrush = RoleOption.CreateBrush("#94A3B8");
		ProfileAvatar = null;
		IsMuted = false;
		ModerationWarnings.Clear();
		ModerationWarningText = "";
		AdminUsers.Clear();
		SelectedAdminUser = null;
		AdminQuery = "";
		AdminModerationReason = "";
		Sessions.Clear();
		SelectedSession = null;
		NewUserName = "";
		NewEmail = "";
		ProfileText = profileMessage;
	}
	private Task GenerateAsync()
	{
		return Guard(async () =>
		{
			PasswordOptions options = new PasswordOptions(PasswordLength, PasswordCount, Upper, Lower, Digits, Symbols, ExcludeAmbiguous);
			Generated = await Task.Run(() => string.Join(Environment.NewLine, PasswordGenerator.Generate(options)));
		}, "Сгенерировано локально. Результат не сохраняется.");
	}
	private void ClearGenerated()
	{
		Generated = "";
	}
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
			string? id = SelectedNote?.Id;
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
			BitmapImage? profileAvatar = await avatarStore.LoadAsync(ProfileAccountId);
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

	public async Task SelectImportedPackageAsync(ImportedToolPackage? package)
	{
		SelectedImportedPackage = package;
		await LoadLinuxEntryFilesAsync(package);
	}

	private async Task LoadLinuxEntryFilesAsync(ImportedToolPackage? package)
	{
		LinuxEntryFiles.Clear();
		SelectedLinuxEntryFile = null;
		if (package is null)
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
			if (SelectedImportedPackage is null || string.IsNullOrWhiteSpace(SelectedLinuxDistro) || string.IsNullOrWhiteSpace(SelectedLinuxEntryFile))
			{
				throw new ArgumentException("Выберите ZIP-пакет, дистрибутив WSL и файл запуска.");
			}
			LinuxToolOutput = "Запуск в WSL…";
			LinuxToolRunResult linuxToolRunResult = await linuxToolRunner.RunAsync(SelectedImportedPackage!, SelectedLinuxDistro!, SelectedLinuxEntryFile!, SelectedLinuxRuntime);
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
			await SelectImportedPackageAsync(ImportedPackages.FirstOrDefault((ImportedToolPackage p) => p.Id == item.Id));
		}, "ZIP добавлен в каталог. Код не распаковывался и не запускался.");
	}
	private Task ImportToolUrlAsync()
	{
		return Guard(async () =>
		{
			ImportedToolPackage item = await packageStore.ImportUrlAsync(PackageUrl);
			await LoadImportedPackagesAsync();
			await SelectImportedPackageAsync(ImportedPackages.FirstOrDefault((ImportedToolPackage p) => p.Id == item.Id));
			PackageUrl = "";
		}, "Архив загружен в каталог. Код не распаковывался и не запускался.");
	}
	private Task RemoveImportedToolAsync()
	{
		return Guard(async () =>
		{
			if (SelectedImportedPackage is not { } selectedPackage)
			{
				throw new ArgumentException("Выберите пакет в каталоге.");
			}
			await packageStore.RemoveAsync(selectedPackage);
			await SelectImportedPackageAsync(null);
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
		string? text = await store.GetSettingAsync(key);
		if (text == null)
		{
			return;
		}
		try
		{
			foreach (string id in (JsonSerializer.Deserialize<string[]>(text) ?? Array.Empty<string>()).Distinct().Take(100))
			{
				ToolOperation? toolOperation = ToolEngine.Operations.FirstOrDefault((ToolOperation o) => o.Id == id);
				if (toolOperation is not null)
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
		_ = TrackRecentAsync(operation);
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
		if (value is null)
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

}
