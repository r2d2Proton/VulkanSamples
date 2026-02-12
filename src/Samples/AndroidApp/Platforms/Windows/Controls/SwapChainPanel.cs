#if WINDOWS
using System;
using System.Diagnostics;
using AndroidApp.Controls;
using Core.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Silk.NET.Core.Contexts;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Vulkan.Extensions.KHR;

namespace AndroidApp.Platforms.Windows.Controls;

internal sealed unsafe class VkSurface : IVkSurface, IDisposable
{
    private readonly Vk _vk = Vk.GetApi();
    private readonly Allocator _alloter = new();
    private readonly nint _hwnd;

    public VkSurface(nint hwnd)
    {
        _hwnd = hwnd;
    }

    ~VkSurface()
    {
        Dispose();
    }

    public VkNonDispatchableHandle Create<T>(VkHandle instance, T* allocator) where T : unmanaged
    {
        if (!_vk.TryGetInstanceExtension(new Instance(instance.Handle), out KhrWin32Surface win32Surface))
        {
            throw new InvalidOperationException("KHR Win32 Surface extension is not supported.");
        }

        Win32SurfaceCreateInfoKHR createInfo = new()
        {
            SType = StructureType.Win32SurfaceCreateInfoKhr,
            Hinstance = 0, // TODO: supply real HINSTANCE if needed
            Hwnd = (nint)_hwnd
        };

        SurfaceKHR surface;
        if (win32Surface.CreateWin32Surface(new Instance(instance.Handle), &createInfo, (AllocationCallbacks*)allocator, &surface) != Result.Success)
        {
            throw new InvalidOperationException("Failed to create Win32 surface.");
        }

        return new VkNonDispatchableHandle(surface.Handle);
    }

    public byte** GetRequiredExtensions(out uint count)
    {
        count = 2;

        return _alloter.Alloc([KhrSurface.ExtensionName, KhrWin32Surface.ExtensionName]);
    }

    public void Dispose()
    {
        _alloter.Dispose();
        _vk.Dispose();

        GC.SuppressFinalize(this);
    }
}

internal sealed class Timer : IDisposable
{
    private readonly Stopwatch _stopwatch = new();
    private readonly float _frequency = 1.0f / Stopwatch.Frequency;

    public float DeltaTime { get; private set; }

    public float TotalTime { get; private set; }

    public void Start()
    {
        _stopwatch.Start();
    }

    public void Stop()
    {
        _stopwatch.Stop();
    }

    public void Update()
    {
        long elapsedTicks = _stopwatch.ElapsedTicks;

        DeltaTime = elapsedTicks * _frequency;
        TotalTime += DeltaTime;

        _stopwatch.Restart();
    }

    public void Dispose()
    {
        _stopwatch.Stop();
        _stopwatch.Reset();
    }
}

internal sealed class FrameCallback
{
    private readonly Timer _timer = new();
    private readonly ISwapChainPanel _swapChainPanel;

    public FrameCallback(ISwapChainPanel swapChainPanel)
    {
        _swapChainPanel = swapChainPanel;

        CompositionTarget.Rendering += OnRendering;
        _timer.Start();
    }

    private void OnRendering(object? sender, object e)
    {
        _timer.Update();

        _swapChainPanel.Update(_timer.DeltaTime, _timer.TotalTime);

        _timer.Update();

        _swapChainPanel.Render(_timer.DeltaTime, _timer.TotalTime);
    }

    public void Stop()
    {
        CompositionTarget.Rendering -= OnRendering;
        _timer.Stop();
        _timer.Dispose();
    }
}

internal sealed class SwapChainPanel : Microsoft.UI.Xaml.Controls.Grid
{
    private ISwapChainPanel? _swapChainPanel;
    private FrameCallback? _frameCallback;
    private VkSurface? _vkSurface;

    public SwapChainPanel()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        SizeChanged += OnSizeChanged;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_swapChainPanel is null)
        {
            return;
        }

        nint hwnd = GetHwnd();

        _vkSurface = new VkSurface(hwnd);

        _swapChainPanel.CreateSwapChainPanel(_vkSurface);

        _frameCallback = new FrameCallback(_swapChainPanel);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _frameCallback?.Stop();
        _frameCallback = null;

        if (_swapChainPanel is not null)
        {
            _swapChainPanel.DestroySwapChainPanel();
        }

        _vkSurface?.Dispose();
        _vkSurface = null;
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_swapChainPanel is null)
        {
            return;
        }

        uint width = (uint)Math.Max(0, e.NewSize.Width);
        uint height = (uint)Math.Max(0, e.NewSize.Height);

        _swapChainPanel.Resize(width, height);
    }

    public void AttachSwapChainPanel(ISwapChainPanel swapChainPanel)
    {
        _swapChainPanel = swapChainPanel;
    }

    private static nint GetHwnd()
    {
        // This assumes you have a way to get the native window handle elsewhere.
        // Replace this with your actual WinUI/Maui window handle retrieval.
        throw new NotImplementedException("Provide HWND retrieval logic for your MAUI Windows host.");
    }
}
#endif
