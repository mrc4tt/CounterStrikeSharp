using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace CounterStrikeSharp.API.Core.Logging;

/// <summary>
/// Points <see cref="Console.Out"/> and <see cref="Console.Error"/> at the process's stdout and
/// stderr file descriptors directly.
///
/// On Unix, System.Console sets the terminal up the first time its own stdout or stderr stream is
/// written to, and when that stream is a terminal (a pterodactyl console, screen, tmux) the setup
/// writes the terminfo "keypad transmit" sequence, ESC [ ? 1 h ESC =. The server console showed
/// it as a stray "[?1h=" in front of the first managed log line. The game owns the terminal, so
/// nothing here should set it up: with writers of our own in place, System.Console never does.
/// </summary>
internal static class RawStandardStreams
{
    private static bool s_installed;

    public static void Install()
    {
        if (s_installed || OperatingSystem.IsWindows()) return;
        s_installed = true;

        try
        {
            Console.SetOut(CreateWriter(1));
            Console.SetError(CreateWriter(2));
        }
        catch (Exception)
        {
            // Console keeps its own streams: a stray escape sequence, never a failed start.
        }
    }

    internal static TextWriter CreateWriter(int fileDescriptor) =>
        new StreamWriter(new DescriptorStream(fileDescriptor), new UTF8Encoding(false)) { AutoFlush = true };

    /// <summary>
    /// Writes to a file descriptor with write(2), which is what the game does too.
    ///
    /// Not a FileStream: for a regular file (the server started with "> server.log") that one keeps a
    /// position of its own and writes there, so the game's output and ours overwrote each other.
    ///
    /// A console write never throws at its caller, as System.Console's own streams never do: the
    /// reader of a pipe going away must not turn a plugin's Console.WriteLine into an exception.
    /// </summary>
    private sealed class DescriptorStream(int fileDescriptor) : Stream
    {
        private const int EINTR = 4;
        private const int EAGAIN = 11;
        private const short POLLOUT = 4;

        [StructLayout(LayoutKind.Sequential)]
        private struct PollDescriptor
        {
            public int Descriptor;
            public short Events;
            public short Returned;
        }

        [DllImport("libc", EntryPoint = "write", SetLastError = true)]
        private static extern unsafe nint WriteDescriptor(int descriptor, byte* buffer, nuint count);

        [DllImport("libc", EntryPoint = "poll", SetLastError = true)]
        private static extern unsafe int Poll(PollDescriptor* descriptors, nuint count, int timeoutMs);

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));

        public override unsafe void Write(ReadOnlySpan<byte> buffer)
        {
            fixed (byte* start = buffer)
            {
                var written = 0;
                while (written < buffer.Length)
                {
                    var count = WriteDescriptor(fileDescriptor, start + written, (nuint)(buffer.Length - written));
                    if (count >= 0)
                    {
                        written += (int)count;
                        continue;
                    }

                    switch (Marshal.GetLastPInvokeError())
                    {
                        case EINTR:
                            continue;
                        case EAGAIN:
                            // A non-blocking terminal or pipe that is full: wait for room, but not forever.
                            var wait = new PollDescriptor { Descriptor = fileDescriptor, Events = POLLOUT };
                            if (Poll(&wait, 1, 1000) > 0) continue;
                            return;
                        default:
                            return;
                    }
                }
            }
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }
}
