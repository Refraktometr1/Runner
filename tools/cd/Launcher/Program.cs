using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

// Task Scheduler must start a GUI-subsystem executable. A console application
// can receive focus before it gets to process its own command-line switches.
var bin = AppContext.BaseDirectory;
var start = new ProcessStartInfo
{
    FileName = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe"),
    WorkingDirectory = bin,
    UseShellExecute = false,
    CreateNoWindow = true,
    WindowStyle = ProcessWindowStyle.Hidden,
    ArgumentList = { "-NoLogo", "-NoProfile", "-NonInteractive", "-File", Path.Combine(bin, "invoke.ps1") }
};

try
{
    using var worker = Process.Start(start);
    if (worker == null) return 1;
    worker.WaitForExit();
    return worker.ExitCode;
}
catch (Win32Exception error)
{
    return error.NativeErrorCode;
}
