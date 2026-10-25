using System.Runtime.InteropServices;

using TypedWinAPI.GDI32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.User32;

/// <summary>
/// Provides a comprehensive wrapper for user interface functions (user32.dll).
/// </summary>
public static unsafe partial class User32
{
    /// <summary>
    /// The name of the native library.
    /// </summary>
    public const string DLL = "user32.dll";

    #region System & environment

    #region System metrics

    /// <summary> Retrieves the specified system metric or system configuration setting. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial int GetSystemMetrics(SystemMetricIndex index);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial int GetSystemMetricsForDpi(SystemMetricIndex index, uint dpi);

    #endregion

    #region DPI (Windows 10 and 11 only)

    [LibraryImport(DLL, SetLastError = true)]
    public static partial uint GetDpiForWindow(HWND hwnd);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT value);

    #endregion

    #endregion

    #region Windowing

    #region Device Context (DC)

    /// <summary> Retrieves a handle to a device context (DC) for the client area of a specified window or for the entire screen. </summary>
    [LibraryImport(DLL)]
    public static partial HDC GetDC(HWND hwnd);

    /// <summary> Retrieves a handle to a device context (DC) for the entire window, including title bar, menus, and scroll bars. </summary>
    [LibraryImport(DLL)]
    public static partial HDC GetWindowDC(HWND hwnd);

    /// <summary> Releases a device context (DC), freeing it for use by other applications. </summary>
    [LibraryImport(DLL)]
    public static partial int ReleaseDC(HWND hwnd, HDC dcHandle);

    #endregion

    #region Registration and unregistration

    /// <summary> Registers a window class for subsequent use in calls to the CreateWindowExW function. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial ATOM RegisterClassExW(in WNDCLASSEXW classEx);

    #endregion

    #region Creation

    /// <summary> Creates an overlapped, pop-up, or child window with an extended window style. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HWND CreateWindowExW(
        WindowExStyles exStyle, char* classNamePointer, char* windowNamePointer, WindowStyles style,
        int x, int y, int width, int height, HWND parentHWND, HMENU menuHandle, HINSTANCE instanceHandle, void* paramPointer);

#if ManagedStrings
    /// <summary> Creates a window using managed strings for class and window names. </summary>
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial HWND CreateWindowExW(
        WindowExStyles exStyle, string? classNameString, string? windowNameString, WindowStyles style,
        int x, int y, int width, int height, HWND parentHWND, HMENU menuHandle, HINSTANCE instanceHandle, void* paramPointer);
