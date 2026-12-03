using System;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Build with .NET Framework csc.exe /target:winexe /platform:x64
// /r:System.Windows.Forms.dll /out:Assets/StreamingAssets/BackFlash.RawMouse.exe Tools/RawMouseReceiver.cs
internal sealed class RawMouseReceiver : NativeWindow, IDisposable
{
    private const int CountsXOffset = 0;
    private const int StateOffset = 4;
    private const int CountsYOffset = 8;
    private const int ChannelSize = 12;
    private const int ReceivingBothAxes = 3;
    private const int StopRequested = 2;
    private const int InputMessage = 0x00FF;
    private const uint InputData = 0x10000003;
    private const uint ReceiveInBackground = 0x00000100;
    private const int MouseDataSize = 24;
    private const int RelativeXOffset = 12;
    private const int RelativeYOffset = 16;
    private static readonly int HeaderSize = 8 + 2 * IntPtr.Size;

    private readonly MemoryMappedViewAccessor output;
    private readonly uint gameProcessId;
    private readonly byte[] buffer = new byte[HeaderSize + MouseDataSize];
    private int totalX;
    private int totalY;

    private RawMouseReceiver(MemoryMappedViewAccessor output, uint gameProcessId)
    {
        this.output = output;
        this.gameProcessId = gameProcessId;
        CreateHandle(new CreateParams());
    }

    [STAThread]
    private static int Main(string[] args)
    {
        int processId;
        if (args.Length != 2 || !int.TryParse(args[1], out processId) || processId <= 0)
            return 1;

        using (Process game = Process.GetProcessById(processId))
        using (MemoryMappedFile mapping = MemoryMappedFile.OpenExisting(args[0]))
        using (MemoryMappedViewAccessor output = mapping.CreateViewAccessor(0, ChannelSize))
        using (var receiver = new RawMouseReceiver(output, (uint)processId))
        using (var context = new ApplicationContext())
        using (var timer = new Timer { Interval = 100 })
        {
            if (!receiver.RegisterMouse())
            {
                output.Write(StateOffset, -1);
                return 2;
            }

            timer.Tick += delegate
            {
                if (game.HasExited || output.ReadInt32(StateOffset) == StopRequested)
                    context.ExitThread();
            };
            timer.Start();
            output.Write(StateOffset, ReceivingBothAxes);
            Application.Run(context);
            return 0;
        }
    }

    private bool RegisterMouse()
    {
        var mouse = new RawInputDevice
        {
            UsagePage = 1, Usage = 2, Flags = ReceiveInBackground, Window = Handle
        };
        return RegisterRawInputDevices(new[] { mouse }, 1, (uint)Marshal.SizeOf(typeof(RawInputDevice)));
    }

    protected override void WndProc(ref Message message)
    {
        uint foregroundProcess;
        if (message.Msg == InputMessage &&
            GetWindowThreadProcessId(GetForegroundWindow(), out foregroundProcess) != 0 &&
            foregroundProcess == gameProcessId)
        {
            uint size = (uint)buffer.Length;
            uint read = GetRawInputData(message.LParam, InputData, buffer, ref size, (uint)HeaderSize);
            if (read != uint.MaxValue && read >= buffer.Length &&
                BitConverter.ToUInt32(buffer, 0) == 0 &&
                (BitConverter.ToUInt16(buffer, HeaderSize) & 1) == 0)
            {
                int movementX = BitConverter.ToInt32(buffer, HeaderSize + RelativeXOffset);
                int movementY = BitConverter.ToInt32(buffer, HeaderSize + RelativeYOffset);
                if (movementX != 0)
                {
                    totalX = unchecked(totalX + movementX);
                    output.Write(CountsXOffset, totalX);
                }
                if (movementY != 0)
                {
                    totalY = unchecked(totalY + movementY);
                    output.Write(CountsYOffset, totalY);
                }
            }
        }

        base.WndProc(ref message);
    }

    public void Dispose()
    {
        DestroyHandle();
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RawInputDevice
    {
        public ushort UsagePage;
        public ushort Usage;
        public uint Flags;
        public IntPtr Window;
    }

    [DllImport("user32.dll")]
    private static extern bool RegisterRawInputDevices(RawInputDevice[] devices, uint count, uint size);

    [DllImport("user32.dll")]
    private static extern uint GetRawInputData(
        IntPtr input, uint command, [Out] byte[] data, ref uint size, uint headerSize);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
}
