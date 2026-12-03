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
    private const int CountsXOffset = 0;
    private const int StateOffset = 4;
    private const int CountsYOffset = 8;
    private const int ChannelSize = 12;
    private const int ReceivingBothAxes = 3;
    private const int StopRequested = 2;
    private static MemoryMappedFile sharedInput;
    private static MemoryMappedViewAccessor input;
    private static Process receiver;
    private static int previousTotalX;
    private static int previousTotalY;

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
                sharedInput = MemoryMappedFile.CreateNew(channel, ChannelSize);
                input = sharedInput.CreateViewAccessor(0, ChannelSize);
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
                    if (state == ReceivingBothAxes)
                    {
                        previousTotalX = input.ReadInt32(CountsXOffset);
                        previousTotalY = input.ReadInt32(CountsYOffset);
                        return true;
                    }
                    if (state != 0)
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

    internal static bool TryTakeCounts(out int horizontal, out int vertical)
    {
        horizontal = 0;
        vertical = 0;
        if (input == null || receiver == null || receiver.HasExited || input.ReadInt32(StateOffset) != ReceivingBothAxes)
            return false;

        int totalX = input.ReadInt32(CountsXOffset);
        int totalY = input.ReadInt32(CountsYOffset);
        horizontal = unchecked(totalX - previousTotalX);
        vertical = unchecked(totalY - previousTotalY);
        previousTotalX = totalX;
        previousTotalY = totalY;
        return true;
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
        previousTotalY = 0;
    }
#else
    internal static bool IsSupported => false;
    internal static bool TryStart() => false;
    internal static bool TryTakeCounts(out int horizontal, out int vertical)
    {
        horizontal = 0;
        vertical = 0;
        return false;
    }
    internal static void Stop() { }
#endif
}
