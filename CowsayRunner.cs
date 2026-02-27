using System;
using System.Diagnostics;

public class CowsayEventArgs : EventArgs
{
    public string Message { get; }      // Read only

    public CowsayEventArgs(string message)
    {
        Message = message;
    }
}

public class CowsayRunner
{
    private readonly string _cowsayPath;

    public ConsoleColor? OutputColor { get; set; } = null;

    public event EventHandler<CowsayEventArgs>? OnResponse;
    public event EventHandler<CowsayEventArgs>? OnError;
    public event EventHandler? OnExit;

    public CowsayRunner(string cowsayPath = "cowsay")
    {
        _cowsayPath = cowsayPath;
    }

    private void HandleOutput(object sender, DataReceivedEventArgs e)
    {
        if (e.Data != null)
        {
            if (OutputColor.HasValue)
                Console.ForegroundColor = OutputColor.Value;

            OnResponse?.Invoke(this, new CowsayEventArgs(e.Data));

            if (OutputColor.HasValue)
                Console.ResetColor();
        }
    }

    private void HandleErrors(object sender, DataReceivedEventArgs e)
    {
        if (e.Data != null)
            OnError?.Invoke(this, new CowsayEventArgs (e.Data));
    }

    public void Speak(string message)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = _cowsayPath,             // Looks for cowsay on PATH
            RedirectStandardInput = true,       // Tells OS that dont connect this process's stdin to the keyboard, create a pipe that this program can write to
            RedirectStandardOutput = true,      // Instead of redirecting directly to terminal, pass it by the C# program first
            RedirectStandardError = true,       // Similar to stdout
            UseShellExecute = false,            // We can't redirect streams with this being true. We dont want the kernel to start shell which then starts cowsay, we just want it to start cowsay and give the output to us
        };

        try
        {
            using var process = new Process { StartInfo = startInfo };      // Using keyword enables dispose when we go out of scope

            process.OutputDataReceived += HandleOutput;         // Queue Handle Output to be ran when data is recieved
            process.ErrorDataReceived += HandleErrors;

            process.Start();        // Where cowsay is executed, as a child of the C# process

            // Tells .NET to listen if cowsay outputs anything via stdout or stderr
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            // Write the user's message to cowsay's stdin
            process.StandardInput.WriteLine(message);
            process.StandardInput.Close();          // Need to manually close since 

            // Wait for the process to finish aka for stdout to finish printing
            process.WaitForExit();

            // Fire the exit event
            OnExit?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            OnError?.Invoke(this, new CowsayEventArgs($"Failed to spawn cowsay: {ex.Message}"));
        }
    }

    public void Start()
    {
        string[] snarky = {
            "'Why you no say anything'",
            "'Thats not....'",
            "'Hey say something!'",
            "The cow stares blankly"
        };

        Random rng = new Random();

        Console.WriteLine("=== Cowsay App ===");
        while (true)
        {
            Console.Write("Tell me what you want to say: ");
            var input = Console.ReadLine();

            // Checking if the input is Null, Empty, or just White Spaces
            if (string.IsNullOrWhiteSpace(input)) 
            {
                int index = rng.Next(snarky.Length);
                Console.WriteLine(snarky[index]);
                continue;
            }

            Speak(input);
            Console.WriteLine(); 
        }
    }
}

class Program
{
    static void Main(string[] args)
    {  
        // Cowsay is added to PATH so we can just directly put cowsay as an input
        var runner = new CowsayRunner("cowsay") { OutputColor = ConsoleColor.Cyan };       // I set the output color to cyan, just to prove that cowsay is passing the output to the C# program via stdout and not just displaying it directly to terminal

        // Subscribe to events
        runner.OnResponse += (sender, e) =>
        {
            Console.WriteLine(e.Message);
        };

        runner.OnError += (sender, e) =>
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine($"[ERROR] {e.Message}");
            Console.ResetColor();
        };

        runner.Start();
    }
}

