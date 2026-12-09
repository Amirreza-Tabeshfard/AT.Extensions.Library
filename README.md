# AT.Extensions.Library

![.NET](https://img.shields.io/badge/.NET-C%23%20libraries-512BD4?logo=dotnet&logoColor=white)
![Language](https://img.shields.io/badge/language-C%23-239120?logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-blue.svg)

**AT.Extensions.Library** is a repository for a growing set of focused, reusable .NET extension libraries. Its long-term direction is to organize functionality by technical domain and keep each domain in an independent project and package, rather than combining unrelated utilities and dependencies into one general-purpose package.

This repository is being developed incrementally. **The XML component is the first implemented component**; the other areas listed in the roadmap are planned and are not represented as available functionality yet.

## Project principles

The repository follows a few practical principles:

- **Focused components:** each library concentrates on one technical area and exposes APIs relevant to that area.
- **Clear dependency boundaries:** a consumer should be able to adopt a component without taking a dependency on unrelated components from this repository.
- **Discoverable APIs:** namespaces and operations are grouped by responsibility so developers can locate related extension methods without relying on a flat collection of unrelated helpers.
- **Tested workflows:** tests focus on representative features, XML structures, and meaningful usage scenarios. They are not intended to imply that every overload has an individual test.
- **Component-level documentation:** detailed API organization and usage guidance belong with the component they describe. This root README stays at repository level and links to the relevant documentation.

## Current implementation

| Component | Status | Project | Documentation |
|---|---|---|---|
| `AT.Extensions.XML` | Implemented | [`Source/XML/AT.Extensions.XML`](Source/XML/AT.Extensions.XML/) | [XML component guide](Source/XML/Assets/AT.Extensions.XML.md) |

### AT.Extensions.XML

`AT.Extensions.XML` is a focused library of C# extension methods for common and advanced XML-processing workflows. Its functional areas include:

- Building, loading, parsing, validating, verifying, and merging XML.
- Compressing, decompressing, encrypting, and decrypting XML-related content.
- Querying, filtering, comparing, and extracting XML elements, attributes, values, and structures.
- Creating, appending, modifying, deleting, and converting XML content.

The XML component has its own project, dependency declarations, and xUnit test project. The full namespace catalogue, operation categories, counts, quick-start example, and XML-specific details are maintained in the dedicated guide:

**[Read the AT.Extensions.XML documentation](Source/XML/Assets/AT.Extensions.XML.md)**

### Direct dependencies of the current XML component

The current `AT.Extensions.XML.csproj` declares these direct package references:

| Package | Version |
|---|---:|
| `MongoDB.Bson` | `3.14.1` |
| `Newtonsoft.Json` | `13.0.4` |
| `Snappier` | `1.3.3` |
| `ZstdSharp.Port` | `0.9.1` |

This list describes direct references in the project file. Those packages may themselves introduce transitive dependencies. The project file is the source of truth when package versions change: [AT.Extensions.XML.csproj](Source/XML/AT.Extensions.XML/AT.Extensions.XML.csproj).

## Repository structure

```text
AT.Extensions.Library/
├── LICENSE.txt
├── README.md
├── SECURITY.md
└── Source/
    ├── AT.Extensions.Library.sln
    └── XML/
        ├── AT.Extensions.XML/
        │   └── AT.Extensions.XML.csproj
        ├── AT.Extensions.XML.XUnit/
        │   └── AT.Extensions.XML.XUnit.csproj
        └── Assets/
            ├── AT.Extensions.XML.md
            └── Logo.jpg
```

The xUnit project contains concise XML sample files and scenario-oriented tests for XML features and an order-management workflow. The tests are intended to exercise useful combinations of the library's APIs rather than create a separate test for every method overload.

## Framework targets

The current XML library project declares the following target frameworks: `net7.0`, `net8.0`, `net9.0`, `net10.0`, and `net11.0`. The xUnit test project targets `net10.0`.

A declared target framework indicates the project's build target; it does **not** extend Microsoft's support lifecycle for that .NET runtime. For the distinction between project targets and currently supported runtime versions, see the [Security Policy](SECURITY.md).

## Build and test

Run these commands from the repository root:

```bash
dotnet restore Source/AT.Extensions.Library.sln
dotnet build Source/AT.Extensions.Library.sln --configuration Release
dotnet test Source/AT.Extensions.Library.sln --configuration Release
```

The test project targets .NET 10. Make sure a compatible .NET SDK and the reference packs required by the library's declared target frameworks are available in your build environment.

## Roadmap

The repository is intended to grow through additional domain-specific components. The following are planned areas, not currently implemented or released components:

| Planned component | Intended area | Status |
|---|---|---|
| `AT.Extensions.JSON` | JSON creation, parsing, querying, validation, transformation, and related operations | Planned |
| `AT.Extensions.DateTime` | Date/time operations, calculations, conversions, and formatting helpers | Planned |
| `AT.Extensions.String` | String processing, validation, transformation, and utility operations | Planned |
| `AT.Extensions.Authentication` | Authentication-related helpers and integrations; exact scope will be defined during design | Planned |

These names are working names for the intended components. Their final APIs, package boundaries, dependencies, and release plans may change as each component is designed. No release dates are promised. Each future component will be documented and tested within its own scope before being presented as available.

## Contributing

Bug reports, focused feature proposals, documentation improvements, and pull requests are welcome. When proposing a new component, explain the problem it solves, why it belongs in a separate domain-specific project, and which dependencies it requires.

Please do not report potential security vulnerabilities in public issues. Follow the private reporting instructions in [SECURITY.md](SECURITY.md).

## License

The repository's own source code is distributed under the [MIT License](LICENSE.txt). Third-party packages retain their respective licenses and notices.
