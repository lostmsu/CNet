# CNet — C23 to .NET compiler (experimental)

CNet is an experimental, managed-only C23→.NET toolchain. It aims to:

- Parse C23 and compile to IL that targets .NET Standard 2.0 for libraries and .NET apps for executables
- Ship an embeddable, pure C# standard C library (libc), with per-header namespaces and C names
- Use ECMA-335 varargs and unsafe IL to avoid native dependencies
- Treat NuGet packages as object files for composition and distribution

Status: early scaffolding with a growing libc and testbed lowering utilities.

## Projects

- `src/CNet.Compiler` — CLI driver `cnet` (net10.0)
- `src/CNet.Frontend` — frontend utilities: multi-versioning, dynamic intrinsics, lowering scaffolds (netstandard2.0)
- `src/CNet.Backend.Emit` — backend scaffolds (e.g., vararg method declarations) (netstandard2.0)
- `src/CNet.LibC` — managed libc, per-header namespaces, C symbol names via attributes (netstandard2.0)
- `src/CNet.Runtime` — runtime helpers (pointer-size, truncation, etc.) (netstandard2.0)
- `tests/CNet.LibC.Tests` — xUnit tests; 100% line/branch coverage enforced

## Build & Test

- .NET SDK 10.0+ required
- Build everything: `dotnet build`
- Run tests: `dotnet test` (fails if coverage < 100%)

## CLI (stubbed)

`cnet` accepts clang-like flags. Implemented subset:

- `-c` — compile only; emits an object `.nupkg` (NuGet package)
- `-o <file>` — output path
- `-l Name@Version` — add object dependency (strict `@Version`)
- `-I`, `-D`, `-U`, `-L`, `--std=c23` — parsed; behavior to be wired

Example (object mode):

```
# Produces testobj.nupkg with a dependency on Newtonsoft.Json 13.0.3
cnet -c -l Newtonsoft.Json@13.0.3 hello.c -o testobj.nupkg
```

Object packages contain:

- A minimal `.nuspec` with dependency group for `netstandard2.0`
- `lib/netstandard2.0/_._` sentinel; compiled artifacts to be added in later stages

## Libc layout

- Per-header namespaces, e.g.:
  - `CNet.LibC.String.Lib` — `memcpy`, `memmove`, `strlen`, ...
  - `CNet.LibC.CType.Lib` — `isalpha`, `isdigit`, ...
  - `CNet.LibC.StdLib.Lib` — `strtol`, `rand`, ...
  - `CNet.LibC.Math.Lib` — `fabs`, `sqrt`, `hypot`, `frexp`, ...
  - `CNet.LibC.Errno.Lib` — thread-static `errno`
- C symbol metadata via `[CExport("name", header: "header.h")]`

## Design notes

- CNet ABI (v1):
  - Integer widths: `char=8 (signed)`, `short=16`, `int=32`, `long=64`, `long long=64`, `wchar_t=32`
  - Pointer-sized types: `size_t`/`ptrdiff_t` → `UIntPtr`/`IntPtr` (native int IL) so AnyCPU binaries run correctly
- Dynamic intrinsics: `__CNET_PTR_WIDTH__`, `SIZE_MAX`, etc., lower to runtime expressions (`CNet.Runtime.Target`)
- Simple multi-versioning: identical function signatures may have multiple runtime-conditional bodies; a dispatcher selects at runtime. Mismatched signatures/globals/types under dynamic conditionals are rejected.
- Varargs: ECMA-335 varargs are used; backend will implement consumption under our ABI rules.

## License

Apache License 2.0. See `LICENSE`.

## Contributing

- Keep changes small and well-tested; tests enforce 100% line and branch coverage.
- Prefer managed-only implementations; avoid native dependencies.
- Discuss larger design changes (ABI, object packaging, CLI UX) before implementation.
