using System.IO.Compression;

if (args.Length == 0 || HasFlag(args, "-h") || HasFlag(args, "--help"))
{
    PrintHelp();
    return 0;
}

// Very early stub: accept clang-like switches and no-op most.
var inputs = new List<string>();
string? output = null;
bool preprocessOnly = false; // -E
bool compileOnly = false; // -c
bool assembleOnly = false; // -S
var includeDirs = new List<string>(); // -I
var defines = new List<string>(); // -D name[=value]
var undefines = new List<string>(); // -U name
var libs = new List<string>(); // -l Name@Version
var libDirs = new List<string>(); // -L nuget source
string std = "c23"; // --std=

for (int i = 0; i < args.Length; i++)
{
    var a = args[i];
    switch (a)
    {
        case "-o":
            output = Next(args, ref i);
            break;
        case "-E": preprocessOnly = true; break;
        case "-c": compileOnly = true; break;
        case "-S": assembleOnly = true; break;
        case var s when s.StartsWith("-I"): includeDirs.Add(ValueAfterFlag(args, ref i, "-I")); break;
        case var s when s.StartsWith("-D"): defines.Add(ValueAfterFlag(args, ref i, "-D")); break;
        case var s when s.StartsWith("-U"): undefines.Add(ValueAfterFlag(args, ref i, "-U")); break;
        case var s when s == "--std" || s.StartsWith("--std="):
            std = a.Contains('=') ? a[(a.IndexOf('=') + 1)..] : Next(args, ref i);
            break;
        case var s when s == "-l" || s.StartsWith("-l"):
            libs.Add(ValueAfterFlag(args, ref i, "-l"));
            break;
        case var s when s == "-L" || s.StartsWith("-L"):
            libDirs.Add(ValueAfterFlag(args, ref i, "-L"));
            break;
        default:
            if (!a.StartsWith('-')) inputs.Add(a);
            break;
    }
}

if (inputs.Count == 0)
{
    Console.Error.WriteLine("cnet: error: no input files");
    return 1;
}

// Touch variables to avoid unused diagnostics while stubbing.
_ = preprocessOnly; _ = compileOnly; _ = assembleOnly;
_ = includeDirs; _ = defines; _ = undefines; _ = libs; _ = libDirs; _ = std; _ = output;

// TODO: Wire to Frontend/Backend and produce .dll/.exe targeting netstandard2.0 (libraries)
// and net10.0 or net48 (executables) based on flags/inputs.
if (compileOnly)
{
    try
    {
        var outPath = output ?? Path.ChangeExtension(Path.GetFileName(inputs[0]), ".nupkg");
        PackObject(outPath, libs);
        Console.WriteLine($"cnet: wrote object package '{outPath}'");
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"cnet: error: failed to write object package: {ex.Message}");
        return 2;
    }
    return 0;
}

Console.WriteLine("cnet: stub compiler; parsed {0} input(s).", inputs.Count);
return 0;

static bool HasFlag(string[] args, string flag)
{
    foreach (var a in args) if (a == flag) return true;
    return false;
}

static string Next(string[] args, ref int i)
{
    if (i + 1 >= args.Length) throw new ArgumentException($"Missing value after {args[i]}");
    return args[++i];
}

static string ValueAfterFlag(string[] args, ref int i, string flag)
{
    var a = args[i];
    if (a.Length > flag.Length)
        return a[flag.Length..];
    return Next(args, ref i);
}

static void PrintHelp()
{
    Console.WriteLine("cnet - C23 to .NET compiler (clang-like)");
    Console.WriteLine("Usage: cnet [options] file...\n");
    Console.WriteLine("Options:");
    Console.WriteLine("  -o <file>          Write output file");
    Console.WriteLine("  -c                 Compile only, output object (.nupkg)");
    Console.WriteLine("  -E                 Preprocess only (stub)");
    Console.WriteLine("  -S                 Emit IL only (stub)");
    Console.WriteLine("  -I<dir>            Add include directory");
    Console.WriteLine("  -Dname[=value]     Define macro");
    Console.WriteLine("  -Uname             Undefine macro");
    Console.WriteLine("  --std=c23          Language standard");
    Console.WriteLine("  -l Name@Version    Link NuGet package as object file");
    Console.WriteLine("  -L <source>        Add NuGet source");
}

static void PackObject(string outFile, List<string> libs)
{
    // Minimal .nupkg: <id>, version, dependency list, and lib/_._ sentinel for netstandard2.0
    var id = Path.GetFileNameWithoutExtension(outFile);
    if (string.IsNullOrWhiteSpace(id)) id = "cnetobj";
    const string version = "0.0.0-local";

    var temp = Path.Combine(Path.GetTempPath(), "cnet-pack-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(temp);
    try
    {
        var nuspecPath = Path.Combine(temp, $"{id}.nuspec");
        var libDir = Path.Combine(temp, "lib", "netstandard2.0");
        Directory.CreateDirectory(libDir);
        // sentinel file
        File.WriteAllText(Path.Combine(libDir, "_._"), string.Empty);

        var depsXml = string.Join("\n", libs.ConvertAll(ParseLibToDependency));
        var nuspec = $"<?xml version=\"1.0\"?>\n" +
                      "<package>\n" +
                      "  <metadata>\n" +
                      $"    <id>{XmlEscape(id)}</id>\n" +
                      $"    <version>{XmlEscape(version)}</version>\n" +
                      "    <authors>cnet</authors>\n" +
                      "    <description>CNet object package</description>\n" +
                      "    <dependencies>\n" +
                      "      <group targetFramework=\".NETStandard2.0\">\n" +
                      depsXml + "\n" +
                      "      </group>\n" +
                      "    </dependencies>\n" +
                      "  </metadata>\n" +
                      "</package>";
        File.WriteAllText(nuspecPath, nuspec);

        if (File.Exists(outFile)) File.Delete(outFile);
        using var zip = System.IO.Compression.ZipFile.Open(outFile, System.IO.Compression.ZipArchiveMode.Create);
        zip.CreateEntryFromFile(nuspecPath, Path.GetFileName(nuspecPath));
        foreach (var f in Directory.EnumerateFiles(libDir))
        {
            var rel = Path.Combine("lib", "netstandard2.0", Path.GetFileName(f));
            zip.CreateEntryFromFile(f, rel);
        }
    }
    finally
    {
        try { Directory.Delete(temp, recursive: true); } catch { /* ignore */ }
    }
}

static string ParseLibToDependency(string lib)
{
    // Expect Name@Version strictly.
    var parts = lib.Split('@');
    if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
        throw new ArgumentException($"-l expects Name@Version, got '{lib}'");
    var id = XmlEscape(parts[0]);
    var ver = XmlEscape(parts[1]);
    return $"        <dependency id=\"{id}\" version=\"{ver}\" />";
}

static string XmlEscape(string s) => System.Security.SecurityElement.Escape(s) ?? string.Empty;
