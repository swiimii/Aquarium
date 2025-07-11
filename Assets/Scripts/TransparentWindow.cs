using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class TransparentWindow : MonoBehaviour
{
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    [DllImport("user32.dll")]
    private static extern int SetWindowLong( IntPtr hWnd, int nIndex, uint dwNewLong );

    [DllImport("User32.dll")]
    public static extern int GetWindowLong( IntPtr hWnd, int nIndex );

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetWindowPos( IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uflags );

    [DllImport("user32.dll")]
    static extern int SetLayeredWindowAttributes( IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags );

    private struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cxTopHeight;
        public int cxBottomHeight;
    }

    [DllImport("Dwmapi.dll")]
    private static extern uint DwmExtendFrameIntoClientArea( IntPtr hWnd, ref MARGINS margins );

    const int GWL_EXSTYLE = -20;

    const uint WS_EX_LAYERED = 0x00080000;
    const uint WS_EX_TRANSPARENT = 0x00000020;
    const uint WS_EX_TOOLWINDOW = 0x00000080;
    const uint WS_EX_NOACTIVATE = 0x00040000;
    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

    const int LWA_COLORKEY = 0x00000001;

    private IntPtr windowHandle;

    private void Start()
    {
#if !UNITY_EDITOR
        windowHandle = GetActiveWindow();
        MARGINS margins = new MARGINS { cxLeftWidth = -1 };
        DwmExtendFrameIntoClientArea(windowHandle, ref margins);
        SetWindowLong(windowHandle, GWL_EXSTYLE, WS_EX_LAYERED | WS_EX_TRANSPARENT );
        // SetLayeredWindowAttributes(windowHandle, 0, 0, LWA_COLORKEY);
        SetWindowPos(windowHandle, HWND_TOPMOST, 0, 0, 0, 0, 0);
 #endif
    }

    private void Update()
    {
        Vector2 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        SetClickThrough(Physics2D.OverlapPoint(mouseWorldPosition) == null);
    }

    private void SetClickThrough( bool clickthrough )
    {
        if( clickthrough )
        {
            SetWindowLong(windowHandle, GWL_EXSTYLE, WS_EX_LAYERED | WS_EX_TRANSPARENT );
        }
        else
        {
            SetWindowLong(windowHandle, GWL_EXSTYLE, WS_EX_LAYERED );
        }
    }

}
