using System;
using System.IO;
using System.Runtime.InteropServices;
using CounterStrikeSharp.API.Core.Logging;
using Xunit;

namespace CounterStrikeSharp.API.Tests;

public class RawStandardStreamsTests
{
    [DllImport("libc", EntryPoint = "write")]
    private static extern nint NativeWrite(int descriptor, byte[] buffer, nuint count);

    [Fact]
    public void OutputRedirectedToAFileKeepsTheGamesLinesAndOursInOrder()
    {
        if (!OperatingSystem.IsLinux()) return;

        var path = Path.GetTempFileName();
        try
        {
            using (var file = File.OpenHandle(path, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite))
            {
                var descriptor = (int)file.DangerousGetHandle();
                void Game(string line) => NativeWrite(descriptor, System.Text.Encoding.UTF8.GetBytes(line + "\n"), (nuint)line.Length + 1);
                var ours = RawStandardStreams.CreateWriter(descriptor);

                Game("game 1");
                ours.Write("ours 1\n");
                Game("game 2, a longer line");
                ours.Write("ours 2\n");
                Game("game 3");
            }

            Assert.Equal("game 1\nours 1\ngame 2, a longer line\nours 2\ngame 3\n", File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void WritingToAClosedDescriptorDoesNotThrow()
    {
        if (!OperatingSystem.IsLinux()) return;
        RawStandardStreams.CreateWriter(-1).WriteLine("nobody reads this");
    }
}
