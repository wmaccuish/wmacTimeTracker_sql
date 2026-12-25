using System;
using System.Runtime.InteropServices;

public static class NativeMethods
{
    public static readonly IntPtr WTS_CURRENT_SERVER_HANDLE = IntPtr.Zero;
    public const int WTS_CURRENT_SESSION = -1;

    public enum WTS_INFO_CLASS
    {
        WTSClientName = 10
    }

    [DllImport("Wtsapi32.dll", CharSet = CharSet.Unicode)]
    public static extern bool WTSQuerySessionInformation(
        IntPtr hServer,
        Int32 sessionId,
        WTS_INFO_CLASS wtsInfoClass,
        out IntPtr ppBuffer,
        out Int32 pBytesReturned);

    /// <summary>
    /// The WTSFreeMemory function frees memory allocated by a Terminal
    /// Services function.
    /// </summary>
    /// <param name="memory">Pointer to the memory to free.</param>
    [DllImport("wtsapi32.dll", ExactSpelling = true, SetLastError = false)]
    public static extern void WTSFreeMemory(IntPtr memory);
}
