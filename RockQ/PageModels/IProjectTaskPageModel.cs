using CommunityToolkit.Mvvm.Input;
using RockQ.Models;

namespace RockQ.PageModels;

public interface IProjectTaskPageModel
{
	IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
	bool IsBusy { get; }
}