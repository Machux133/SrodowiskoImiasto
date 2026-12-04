using CommunityToolkit.Mvvm.Input;
using ProjektHAckaton.Models;

namespace ProjektHAckaton.PageModels;

public interface IProjectTaskPageModel
{
    IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
    bool IsBusy { get; }
}