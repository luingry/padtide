using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using PadTide.Core;
using PadTide.Module;
using SwissTechKnife.Sdk;

namespace PadTide.Tests
{
    /// <summary>What the hosted app looks like to the supervisor: this program, started again with --hosted.</summary>
    internal static class FakeHostedApp
    {
        public const string ExitEventVariable = "PADTIDE_TEST_EXIT_EVENT";

        public static int Run(HostedOptions options)
        {
            var name = Environment.GetEnvironmentVariable(ExitEventVariable);
            File.WriteAllText(Path.Combine(options.DataDirectory, "started"), Process.GetCurrentProcess().Id.ToString());
            if (string.IsNullOrEmpty(name))
            {
                Thread.Sleep(30000); // Deaf to every request.
                return 0;
            }
            using var exit = new EventWaitHandle(false, EventResetMode.ManualReset, name);
            if (exit.WaitOne(30000)) File.WriteAllText(Path.Combine(options.DataDirectory, "clean"), "");
            return 0;
        }
    }

    internal static class HostedAppSupervisorTests
    {
        private sealed class NoLog : IModuleLog
        {
            public void Info(string message) { }
            public void Warn(string message) { }
            public void Error(string message, Exception? exception = null) { }
        }

        public static void Run(Action<bool, string> check)
        {
            AsksTheAppToExit(check);
            EndsAnAppThatDoesNotAnswer(check);
            ClosingTheJobEndsTheApp(check);
        }

        private static void AsksTheAppToExit(Action<bool, string> check) => WithApp(listens: true, (supervisor, folder, app) =>
        {
            supervisor.Stop();
            check(app.WaitForExit(0), "o app sai quando o modulo pede");
            check(File.Exists(Path.Combine(folder, "clean")), "a saida e pelo evento, sem encerramento forcado");
            check(supervisor.State == HostedAppState.Stopped, "estado parado");
        });

        private static void EndsAnAppThatDoesNotAnswer(Action<bool, string> check) => WithApp(listens: false, (supervisor, folder, app) =>
        {
            supervisor.Stop();
            check(app.WaitForExit(0), "encerra o app que nao responde");
        });

        private static void ClosingTheJobEndsTheApp(Action<bool, string> check)
        {
            using var process = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "ping.exe"), "-n 60 127.0.0.1")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
            })!;
            using (var job = new ChildProcessJob())
            {
                job.Add(process);
                check(!process.WaitForExit(200), "o app roda normalmente dentro do job");
            }
            var ended = process.WaitForExit(5000);
            check(ended, "o app nao sobrevive ao job");
            if (!ended) process.Kill();
        }

        private static void WithApp(bool listens, Action<HostedAppSupervisor, string, Process> test)
        {
            // A name of its own, so a PadTide running on this PC is never signalled.
            var instance = "PadTide.Tests." + Guid.NewGuid().ToString("N");
            var folder = Path.Combine(Path.GetTempPath(), "padtide-test-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            Environment.SetEnvironmentVariable(FakeHostedApp.ExitEventVariable, listens ? @"Local\" + instance + ".Hosted.Exit" : null);
            try
            {
                using var supervisor = new HostedAppSupervisor(Assembly.GetExecutingAssembly().Location, folder, new NoLog(), instance);
                supervisor.Start();
                var started = Path.Combine(folder, "started");
                var id = 0;
                if (!SpinWait.SpinUntil(() => TryReadId(started, out id), 10000)) throw new InvalidOperationException("the test app did not start");
                using var app = Process.GetProcessById(id);
                test(supervisor, folder, app);
            }
            finally
            {
                Directory.Delete(folder, true);
            }
        }

        private static bool TryReadId(string path, out int id)
        {
            id = 0;
            try
            {
                return File.Exists(path) && int.TryParse(File.ReadAllText(path), out id);
            }
            catch (IOException)
            {
                return false;
            }
        }
    }
}
