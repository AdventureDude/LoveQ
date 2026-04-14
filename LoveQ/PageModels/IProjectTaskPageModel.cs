using CommunityToolkit.Mvvm.Input;
using LoveQ.Models;

namespace LoveQ.PageModels;

public interface IProjectTaskPageModel
{
	IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
	bool IsBusy { get; }
}