using Microsoft.Maui.Handlers;
using SwapChainPanel = AndroidApp.Controls.SwapChainPanel;
using System.Diagnostics;


#if ANDROID
using PlatformSwapChainPanel = AndroidApp.Platforms.Android.Controls.SwapChainPanel;
#elif WINDOWS
using PlatformSwapChainPanel = AndroidApp.Platforms.Windows.Controls.SwapChainPanel;
#endif

namespace AndroidApp.Handlers;

internal sealed class SwapChainPanelHandler : ViewHandler<AndroidApp.Controls.SwapChainPanel, PlatformSwapChainPanel>
{
    public static IPropertyMapper<AndroidApp.Controls.SwapChainPanel, SwapChainPanelHandler> Mapper =
        new PropertyMapper<AndroidApp.Controls.SwapChainPanel, SwapChainPanelHandler>(ViewHandler.ViewMapper);

    public static CommandMapper<AndroidApp.Controls.SwapChainPanel, SwapChainPanelHandler> CommandMapper =
        new(ViewHandler.ViewCommandMapper);

    public SwapChainPanelHandler() : base(Mapper, CommandMapper)
    {
    }

    protected override PlatformSwapChainPanel CreatePlatformView()
    {
#if ANDROID
        return new PlatformSwapChainPanel(Context, VirtualView);
#elif WINDOWS
        return new PlatformSwapChainPanel(VirtualView);
#endif
    }

    protected override void ConnectHandler(PlatformSwapChainPanel platformView)
    {
        base.ConnectHandler(platformView);
        // breakpoint here if needed
    }

    protected override void DisconnectHandler(PlatformSwapChainPanel platformView)
    {
        base.DisconnectHandler(platformView);
    }
}
