using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ScreenCapture;

public sealed class GlobalKeyboardHook : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WmKeyDown = 0x0100;
    private const int WmSysKeyDown = 0x0104;
    private const int WmKeyUp = 0x0101;
    private const int WmSysKeyUp = 0x0105;

    private readonly LowLevelKeyboardProc _hookProc;
    private readonly IntPtr _hookHandle;
    private bool _captureKeyDown;

    public event EventHandler? HotkeyPressed;

    public GlobalKeyboardHook()
    {
        _hookProc = HookCallback;
        _hookHandle = SetHook(_hookProc);
    }

    public void Dispose()
    {
        if (_hookHandle != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_hookHandle);
        }
        GC.SuppressFinalize(this);
    }

    private static IntPtr SetHook(LowLevelKeyboardProc callback)
    {
        using var currentProcess = Process.GetCurrentProcess();
        using var currentModule = currentProcess.MainModule;

        var moduleName = currentModule?.ModuleName;
        var moduleHandle = string.IsNullOrWhiteSpace(moduleName)
            ? IntPtr.Zero
            : GetModuleHandle(moduleName);

        var hookHandle = SetWindowsHookEx(WhKeyboardLl, callback, moduleHandle, 0);
        if (hookHandle == IntPtr.Zero)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to install the global keyboard hook.");
        }

        return hookHandle;
    }

    private IntPtr HookCallback(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code >= 0)
        {
            var message = wParam.ToInt32();
            var keyCode = Marshal.ReadInt32(lParam);

            if (keyCode == (int)CaptureHotkey.Key)
            {
                if ((message == WmKeyDown || message == WmSysKeyDown) && !_captureKeyDown && !IsBlockingModifierPressed())
                {
                    _captureKeyDown = true;
                    HotkeyPressed?.Invoke(this, EventArgs.Empty);
                }
                else if (message == WmKeyUp || message == WmSysKeyUp)
                {
                    _captureKeyDown = false;
                }
            }
        }

        return CallNextHookEx(_hookHandle, code, wParam, lParam);
    }

    private static bool IsBlockingModifierPressed() =>
        IsKeyPressed(Keys.LControlKey) ||
        IsKeyPressed(Keys.RControlKey) ||
        IsKeyPressed(Keys.LMenu) ||
        IsKeyPressed(Keys.RMenu) ||
        IsKeyPressed(Keys.LWin) ||
        IsKeyPressed(Keys.RWin);

    private static bool IsKeyPressed(Keys key) => (GetAsyncKeyState((int)key) & 0x8000) != 0;

    private delegate IntPtr LowLevelKeyboardProc(int code, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(
        int idHook,
        LowLevelKeyboardProc lpfn,
        IntPtr hMod,
        uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
}
