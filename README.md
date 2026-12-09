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
| `AT.Extensions.XML` | Implemented | [`Source/XML/AT.Extensions.XML`](Source/XML/AT.Extensions.XML/) | [XML component guide](Source/Assets/AT.Extensions.XML.md) |

## Contributing

Bug reports, focused feature proposals, documentation improvements, and pull requests are welcome. When proposing a new component, explain the problem it solves, why it belongs in a separate domain-specific project, and which dependencies it requires.

Please do not report potential security vulnerabilities in public issues. Follow the private reporting instructions in [SECURITY.md](SECURITY.md).

## License

The repository's own source code is distributed under the [MIT License](LICENSE.txt). Third-party packages retain their respective licenses and notices.
