#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
using System;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Threading;
using UnityEngine;
#endif

internal static class WindowsRawMouse
{
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    private const int CountsOffset = 0;
    private const int StateOffset = 4;
    private const int Receiving = 1;
    private const int StopRequested = 2;
    private static MemoryMappedFile sharedInput;
    private static MemoryMappedViewAccessor input;
    private static Process receiver;
    private static int previousTotalX;

    internal static bool IsSupported => true;

    internal static bool TryStart()
    {
        if (receiver != null && !receiver.HasExited)
            return true;

        Stop();
        string receiverPath = Path.Combine(Application.streamingAssetsPath, "BackFlash.RawMouse.exe");
        if (!File.Exists(receiverPath))
            return false;

        string channel = "BackFlash.RawMouse." + Guid.NewGuid().ToString("N");
        using (Process current = Process.GetCurrentProcess())
        {
            try
            {
                sharedInput = MemoryMappedFile.CreateNew(channel, 8);
                input = sharedInput.CreateViewAccessor(0, 8);
                receiver = Process.Start(new ProcessStartInfo
                {
                    FileName = receiverPath,
                    Arguments = channel + " " + current.Id,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                });

                var timer = Stopwatch.StartNew();
                while (receiver != null && !receiver.HasExited && timer.ElapsedMilliseconds < 1000)
                {
                    int state = input.ReadInt32(StateOffset);
                    if (state == Receiving)
                    {
                        previousTotalX = input.ReadInt32(CountsOffset);
                        return true;
                    }
                    if (state < 0)
                        break;
                    Thread.Sleep(10);
                }
            }
            catch (System.ComponentModel.Win32Exception) { }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        Stop();
        return false;
    }

    internal static int TakeHorizontalCounts()
    {
        if (input == null)
            return 0;

        int totalX = input.ReadInt32(CountsOffset);
        int counts = unchecked(totalX - previousTotalX);
        previousTotalX = totalX;
        return counts;
    }

    internal static void Stop()
    {
        if (receiver != null)
        {
            if (!receiver.HasExited)
            {
                input.Write(StateOffset, StopRequested);
                if (!receiver.WaitForExit(400))
                {
                    try { receiver.Kill(); }
                    catch (InvalidOperationException) { }
                }
            }
            receiver.Dispose();
            receiver = null;
        }

        input?.Dispose();
        sharedInput?.Dispose();
        input = null;
        sharedInput = null;
        previousTotalX = 0;
    }
#else
    internal static bool IsSupported => false;
    internal static bool TryStart() => false;
    internal static int TakeHorizontalCounts() => 0;
    internal static void Stop() { }
#endif
}
