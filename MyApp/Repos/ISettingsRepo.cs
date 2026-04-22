using LanguageExt;
using LanguageExt.Common;
using MyApp.Tools;

namespace MyApp.Repos;

public interface ISettingsRepo {
	public Task<string?> ReadRecipeFolderPath();
}