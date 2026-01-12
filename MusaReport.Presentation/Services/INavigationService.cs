namespace MusaReport.Presentation.Services;

public interface INavigationService
{
    void NavigateTo(string tag);
    void SetNavigator(System.Action<string> navigator);
}