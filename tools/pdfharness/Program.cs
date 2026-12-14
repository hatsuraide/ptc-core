// Functional harness for the in-DLL PDF patch (Ptc.Core.dll + Wine builtin
// XpsPrint.dll). Creates a sample XPS, loads Ptc.Core.dll to run its module
// initializer, then drives XpsPrint.dll!StartXpsPrintJob through the patched
// export and checks the resulting PDF.
//
// usage: pdfharness <sample.xps> <out.pdf> [--no-patch] [--twice] [--cancel] [--bad] [--core=<Ptc.Core.dll>]

using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Xps;
using System.Windows.Xps.Packaging;
using Path = System.IO.Path;

namespace PdfHarness;

[StructLayout(LayoutKind.Sequential)]
internal struct XpsJobStatus
{
    public uint JobId;
    public int CurrentDocument;
    public int CurrentPage;
    public int CurrentPageTotal;
    public int Completion;
    public int JobStatus;
}

[ComImport, Guid("5ab89b06-8194-425f-ab3b-d7a96e350161"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IXpsPrintJob
{
    [PreserveSig]
    int Cancel();

    [PreserveSig]
    int GetJobStatus(out XpsJobStatus status);
}

[ComImport, Guid("7a77dc5f-45d6-4dff-9307-d8cb846347ca"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IXpsPrintJobStream
{
    [PreserveSig]
    int Read(IntPtr buffer, uint count, out uint read);

    [PreserveSig]
    int Write(IntPtr buffer, uint count, out uint written);

    [PreserveSig]
    int Close();
}

internal static class Program
{
    private const int S_OK = 0;
    private const int E_INVALIDARG = unchecked((int)0x80070057);
    private const int XpsJobCompleted = 1;
    private const int XpsJobCancelled = 2;
    private const int XpsJobFailed = 3;

    [DllImport("XpsPrint.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int StartXpsPrintJob(string? printerName, string? jobName, string? outputFileName, IntPtr progressEvent, IntPtr completionEvent, IntPtr pagesOn, uint pagesOnCount, out IntPtr xpsPrintJob, out IntPtr documentStream, IntPtr printTicketStream);

    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumJobsW(IntPtr printer, uint firstJob, uint numberOfJobs, uint level, IntPtr jobs, uint bufferSize, out uint bytesNeeded, out uint jobsReturned);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibraryW(string fileName);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern uint GetModuleFileNameW(IntPtr module, [Out] char[] buffer, uint size);

    [DllImport("kernel32.dll")]
    private static extern uint GetLastError();

    [STAThread]
    private static int Main(string[] args)
    {
        List<string> positional = new();
        bool noPatch = false;
        bool twice = false;
        bool cancel = false;
        bool bad = false;
        string? corePath = Environment.GetEnvironmentVariable("PTC_CORE_DLL");
        foreach (string arg in args)
        {
            if (arg == "--no-patch") noPatch = true;
            else if (arg == "--twice") twice = true;
            else if (arg == "--cancel") cancel = true;
            else if (arg == "--bad") bad = true;
            else if (arg.StartsWith("--core=", StringComparison.Ordinal)) corePath = arg.Substring("--core=".Length);
            else positional.Add(arg);
        }
        if (positional.Count < 2)
        {
            Console.Error.WriteLine("usage: pdfharness <sample.xps> <out.pdf> [--no-patch] [--twice] [--cancel] [--bad] [--core=<Ptc.Core.dll>]");
            return 2;
        }

        string xpsPath = Path.GetFullPath(positional[0]);
        string pdfPath = Path.GetFullPath(positional[1]);
        Directory.CreateDirectory(Path.GetDirectoryName(xpsPath)!);
        Directory.CreateDirectory(Path.GetDirectoryName(pdfPath)!);

        bool ok = true;
        try
        {
            CreateSampleXps(xpsPath);
            byte[] xpsBytes = File.ReadAllBytes(xpsPath);
            Console.WriteLine("sample xps: " + xpsPath + " (" + xpsBytes.Length + " bytes)");

            if (!noPatch)
            {
                corePath ??= Path.Combine(AppContext.BaseDirectory, "Ptc.Core.dll");
                if (!File.Exists(corePath))
                {
                    Console.Error.WriteLine("Ptc.Core.dll not found: " + corePath);
                    return 2;
                }
                Assembly core = Assembly.LoadFrom(corePath);
                Console.WriteLine("loaded core: " + core.GetName().Name + " " + core.GetName().Version + " from " + corePath);
                // LoadFrom alone can leave the module initializer deferred in a
                // host process; run it explicitly (Mathcad gets it on normal load).
                System.Runtime.CompilerServices.RuntimeHelpers.RunModuleConstructor(core.ManifestModule.ModuleHandle);
            }

            ReportXpsPrintModule();
            if (!noPatch)
            {
                ok &= CheckInvalidArgs();
                ok &= CheckEnumJobs();
            }

            ok &= RunJob("Microsoft Print to PDF", "pdfharness job 1", pdfPath, xpsBytes, cancel, expectCompleted: !cancel);
            if (twice)
            {
                string second = Path.ChangeExtension(pdfPath, ".2.pdf");
                ok &= RunJob("Microsoft Print to PDF", "pdfharness job 2", second, xpsBytes, cancel: false, expectCompleted: true);
            }
            if (bad)
            {
                string badPath = Path.ChangeExtension(pdfPath, ".bad.pdf");
                if (File.Exists(badPath)) File.Delete(badPath);
                ok &= RunJob("Microsoft Print to PDF", "pdfharness bad job", badPath, System.Text.Encoding.ASCII.GetBytes("this is not an xps package"), cancel: false, expectCompleted: false);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("harness error: " + ex);
            ok = false;
        }

        Console.WriteLine(ok ? "RESULT: PASS" : "RESULT: FAIL");
        return ok ? 0 : 1;
    }

    private static void ReportXpsPrintModule()
    {
        IntPtr module = LoadLibraryW("XpsPrint.dll");
        if (module == IntPtr.Zero)
        {
            Console.WriteLine("XpsPrint.dll load failed, error=" + GetLastError());
            return;
        }
        char[] buffer = new char[1024];
        uint length = GetModuleFileNameW(module, buffer, (uint)buffer.Length);
        Console.WriteLine("XpsPrint.dll module: " + new string(buffer, 0, (int)length));
    }

    private static bool CheckInvalidArgs()
    {
        int hr = StartXpsPrintJob("Microsoft Print to PDF", "bad", null, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, 0, out IntPtr job, out IntPtr stream, IntPtr.Zero);
        bool ok = hr == E_INVALIDARG && job == IntPtr.Zero && stream == IntPtr.Zero;
        Console.WriteLine("invalid args -> hr=0x" + hr.ToString("X8") + (ok ? " (E_INVALIDARG, ok)" : " (UNEXPECTED)"));
        return ok;
    }

    private static bool CheckEnumJobs()
    {
        bool ok1 = EnumJobsW((IntPtr)1, 0, 0, 1, IntPtr.Zero, 0, out uint needed, out uint returned);
        int err = Marshal.GetLastPInvokeError();
        bool nonNullOk = ok1 && needed == 0 && returned == 0;
        bool ok2 = EnumJobsW(IntPtr.Zero, 0, 0, 1, IntPtr.Zero, 0, out _, out _);
        int nullErr = Marshal.GetLastPInvokeError();
        bool nullOk = !ok2 && nullErr == 6;
        Console.WriteLine("winspool EnumJobsW: non-null=" + (nonNullOk ? "ok" : "FAIL (ret=" + ok1 + ", err=" + err + ")") + ", null=" + (nullOk ? "ok" : "FAIL (ret=" + ok2 + ", err=" + nullErr + ")"));
        return nonNullOk && nullOk;
    }

    private static bool RunJob(string printer, string jobName, string pdfPath, byte[] xpsBytes, bool cancel, bool expectCompleted)
    {
        using ManualResetEvent done = new(false);
        int hr = StartXpsPrintJob(printer, jobName, pdfPath, IntPtr.Zero, done.SafeWaitHandle.DangerousGetHandle(), IntPtr.Zero, 0, out IntPtr jobPtr, out IntPtr streamPtr, IntPtr.Zero);
        Console.WriteLine("StartXpsPrintJob(" + Path.GetFileName(pdfPath) + ") -> hr=0x" + hr.ToString("X8") + ", job=0x" + jobPtr.ToString("X") + ", stream=0x" + streamPtr.ToString("X"));
        if (hr != S_OK || jobPtr == IntPtr.Zero || streamPtr == IntPtr.Zero)
        {
            return false;
        }

        IXpsPrintJob job = (IXpsPrintJob)Marshal.GetObjectForIUnknown(jobPtr);
        IXpsPrintJobStream stream = (IXpsPrintJobStream)Marshal.GetObjectForIUnknown(streamPtr);
        Marshal.Release(jobPtr);
        Marshal.Release(streamPtr);
        try
        {
            if (cancel)
            {
                int cancelHr = job.Cancel();
                Console.WriteLine("Cancel() -> hr=0x" + cancelHr.ToString("X8"));
            }

            const int chunkSize = 65536;
            IntPtr buffer = Marshal.AllocHGlobal(chunkSize);
            try
            {
                int offset = 0;
                while (offset < xpsBytes.Length)
                {
                    int count = Math.Min(chunkSize, xpsBytes.Length - offset);
                    Marshal.Copy(xpsBytes, offset, buffer, count);
                    int writeHr = stream.Write(buffer, (uint)count, out uint written);
                    if (writeHr != S_OK || written != (uint)count)
                    {
                        Console.Error.WriteLine("stream.Write failed at offset " + offset + ": hr=0x" + writeHr.ToString("X8") + ", written=" + written);
                        return false;
                    }
                    offset += count;
                }
                Console.WriteLine("stream.Write: " + xpsBytes.Length + " bytes in " + ((xpsBytes.Length + chunkSize - 1) / chunkSize) + " chunk(s)");
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }

            int closeHr = stream.Close();
            Console.WriteLine("stream.Close() -> hr=0x" + closeHr.ToString("X8"));

            bool signaled = done.WaitOne(TimeSpan.FromSeconds(180));
            int statusHr = job.GetJobStatus(out XpsJobStatus status);
            Console.WriteLine("status: signaled=" + signaled + ", GetJobStatus hr=0x" + statusHr.ToString("X8") + ", jobId=" + status.JobId
                + ", doc=" + status.CurrentDocument + ", page=" + status.CurrentPage + "/" + status.CurrentPageTotal
                + ", completion=" + status.Completion + ", jobStatus=0x" + status.JobStatus.ToString("X8"));

            bool exists = File.Exists(pdfPath);
            long size = exists ? new FileInfo(pdfPath).Length : 0;
            Console.WriteLine("output: " + pdfPath + " exists=" + exists + " size=" + size);

            if (!signaled || statusHr != S_OK)
            {
                return false;
            }
            if (cancel)
            {
                bool ok = status.Completion == XpsJobCancelled && !exists;
                Console.WriteLine("cancel check: " + (ok ? "ok" : "FAIL"));
                return ok;
            }
            bool completed = status.Completion == XpsJobCompleted && status.JobStatus == S_OK && exists && size > 1000
                && status.CurrentDocument == 1 && status.CurrentPageTotal >= 2;
            if (!expectCompleted)
            {
                completed = status.Completion == XpsJobFailed && !exists;
            }
            if (!completed)
            {
                Console.Error.WriteLine("job check FAILED");
            }
            return completed;
        }
        finally
        {
            Marshal.ReleaseComObject(stream);
            Marshal.ReleaseComObject(job);
        }
    }

    private static void CreateSampleXps(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        FixedDocument document = new();
        for (int pageIndex = 0; pageIndex < 2; pageIndex++)
        {
            FixedPage page = new()
            {
                Width = 816,
                Height = 1056,
                Background = Brushes.White
            };
            TextBlock title = new()
            {
                Text = "Ptc.Core PDF patch harness - page " + (pageIndex + 1),
                FontSize = 32,
                FontFamily = new FontFamily("DejaVu Sans"),
                Foreground = Brushes.Black
            };
            FixedPage.SetLeft(title, 72);
            FixedPage.SetTop(title, 72);
            page.Children.Add(title);

            TextBlock line = new()
            {
                Text = "The quick brown fox jumps over the lazy dog. 0123456789",
                FontSize = 18,
                FontFamily = new FontFamily("DejaVu Sans"),
                Foreground = Brushes.DarkSlateBlue
            };
            FixedPage.SetLeft(line, 72);
            FixedPage.SetTop(line, 130);
            page.Children.Add(line);

            Rectangle box = new()
            {
                Width = 340,
                Height = 150,
                Stroke = Brushes.Navy,
                StrokeThickness = 4,
                Fill = pageIndex == 0 ? Brushes.LightSkyBlue : Brushes.Khaki
            };
            FixedPage.SetLeft(box, 72);
            FixedPage.SetTop(box, 200);
            page.Children.Add(box);

            Line diagonal = new()
            {
                X1 = 72,
                Y1 = 420,
                X2 = 620,
                Y2 = 640,
                Stroke = Brushes.DarkRed,
                StrokeThickness = 5
            };
            page.Children.Add(diagonal);

            if (pageIndex == 1)
            {
                Ellipse circle = new()
                {
                    Width = 160,
                    Height = 160,
                    Stroke = Brushes.ForestGreen,
                    StrokeThickness = 6,
                    Fill = Brushes.Beige
                };
                FixedPage.SetLeft(circle, 420);
                FixedPage.SetTop(circle, 200);
                page.Children.Add(circle);
            }

            PageContent content = new();
            ((System.Windows.Markup.IAddChild)content).AddChild(page);
            document.Pages.Add(content);
        }

        using XpsDocument xps = new(path, FileAccess.ReadWrite);
        XpsDocumentWriter writer = XpsDocument.CreateXpsDocumentWriter(xps);
        writer.Write(document);
    }
}
