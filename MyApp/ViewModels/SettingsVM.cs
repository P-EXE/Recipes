using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyApp.Repos;

namespace MyApp.ViewModels;

public partial class SettingsVM : ObservableObject {
	private readonly ISettingsRepo _settingsRepo;
	private readonly Task _initTask;
	[ObservableProperty] public partial bool IsLoading { get; set; }

	[ObservableProperty]
	public partial string[] UnitSystem { get; set; } = [
		"Metric",
		"US",
		"UK"
	];

	[ObservableProperty] public partial string SelectedUnitSystem { get; set; } = "Metric";

	[ObservableProperty] public partial string? RecipesFolderPath { get; set; }

	public SettingsVM(ISettingsRepo settingsRepo) {
		_settingsRepo = settingsRepo;
		_initTask = InitAsync();
	}

	[RelayCommand]
	private async Task InitAsync() {
		IsLoading = true;

		RecipesFolderPath = await _settingsRepo.ReadRecipeFolderPath();
		IsLoading = false;
	}

	[RelayCommand]
	private async Task SetRecipesFolder() {
		var storageReadAccess = await Permissions.RequestAsync<Permissions.StorageRead>();
		switch (storageReadAccess) {
			case PermissionStatus.Denied:
				await Shell.Current.DisplayAlertAsync("Storage Error",
					"Please grant storage permissions", "Ok");
				break;
			case PermissionStatus.Disabled:
				await Shell.Current.DisplayAlertAsync("Storage Error",
					"Storage access is disabled", "Ok");
				break;
			case PermissionStatus.Granted:
			case PermissionStatus.Restricted:
			case PermissionStatus.Limited:
				var result = await FolderPicker.Default.PickAsync();
				if (result.IsSuccessful)
					RecipesFolderPath = result.Folder.Path;
				else if (result.Exception is not null && result.Exception is not OperationCanceledException)
					await Shell.Current.DisplayAlertAsync("Storage Error",
						$"{result.Exception.Message}\n{result.Exception.InnerException}\n{result.Exception.HelpLink}", "Ok");
				break;
		}
	}

	[RelayCommand]
	private async Task ExportAllRecipes() {
	}
}