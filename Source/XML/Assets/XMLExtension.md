# AT.Extensions.Core.XML

![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![XML](https://img.shields.io/badge/XML-structured%20data-0B7285?style=for-the-badge)

`AT.Extensions.Core.XML` is the XML-focused component of **AT.Extensions.Library**. It provides a categorized collection of C# extension methods for building, loading, parsing, compressing, validating, comparing, creating, modifying, extracting, and transforming XML data.

The component follows a namespace-based structure so that related operations remain discoverable and can be imported independently. Its organization separates boundary operations from collection handling, creation, comparison, conversion, extraction, deletion, and modification. The intent is to reduce repetitive XML-processing code while keeping call sites readable and responsibilities grouped by operation.

## Package information

| Property | Value |
|---|---|
| Package | `AT.Extensions.Core.XML` |
| Current package version in the project file | `1.0.0-Preview-01` |
| Target frameworks declared by the project | `.NET 7`, `.NET 8`, `.NET 9`, `.NET 10`, `.NET 11` |
| Language | C# |
| License declared by the project | MIT |
| Package readme | `XMLExtension.md` |

Install the package from a configured NuGet source:

```bash
dotnet add package AT.Extensions.Core.XML --version 1.0.0-Preview-01
```

> The target frameworks above are the frameworks declared in the project file. Availability of a particular SDK/runtime and successful compilation should be checked in the build environment being used.

## Quick start

The XML API is split into namespaces that reflect the operation being performed. For example, the following imports the XML-building and XML-compression extension namespaces:

```csharp
using AT.Extensions.Core.XML.Boundary.BuildXML;
using AT.Extensions.Core.XML.Boundary.Compress;

var document = "<root><item>value</item></root>".BuildXmlFromString();
var normalizedDocument = document.CompressXmlDocument();
```

Import only the namespaces needed by the current source file. Most operations are exposed as extension methods on XML types or on supported source types, so they can be called using instance-method syntax.

## Namespace catalogue

The following table lists the public XML operation namespaces and the number of C# source files currently present in each category. The file count is a structural inventory. The current source inventory contains **2,939 public extension-method declarations**, including overloads; this is a source-level count, not a count of test cases.

| Category | Namespace | C# files |
|---|---|---:|
| Boundary | `AT.Extensions.Core.XML.Boundary.BuildXML` | 28 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Compress` | 38 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Decompress` | 38 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Decrypt` | 43 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Encrypt` | 43 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Load` | 101 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Merge` | 113 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Parse` | 95 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Validate` | 90 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Verify` | 96 |
| Collections | `AT.Extensions.Core.XML.Collections` | 268 |
| Comparison | `AT.Extensions.Core.XML.Comparison.Compare` | 84 |
| Comparison | `AT.Extensions.Core.XML.Comparison.Equal` | 84 |
| Comparison | `AT.Extensions.Core.XML.Comparison.Has` | 84 |
| Comparison | `AT.Extensions.Core.XML.Comparison.Is` | 84 |
| Conversion | `AT.Extensions.Core.XML.Conversion` | 79 |
| Creation | `AT.Extensions.Core.XML.Creation.Append` | 69 |
| Creation | `AT.Extensions.Core.XML.Creation.Create` | 45 |
| Deletion | `AT.Extensions.Core.XML.Deletion` | 93 |
| Extraction | `AT.Extensions.Core.XML.Extraction.Evaluate` | 91 |
| Extraction | `AT.Extensions.Core.XML.Extraction.Execute` | 95 |
| Extraction | `AT.Extensions.Core.XML.Extraction.Extract` | 89 |
| Extraction | `AT.Extensions.Core.XML.Extraction.Get` | 74 |
| Modification | `AT.Extensions.Core.XML.Modification.Rename` | 32 |
| Modification | `AT.Extensions.Core.XML.Modification.Replace` | 74 |
| **Total** | **25 public operation namespaces** | **2,030** |

The `AT.Extensions.Core.XML.Infrastructure` namespace contains two internal shared implementation files. It is an implementation detail and is not part of the public operation catalogue.

## Functional areas

### Boundary

The boundary namespaces handle XML input/output and operations applied at the edges of an XML workflow:

- **BuildXML** builds XML documents from supported values and data sources.
- **Compress** and **Decompress** provide XML compression and decompression operations.
- **Encrypt** and **Decrypt** provide cryptographic operations for XML-related content.
- **Load** loads XML from supported inputs such as files, streams, and text sources.
- **Merge** combines XML documents or structures.
- **Parse** parses XML content and selects XML structures.
- **Validate** performs XML validation operations.
- **Verify** checks XML values, structures, and conditions.

### Collections

`AT.Extensions.Core.XML.Collections` groups operations for querying, filtering, ordering, grouping, projecting, enumerating, and materializing XML elements and collections of elements.

### Comparison

The comparison namespaces divide comparison responsibilities into four related areas:

- **Compare** provides comparison operations over XML content and structures.
- **Equal** checks equality between XML values, nodes, and structures.
- **Has** checks the presence of XML nodes, values, attributes, and related constructs.
- **Is** evaluates whether XML content satisfies a specified condition or classification.

### Conversion

`AT.Extensions.Core.XML.Conversion` contains operations for converting XML content to and from supported collection, object, and data representations.

### Creation

The creation namespaces provide two complementary groups:

- **Append** appends XML elements, attributes, and nodes to existing XML structures.
- **Create** creates XML elements, documents, and structures from supported inputs.

### Deletion

`AT.Extensions.Core.XML.Deletion` groups operations that remove selected XML elements, attributes, nodes, or other XML content.

### Extraction

The extraction namespaces cover reading information and running queries against XML:

- **Evaluate** evaluates XML expressions and conditions.
- **Execute** executes supported XML query or processing operations.
- **Extract** extracts values and structures from XML content.
- **Get** retrieves XML elements, attributes, values, and typed data.

### Modification

The modification namespaces update existing XML content:

- **Rename** changes names or identifiers associated with XML structures.
- **Replace** replaces selected XML values or content.

## Design and usage notes

- Use the namespace that matches the operation rather than importing the entire XML surface indiscriminately.
- XML operations are exposed as extension methods where the receiver type is appropriate; inspect the method signature for the accepted receiver and optional arguments.
- Methods that mutate an XML document or element should be treated as modifying the supplied instance unless their signature and implementation explicitly return a separate copy.
- For operations that return `IEnumerable<T>`, materialize the result when a stable snapshot is required or when the underlying XML may be changed during subsequent processing.
- XML inputs from external sources should be treated as untrusted. Validate data and apply the security requirements of the calling application before processing or persisting it.

## Project structure

```text
Source/
└── XML/
    ├── AT.Extensions.Core.XML/
    │   ├── Boundary/
    │   │   ├── BuildXML/
    │   │   ├── Compress/
    │   │   ├── Decompress/
    │   │   ├── Decrypt/
    │   │   ├── Encrypt/
    │   │   ├── Load/
    │   │   ├── Merge/
    │   │   ├── Parse/
    │   │   ├── Validate/
    │   │   └── Verify/
    │   ├── Collections/
    │   ├── Comparison/
    │   ├── Conversion/
    │   ├── Creation/
    │   ├── Deletion/
    │   ├── Extraction/
    │   ├── Infrastructure/
    │   └── Modification/
    └── Assets/
        └── XMLExtension.md
```

## Build

Build the XML project from the repository root or from the project directory:

```bash
dotnet build Source/XML/AT.Extensions.Core.XML/AT.Extensions.Core.XML.csproj
```

The project file declares target frameworks from .NET 7 through .NET 11. A successful build requires the corresponding SDKs and package dependencies to be available in the build environment.

## Quality and test status

The source archive contains the XML library project and its implementation files. It does not contain a dedicated xUnit test project or test-case inventory for this component. Therefore, no test-case count or claim of completed automated test coverage is stated here. Build and runtime verification should be performed for each target framework before publishing a package to production use.

## Project identity

**AT.Extensions.Core.XML** is the XML-specific module of **AT.Extensions.Library**. The general library repository and other library modules are outside the scope of this document; this file documents only the XML extension component.
