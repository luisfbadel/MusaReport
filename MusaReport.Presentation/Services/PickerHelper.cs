using Microsoft.UI.Xaml;
using System;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace MusaReport.Presentation.Services;

public static class PickerHelper
{
    public static void InitializePickerWithWindow(FileSavePicker picker, Window window)
    {
        var hwnd = WindowNative.GetWindowHandle(window);
        InitializeWithWindow.Initialize(picker, hwnd);
    }
}