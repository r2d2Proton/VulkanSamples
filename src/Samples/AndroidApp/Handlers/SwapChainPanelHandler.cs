using Microsoft.Maui.Handlers;
using SwapChainPanel = AndroidApp.Controls.SwapChainPanel;

#if ANDROID
using PlatformSwapChainPanel = AndroidApp.Platforms.Android.Controls.SwapChainPanel;
#elif WINDOWS
using PlatformSwapChainPanel = AndroidApp.Platforms.Windows.Controls.SwapChainPanel;
#endif

namespace AndroidApp.Handlers;

internal sealed class SwapChainPanelHandler : ViewHandler<SwapChainPanel, PlatformSwapChainPanel>
{
    public static PropertyMapper<SwapChainPanel, SwapChainPanelHandler> mapper = new(ViewMapper);
    public static CommandMapper<SwapChainPanel, SwapChainPanelHandler> commandMapper = new(ViewCommandMapper);

    public SwapChainPanelHandler() : base(mapper, commandMapper)
    {
    }

    protected override PlatformSwapChainPanel CreatePlatformView()
    {
#if ANDROID
        return new PlatformSwapChainPanel(Context, VirtualView);
#elif WINDOWS
        return new PlatformSwapChainPanel();
#endif
    }
}
