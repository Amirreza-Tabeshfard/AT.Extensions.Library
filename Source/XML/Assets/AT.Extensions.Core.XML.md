# AT.Extensions.Core.XML

![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![XML](https://img.shields.io/badge/XML-structured%20data-0B7285?style=for-the-badge)

`AT.Extensions.Core.XML` is the XML-focused component of **AT.Extensions.Library**. It provides a categorized collection of C# extension methods for building, loading, parsing, compressing, validating, comparing, creating, modifying, extracting, and transforming XML data.

The component follows a namespace-based structure so that related operations remain discoverable and can be imported independently. Its organization separates boundary operations from collection handling, creation, comparison, conversion, extraction, deletion, and modification. The intent is to reduce repetitive XML-processing code while keeping call sites readable.

## Quick start

The XML API is split into namespaces that reflect the operation being performed. For example, the following imports the XML-building and XML-compression extension namespaces:

```csharp
using AT.Extensions.Core.XML.Boundary.BuildXML;
using AT.Extensions.Core.XML.Boundary.Compress;
using AT.Extensions.Core.XML.Boundary.Decompress;

var document = "<root><item>value</item></root>".BuildXmlFromString();
var compressed = document.CompressXmlUsingSnappy();
var restored = compressed.DecompressXmlUsingSnappy();
```

Import only the namespaces needed by the current source file. Most operations are exposed as extension methods on XML types or on supported source types, so they can be called using instance-method syntax.

## Namespace catalogue

The following table lists the public XML operation namespaces, the number of C# source files in each namespace, and the number of public extension-method declarations. Method counts include overloads.

| Category | Namespace | files | Methods |
|---|---|---:|---:|
| Boundary | `AT.Extensions.Core.XML.Boundary.BuildXML` | 28 | 418 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Compress` | 37 | 542 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Decompress` | 35 | 626 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Decrypt` | 43 | 946 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Encrypt` | 43 | 946 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Load` | 101 | 2,222 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Merge` | 113 | 2,373 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Parse` | 95 | 1,995 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Validate` | 90 | 1,929 |
| Boundary | `AT.Extensions.Core.XML.Boundary.Verify` | 96 | 2,045 |
| Collections | `AT.Extensions.Core.XML.Collections` | 268 | 5,614 |
| Comparison | `AT.Extensions.Core.XML.Comparison.Compare` | 84 | 1,764 |
| Comparison | `AT.Extensions.Core.XML.Comparison.Equal` | 84 | 1,764 |
| Comparison | `AT.Extensions.Core.XML.Comparison.Has` | 84 | 1,764 |
| Comparison | `AT.Extensions.Core.XML.Comparison.Is` | 84 | 1,764 |
| Conversion | `AT.Extensions.Core.XML.Conversion` | 78 | 1,716 |
| Creation | `AT.Extensions.Core.XML.Creation.Append` | 69 | 1,449 |
| Creation | `AT.Extensions.Core.XML.Creation.Create` | 43 | 557 |
| Deletion | `AT.Extensions.Core.XML.Deletion` | 93 | 1,953 |
| Extraction | `AT.Extensions.Core.XML.Extraction.Evaluate` | 91 | 1,911 |
| Extraction | `AT.Extensions.Core.XML.Extraction.Execute` | 95 | 1,995 |
| Extraction | `AT.Extensions.Core.XML.Extraction.Extract` | 89 | 1,869 |
| Extraction | `AT.Extensions.Core.XML.Extraction.Get` | 73 | 1,533 |
| Modification | `AT.Extensions.Core.XML.Modification.Rename` | 21 | 441 |
| Modification | `AT.Extensions.Core.XML.Modification.Replace` | 74 | 1,554 |
| **Total** | **25 public operation namespaces** | **2,011** | **41,690** |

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

## Project structure

```text
Source/
└── XML/
    └── AT.Extensions.Core.XML/
        ├── AT.Extensions.Core.XML.csproj
        ├── Boundary/
        │   ├── BuildXML/
        │   ├── Compress/
        │   ├── Decompress/
        │   ├── Decrypt/
        │   ├── Encrypt/
        │   ├── Load/
        │   ├── Merge/
        │   ├── Parse/
        │   ├── Validate/
        │   └── Verify/
        ├── Collections/
        ├── Comparison/
        │   ├── Compare/
        │   ├── Equal/
        │   ├── Has/
        │   └── Is/
        ├── Conversion/
        ├── Creation/
        │   ├── Append/
        │   └── Create/
        ├── Deletion/
        ├── Extraction/
        │   ├── Evaluate/
        │   ├── Execute/
        │   ├── Extract/
        │   └── Get/
        ├── Infrastructure/
        └── Modification/
            ├── Rename/
            └── Replace/
```
