using System.Diagnostics;

namespace WindowsUpdate;

internal class Program {
  static void Main(string[] args) {
    Process.Start(new ProcessStartInfo("ms-settings:windowsupdate") {
      UseShellExecute = true
    });
  }
}
