using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlStructureExtensions
    {
    public static bool VerifyXmlStructure(this object source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this XDocument source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this XElement source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this XNode source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this XContainer source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this XmlDocument source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this XmlElement source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this XmlNode source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this string source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this StringBuilder source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this char[] source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this byte[] source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this Stream source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this MemoryStream source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this TextReader source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this FileInfo source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this DirectoryInfo source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this Uri source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this HttpResponseMessage source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this HttpContent source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this JsonDocument source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    public static bool VerifyXmlStructure(this IEnumerable<XElement> source, XDocument expectedDocument)
        {
        return VerifyXmlStructurePrivate(source, expectedDocument);
    }

    private static bool VerifyXmlStructurePrivate(object? __xmlSource, XDocument expectedDocument)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Root is not null && expectedDocument.Root is not null && XNode.DeepEquals(new XElement(document.Root), new XElement(expectedDocument.Root));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlStructure was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlStructure is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlStructure.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlStructure.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlStructure.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlStructure completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlStructure.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlStructure could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlStructure could not complete the requested XML operation.", exception);
        }
    }
}