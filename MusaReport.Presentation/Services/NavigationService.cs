using System;

namespace MusaReport.Presentation.Services;

public sealed class NavigationService : INavigationService
{
    private Action<string>? _navigator;

    public void SetNavigator(Action<string> navigator) => _navigator = navigator;

    public void NavigateTo(string tag)
    {
        _navigator?.Invoke(tag);
    }
}