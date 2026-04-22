using CommunityToolkit.Mvvm.ComponentModel;

namespace MyApp.ViewModels;

public abstract class ViewModel : ObservableObject, IViewModel {
	public required Task InitTask { get; init; }
	public required bool IsLoading { get; set; }

	public abstract Task InitAsync();

	public ViewModel() {
		InitTask = InitAsync();
	}
}

public interface IViewModel {
	protected Task InitTask { get; init; }
	protected bool IsLoading { get; set; }
	protected Task InitAsync();
}