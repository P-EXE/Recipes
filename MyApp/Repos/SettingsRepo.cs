using LanguageExt;
using LanguageExt.Common;
using MyApp.Tools;

namespace MyApp.Repos;

public class SettingsRepo : ISettingsRepo {
	public async Task<string?> ReadRecipeFolderPath() =>
		await SecureStorage.Default.GetAsync("recipes_folder_path");
}