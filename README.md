# Cowsay C#

An interactive CLI application that spawns the `cowsay` program as a child process and communicates with it through redirected stdin, stdout, and stderr pipes. All wrapped in an event-driven C# class.

```
 ______________
< Hello SAIB! >
 --------------
        \   ^__^
         \  (oo)\_______
            (__)\       )\/\
                ||----w |
                ||     ||
```

## How It Works

The C# program sits between you and cowsay by redirecting all three standard pipes:

```
Keyboard → C# Program → stdin pipe → cowsay → stdout pipe → C# Program → Terminal
```

Instead of cowsay reading directly from your keyboard and printing directly to the terminal, the `CowsayRunner` class controls the entire flow. Cowsay's stdout and stderr are redirected to the C# program first. The program receives the output, processes it, and then sends it to the terminal.

This was verified by changing the color of the cowsay output inside the C# error handler before printing it. If cowsay was printing directly to the terminal, the color change wouldn't be possible. The fact that it works proves all output passes through the C# program first.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- `cowsay` installed and available on your system's PATH

## Run

```zsh
dotnet run
```

```
=== Cowsay Interactive App ===

Tell me what you want to say: Hello World
 _____________
< Hello World >
 -------------
        \   ^__^
         \  (oo)\_______
            (__)\       )\/\
                ||----w |
                ||     ||

Tell me what you want to say:
```

Press `Ctrl+C` to exit.