#endif

    #endregion

    #region Destroying

    /// <summary> Destroys the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL DestroyWindow(HWND hwnd);

    #endregion

    #region WndProc

    /// <summary> Calls the default window procedure to provide default processing for any window messages. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial LRESULT DefWindowProcW(HWND hwnd, WndProcMsgType msg, WPARAM wParam, LPARAM lParam);

    /// <summary> Indicates to the system that a thread has made a request to terminate (quit). </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial void PostQuitMessage(int exitCode);

    /// <summary> Retrieves a message from the calling thread's message queue. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetMessageW(out MSG msgOut, HWND hwnd, uint msgFilterMin, uint msgFilterMax);
    /// <summary> Translates virtual-key messages into character messages. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL TranslateMessage(in MSG msgIn);
    /// <summary> Dispatches a message to a window procedure. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial LRESULT DispatchMessageW(in MSG msgIn);
    /// <summary> Places (posts) a message in the message queue associated with the thread that created the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL PostMessageW(HWND hwnd, WndProcMsgType msg, WPARAM wParam, LPARAM lParam);

    /// <summary> Dispatches incoming nonqueued messages, checks the thread message queue for a posted message, and retrieves the message (if any exist). </summary>
    [LibraryImport(DLL)]
    public static partial BOOL PeekMessageW(out MSG msgOut, HWND hwnd, uint msgFilterMin, uint msgFilterMax, PeekMessageRemoveFlags removeMsg);

    /// <summary> Sends the specified message to a window or windows. The function calls the window procedure and does not return until the window procedure has processed the message. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial LRESULT SendMessageW(HWND hwnd, WndProcMsgType msg, WPARAM wParam, LPARAM lParam);

    /// <summary> Retrieves information about the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial void* GetWindowLongPtrW(HWND hwnd, WindowLongIndex index);
    /// <summary> Changes an attribute of the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial void* SetWindowLongPtrW(HWND hwnd, WindowLongIndex index, long newLong);

    #endregion

    #region Window size & position

    /// <summary> Sets the specified window's show state. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL ShowWindow(HWND hwnd, ShowWindowCommand cmdShow);
    /// <summary> Determines the visibility state of the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL IsWindowVisible(HWND hwnd);

    /// <summary> Changes the position and dimensions of the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL MoveWindow(HWND hwnd, int x, int y, int width, int height, BOOL repaintFlag);

    /// <summary> Changes the size, position, and Z order of a child, pop-up, or top-level window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SetWindowPos(HWND hwnd, HWND insertAfterHWND, int x, int y, int xCount, int yCount, SetWindowPosFlags flags);

    /// <summary> Retrieves the dimensions of the bounding rectangle of the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetWindowRect(HWND hwnd, out RECT rectOut);
    /// <summary> Retrieves the coordinates of a window's client area. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetClientRect(HWND hwnd, out RECT rectOut);
    /// <summary> Calculates the required size of the window rectangle, based on the desired client-rectangle size. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL AdjustWindowRectEx(ref RECT rectRef, WindowStyles style, BOOL menuFlag, WindowExStyles exStyle);

    #endregion

    #region Coordinates & Mapping

    /// <summary> Converts the client-area coordinates of a specified point to screen coordinates. </summary>
    [LibraryImport(DLL)]
    public static partial BOOL ClientToScreen(HWND hwnd, ref POINT pointRef);

    /// <summary> Converts the screen coordinates of a specified point on the screen to client-area coordinates. </summary>
    [LibraryImport(DLL)]
    public static partial BOOL ScreenToClient(HWND hwnd, ref POINT pointRef);

    #endregion

    #region Non-Client area

    /// <summary> Changes the text of the specified window's title bar (if it has one). </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial void SetWindowTextW(HWND hwnd, char* textPointer);
#if ManagedStrings
    /// <summary> Changes the window text using a managed string. </summary>
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial void SetWindowTextW(HWND hwnd, string textString);
#endif

    /// <summary> Copies the text of the specified window's title bar into a buffer. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial int GetWindowTextW(HWND hwnd, char* stringPointer, int maxCount);
#if ManagedObjects
    /// <summary> Copies the window text into a managed char array. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial int GetWindowTextW(HWND hwnd, [Out] char[] stringOut, int maxCount);
