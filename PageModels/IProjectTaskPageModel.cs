using CommunityToolkit.Mvvm.Input;
using gibbstundenplan.Models;

namespace gibbstundenplan.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}