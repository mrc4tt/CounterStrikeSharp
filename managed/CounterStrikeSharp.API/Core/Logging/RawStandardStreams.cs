using System;
using System.IO;
using System.Text;
using Microsoft.Win32.SafeHandles;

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

    private static TextWriter CreateWriter(int fileDescriptor)
    {
        // bufferSize 0: no FileStream buffer, the StreamWriter hands over one write per line.
        var stream = new FileStream(new SafeFileHandle((IntPtr)fileDescriptor, ownsHandle: false), FileAccess.Write, 0);
        return new StreamWriter(new WriteErrorsIgnoredStream(stream), new UTF8Encoding(false)) { AutoFlush = true };
    }

    /// <summary>
    /// A console write never throws at its caller, as System.Console's own streams never do: the
    /// reader of a pipe going away must not turn a plugin's Console.WriteLine into an exception.
    /// </summary>
    internal sealed class WriteErrorsIgnoredStream(Stream inner) : Stream
    {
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

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            try
            {
                inner.Write(buffer);
            }
            catch (IOException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
        }

        public override void Flush()
        {
            try
            {
                inner.Flush();
            }
            catch (IOException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
        }

        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
    }
}