#endif

    /// <summary> Retrieves the length, in characters, of the specified window's title bar text. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial int GetWindowTextLengthW(HWND hwnd);

    #endregion

    #region Z-Order

    /// <summary> Sets the keyboard focus to the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HWND SetFocus(HWND hwnd);
    /// <summary> Retrieves the handle to the window that has the keyboard focus. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HWND GetFocus();

    /// <summary> Brings the thread that created the specified window into the foreground and activates the window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SetForegroundWindow(HWND hwnd);
    /// <summary> Retrieves a handle to the foreground window (the window with which the user is currently working). </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HWND GetForegroundWindow();

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL EnumChildWindows(HWND parentHWND, delegate* unmanaged[Fastcall]<HWND, LPARAM, BOOL> enumFuncPointer, LPARAM lParam);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HWND FindWindowExW(HWND parentHWND, HWND childAfterHWND, char* className, char* windowText);
#if ManagedStrings
    [LibraryImport(DLL, StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    public static partial HWND FindWindowExW(HWND parentHWND, HWND childAfterHWND, string? className, string? windowText);
#endif

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HWND GetWindow(HWND hwnd, GetWindowCommand cmd);

    #endregion

    #region Parenting

    /// <summary> Retrieves a handle to the specified window's parent or owner. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HWND GetParent(HWND hwnd);
    /// <summary> Changes the parent window of the specified child window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HWND SetParent(HWND childHWND, HWND newParentHWND);

    #endregion

    #region Painting

    /// <summary> Adds a rectangle to the specified window's update region. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL InvalidateRect(HWND hwnd, RECT* rectPointer, BOOL eraseFlag);
    /// <summary> Updates the client area of the specified window by sending a WM_PAINT message. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL UpdateWindow(HWND hwnd);

    /// <summary> Prepares the specified window for painting and fills a <see cref="PAINTSTRUCT"/> structure. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HDC BeginPaint(HWND hwnd, out PAINTSTRUCT paintOut);
    /// <summary> Marks the end of painting in the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL EndPaint(HWND hwnd, in PAINTSTRUCT paintIn);

    /// <summary> Fills a rectangle by using the specified brush. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial int FillRect(HDC dcHandle, in RECT rectIn, HBRUSH brushHandle);

    #endregion

    #region Input

    /// <summary> Posts messages when the mouse pointer leaves a window or hovers over a window for a specified amount of time. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL TrackMouseEvent(ref TRACKMOUSEEVENT eventTrackRef);

    /// <summary> Sets the mouse capture to the specified window belonging to the current thread. </summary>
    [LibraryImport(DLL)]
    public static partial HWND SetCapture(HWND hwnd);

    /// <summary> Releases the mouse capture from a window in the current thread and restores normal mouse input processing. </summary>
    [LibraryImport(DLL)]
    public static partial BOOL ReleaseCapture();

    /// <summary> Determines whether a key is up or down at the time the function is called. </summary>
    [LibraryImport(DLL)]
    public static partial KeyState GetAsyncKeyState(VirtualKey vKey);

    /// <summary> Retrieves the status of the specified virtual key. </summary>
    [LibraryImport(DLL)]
    public static partial KeyState GetKeyState(VirtualKey vKey);

    /// <summary> Retrieves the position of the mouse cursor, in screen coordinates. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetCursorPos(out POINT pointOut);

    /// <summary> Moves the cursor to the specified screen coordinates. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SetCursorPos(int x, int y);

    /// <summary> Sets the cursor shape. </summary>
    [LibraryImport(DLL)]
    public static partial HCURSOR SetCursor(HCURSOR cursorHandle);

    #endregion

    #region Layered windows

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SetLayeredWindowAttributes(HWND hwnd, COLORREF keyColor, BOOLEAN alphaFlag, LayeredWindowFlags flags);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL UpdateLayeredWindow(HWND hwnd,
        HDC dstDCHandle, POINT* destPointPointer, SIZE* sizePointer,
        HDC srcDCHandle, POINT* srcPointPointer,
        COLORREF keyColor, in MSimg32.BLENDFUNCTION blendIn, UpdateLayeredWindowFlags flags);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL UpdateLayeredWindow(HWND hwnd,
        HDC dstDCHandle, in POINT destPointIn, in SIZE sizeIn,
        HDC srcDCHandle, in POINT srcPointIn,
        COLORREF keyColor, in MSimg32.BLENDFUNCTION blendIn, UpdateLayeredWindowFlags flags);

    #endregion

    #region MessageBox

    [LibraryImport(DLL, SetLastError = true)]
    public static partial MessageBoxResult MessageBoxW(HWND hwnd, char* textPointer, char* captionPointer, MessageBoxStyle type);
#if ManagedStrings
    [LibraryImport(DLL, StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    public static partial MessageBoxResult MessageBoxW(HWND hwnd, string? textCaption, string? captionString, MessageBoxStyle type);
#endif

    [LibraryImport(DLL, SetLastError = true)]
    public static partial MessageBoxResult MessageBoxIndirectW(in MSGBOXPARAMSW mbpIn);

    #endregion

    #region Cursor

    /// <summary> Loads the specified cursor resource from the executable file associated with an application instance. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HCURSOR LoadCursorW(HINSTANCE instanceHandle, char* cursorNamePointer);
#if ManagedStrings
    /// <summary> Loads the specified cursor resource using a managed string. </summary>
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial HCURSOR LoadCursorW(HINSTANCE instanceHandle, string cursorNameString);
#endif

    #endregion

    #region Icons

    /// <summary> Loads the specified icon resource from the executable (.exe) file associated with an application instance. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HICON LoadIconW(HINSTANCE instanceHandle, char* iconNamePointer);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial HICON LoadIconW(HINSTANCE instanceHandle, string iconNameString);
#endif

    #endregion

    #endregion
}