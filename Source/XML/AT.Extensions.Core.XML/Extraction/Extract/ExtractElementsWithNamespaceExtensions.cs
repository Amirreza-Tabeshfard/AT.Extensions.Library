using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementsWithNamespaceExtensions
    {
    public static IEnumerable<XElement> ExtractElementsWithNamespace(this XDocument source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this XElement source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this XNode source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this XContainer source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this XmlDocument source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this XmlElement source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this XmlNode source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this string source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this StringBuilder source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this char[] source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this byte[] source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this Stream source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this MemoryStream source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this TextReader source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this FileInfo source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this Uri source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this HttpResponseMessage source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this HttpContent source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this DirectoryInfo source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this JsonDocument source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    public static IEnumerable<XElement> ExtractElementsWithNamespace(this object source, XNamespace xmlNamespace)
        {
        return ExtractElementsWithNamespacePrivate(source, xmlNamespace);
    }

    private static IEnumerable<XElement> ExtractElementsWithNamespacePrivate(object? __xmlSource, XNamespace xmlNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.Namespace == xmlNamespace;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementsWithNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementsWithNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementsWithNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementsWithNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementsWithNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementsWithNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementsWithNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementsWithNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementsWithNamespace could not complete the requested XML operation.", exception);
        }
    }
}