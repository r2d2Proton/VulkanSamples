using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Input;

namespace AndroidApp.ViewModels;

public partial class AppShellViewModel : ObservableRecipient
{
    [ObservableProperty]
    private bool rayQuerySupported = App.PhysicalDevice.RayQuerySupported;
}
