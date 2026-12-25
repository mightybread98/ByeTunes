using System;
using System.Diagnostics;
using System.IO;

class ByeTunesBuilder {
    static int Run(string cmd, string args) {
        var psi = new ProcessStartInfo(cmd, args) {
            UseShellExecute = false
        };
        var p = Process.Start(psi);
        p.WaitForExit();
        return p.ExitCode;
    }

    static int Main(string[] args) {
        Console.WriteLine("=== ByeTunes Windows IPA Builder ===");
        Console.WriteLine("Note: iOS apps require macOS/Xcode to compile.");
        Console.WriteLine("This tool triggers the GitHub Actions macOS build and downloads ByeTunes.ipa.\n");

        if (Run("gh", "--version") != 0) {
            Console.WriteLine("ERROR: GitHub CLI (gh) is not installed.");
            Console.WriteLine("Install it from: https://cli.github.com/");
            return 1;
        }

        if (Run("gh", "auth status") != 0) {
            Console.WriteLine("You are not logged into GitHub CLI. Running 'gh auth login'...");
            if (Run("gh", "auth login") != 0) return 1;
        }

        Console.WriteLine("Triggering macOS build workflow...");
        if (Run("gh", "workflow run build.yml") != 0) {
            Console.WriteLine("Failed to trigger workflow. Make sure you pushed this repo to your GitHub.");
            return 1;
        }

        Console.WriteLine("Waiting for build to start...");
        System.Threading.Thread.Sleep(5000);

        Console.WriteLine("Watching build progress...");
        Run("gh", "run watch --exit-status");

        Console.WriteLine("Downloading ByeTunes.ipa...");
        if (Run("gh", "run download --name ByeTunes-iOS15-arm64 --dir .") == 0) {
            Console.WriteLine("\nSUCCESS! ByeTunes.ipa is ready in: " + Directory.GetCurrentDirectory());
            return 0;
        } else {
            Console.WriteLine("\nBuild or download failed. Check 'gh run list' for details.");
            return 1;
        }
    }
}
