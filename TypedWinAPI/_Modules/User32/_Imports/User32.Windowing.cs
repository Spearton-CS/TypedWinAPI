using System.Runtime.InteropServices;

namespace TypedWinAPI.User32;

unsafe partial class User32
{
    #region Registration and unregistration

    /// <summary> Registers a window class for subsequent use in calls to the CreateWindowExW function. </summary>
    [LibraryImport(DLL, EntryPoint = "RegisterClassExW", SetLastError = true)]
    public static partial Atom RegisterClass(in WndClassExW classEx);

    #endregion

    #region Creation

    /// <summary> Creates an overlapped, pop-up, or child window with an extended window style. </summary>
    [LibraryImport(DLL, EntryPoint = "CreateWindowExW", SetLastError = true)]
    public static partial WindowHandle CreateWindow(
        WindowExStyles exStyle, char* classNamePointer, char* windowNamePointer, WindowStyles style,
        int x, int y, int width, int height, WindowHandle parentHWND, MenuHandle menuHandle, InstanceHandle instanceHandle, void* paramPointer);

#if ManagedStrings
    /// <summary> Creates a window using managed strings for class and window names. </summary>
    [LibraryImport(DLL, EntryPoint = "CreateWindowExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial WindowHandle CreateWindow(
        WindowExStyles exStyle, string? classNameString, string? windowNameString, WindowStyles style,
        int x, int y, int width, int height, WindowHandle parentHWND, MenuHandle menuHandle, InstanceHandle instanceHandle, void* paramPointer);
#endif

    #endregion

    #region Destroying

    /// <summary> Destroys the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 DestroyWindow(WindowHandle hwnd);

    #endregion

    #region WndProc

    /// <summary> Calls the default window procedure to provide default processing for any window messages. </summary>
    [LibraryImport(DLL, EntryPoint = "DefWindowProcW", SetLastError = true)]
    public static partial SignedResult64 DefWindowProc(WindowHandle hwnd, WndProcMsgType msg, SignedParam64 wParam, UnsignedParam64 lParam);

    /// <summary> Indicates to the system that a thread has made a request to terminate (quit). </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial void PostQuitMessage(int exitCode);

    /// <summary> Retrieves a message from the calling thread's message queue. </summary>
    [LibraryImport(DLL, EntryPoint = "GetMessageW", SetLastError = true)]
    public static partial Bool32 GetMessage(out MSG msgOut, WindowHandle hwnd, uint msgFilterMin, uint msgFilterMax);
    /// <summary> Translates virtual-key messages into character messages. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 TranslateMessage(in MSG msgIn);
    /// <summary> Dispatches a message to a window procedure. </summary>
    [LibraryImport(DLL, EntryPoint = "DispatchMessageW", SetLastError = true)]
    public static partial SignedResult64 DispatchMessage(in MSG msgIn);
    /// <summary> Places (posts) a message in the message queue associated with the thread that created the specified window. </summary>
    [LibraryImport(DLL, EntryPoint = "PostMessageW", SetLastError = true)]
    public static partial Bool32 PostMessage(WindowHandle hwnd, WndProcMsgType msg, SignedParam64 wParam, UnsignedParam64 lParam);

    /// <summary> Retrieves information about the specified window. </summary>
    [LibraryImport(DLL, EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
    public static partial void* GetWindowLongPtr(WindowHandle hwnd, WindowLongIndex index);
    /// <summary> Changes an attribute of the specified window. </summary>
    [LibraryImport(DLL, EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
    public static partial void* SetWindowLongPtr(WindowHandle hwnd, WindowLongIndex index, long newLong);

    #endregion

    #region Window size & position

    /// <summary> Sets the specified window's show state. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 ShowWindow(WindowHandle hwnd, ShowWindowCommand cmdShow);
    /// <summary> Determines the visibility state of the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 IsWindowVisible(WindowHandle hwnd);

    /// <summary> Changes the position and dimensions of the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 MoveWindow(WindowHandle hwnd, int x, int y, int width, int height, Bool32 repaintFlag);

    /// <summary> Changes the size, position, and Z order of a child, pop-up, or top-level window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 SetWindowPos(WindowHandle hwnd, WindowHandle insertAfterHWND, int x, int y, int xCount, int yCount, SetWindowPosFlags flags);

    /// <summary> Retrieves the dimensions of the bounding rectangle of the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 GetWindowRect(WindowHandle hwnd, out Rectangle32 rectOut);
    /// <summary> Retrieves the coordinates of a window's client area. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 GetClientRect(WindowHandle hwnd, out Rectangle32 rectOut);
    /// <summary> Calculates the required size of the window rectangle, based on the desired client-rectangle size. </summary>
    [LibraryImport(DLL, EntryPoint = "AdjustWindowRectEx", SetLastError = true)]
    public static partial Bool32 AdjustWindowRect(ref Rectangle32 rectRef, WindowStyles style, Bool32 menuFlag, WindowExStyles exStyle);

    #endregion

    #region Non-Client area

    /// <summary> Changes the text of the specified window's title bar (if it has one). </summary>
    [LibraryImport(DLL, EntryPoint = "SetWindowTextW", SetLastError = true)]
    public static partial void SetWindowText(WindowHandle hwnd, char* textPointer);
#if ManagedStrings
    /// <summary> Changes the window text using a managed string. </summary>
    [LibraryImport(DLL, EntryPoint = "SetWindowTextW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial void SetWindowText(WindowHandle hwnd, string textString);
#endif

    /// <summary> Copies the text of the specified window's title bar into a buffer. </summary>
    [LibraryImport(DLL, EntryPoint = "GetWindowTextW", SetLastError = true)]
    public static partial int GetWindowText(WindowHandle hwnd, char* stringPointer, int maxCount);
#if ManagedObjects
    /// <summary> Copies the window text into a managed char array. </summary>
    [LibraryImport(DLL, EntryPoint = "GetWindowTextW", SetLastError = true)]
    public static partial int GetWindowText(WindowHandle hwnd, [Out] char[] stringOut, int maxCount);
#endif

    /// <summary> Retrieves the length, in characters, of the specified window's title bar text. </summary>
    [LibraryImport(DLL, EntryPoint = "GetWindowTextLengthW", SetLastError = true)]
    public static partial int GetWindowTextLength(WindowHandle hwnd);

    #endregion

    #region Z-Order

    /// <summary> Sets the keyboard focus to the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial WindowHandle SetFocus(WindowHandle hwnd);
    /// <summary> Retrieves the handle to the window that has the keyboard focus. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial WindowHandle GetFocus();

    /// <summary> Brings the thread that created the specified window into the foreground and activates the window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 SetForegroundWindow(WindowHandle hwnd);
    /// <summary> Retrieves a handle to the foreground window (the window with which the user is currently working). </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial WindowHandle GetForegroundWindow();

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 EnumChildWindows(WindowHandle parentHWND, delegate* unmanaged[Fastcall]<WindowHandle, UnsignedParam64, Bool32> enumFuncPointer, UnsignedParam64 lParam);

    [LibraryImport(DLL, EntryPoint = "FindWindowExW", SetLastError = true)]
    public static partial WindowHandle FindWindow(WindowHandle parentHWND, WindowHandle childAfterHWND, char* className, char* windowText);
#if ManagedStrings
    [LibraryImport(DLL, EntryPoint = "FindWindowExW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    public static partial WindowHandle FindWindow(WindowHandle parentHWND, WindowHandle childAfterHWND, string? className, string? windowText);
#endif

    [LibraryImport(DLL, SetLastError = true)]
    public static partial WindowHandle GetWindow(WindowHandle hwnd, GetWindowCommand cmd);

    #endregion

    #region Parenting

    /// <summary> Retrieves a handle to the specified window's parent or owner. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial WindowHandle GetParent(WindowHandle hwnd);
    /// <summary> Changes the parent window of the specified child window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial WindowHandle SetParent(WindowHandle childHWND, WindowHandle newParentHWND);

    #endregion

    #region Painting

    /// <summary> Adds a rectangle to the specified window's update region. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 InvalidateRect(WindowHandle hwnd, Rectangle32* rectPointer, Bool32 eraseFlag);
    /// <summary> Updates the client area of the specified window by sending a WM_PAINT message. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 UpdateWindow(WindowHandle hwnd);

    /// <summary> Prepares the specified window for painting and fills a <see cref="PaintStruct"/> structure. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial DeviceContextHandle BeginPaint(WindowHandle hwnd, out PaintStruct paintOut);
    /// <summary> Marks the end of painting in the specified window. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 EndPaint(WindowHandle hwnd, in PaintStruct paintIn);

    /// <summary> Fills a rectangle by using the specified brush. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial int FillRect(DeviceContextHandle dcHandle, in Rectangle32 rectIn, GDI32.BrushHandle brushHandle);

    #endregion

    #region Input

    /// <summary> Posts messages when the mouse pointer leaves a window or hovers over a window for a specified amount of time. </summary>
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 TrackMouseEvent(ref TrackMouseEvent eventTrackRef);

    #endregion

    #region Layered windows

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 SetLayeredWindowAttributes(WindowHandle hwnd, ColorRGBX keyColor, Bool8 alphaFlag, LayeredWindowFlags flags);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 UpdateLayeredWindow(WindowHandle hwnd,
        DeviceContextHandle dstDCHandle, Point32* destPointPointer, Size32* sizePointer,
        DeviceContextHandle srcDCHandle, Point32* srcPointPointer,
        ColorRGBX keyColor, in MSimg32.BlendFunction blendIn, UpdateLayeredWindowFlags flags);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 UpdateLayeredWindow(WindowHandle hwnd,
        DeviceContextHandle dstDCHandle, in Point32 destPointIn, in Size32 sizeIn,
        DeviceContextHandle srcDCHandle, in Point32 srcPointIn,
        ColorRGBX keyColor, in MSimg32.BlendFunction blendIn, UpdateLayeredWindowFlags flags);

    #endregion

    #region MessageBox

    [LibraryImport(DLL, SetLastError = true)]
    public static partial MessageBoxResult MessageBoxW(WindowHandle hwnd, char* textPointer, char* captionPointer, MessageBoxStyle type);
#if ManagedStrings
    [LibraryImport(DLL, StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    public static partial MessageBoxResult MessageBoxW(WindowHandle hwnd, string? textCaption, string? captionString, MessageBoxStyle type);
#endif

    [LibraryImport(DLL, SetLastError = true)]
    public static partial MessageBoxResult MessageBoxIndirectW(in MsgBoxParamsW mbpIn);

    #endregion
}