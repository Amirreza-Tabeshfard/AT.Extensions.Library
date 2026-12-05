using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlHasValidNodeTypeExtensions
    {
    public static bool VerifyXmlHasValidNodeType(this object source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this XDocument source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this XElement source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this XNode source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this XContainer source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this XmlDocument source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this XmlElement source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this XmlNode source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this string source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this StringBuilder source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this char[] source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this byte[] source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this Stream source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this MemoryStream source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this TextReader source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this FileInfo source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this DirectoryInfo source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this Uri source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this HttpResponseMessage source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this HttpContent source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this JsonDocument source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    public static bool VerifyXmlHasValidNodeType(this IEnumerable<XElement> source, XmlNodeType expectedNodeType = XmlNodeType.Element)
        {
        return VerifyXmlHasValidNodeTypePrivate(source, expectedNodeType);
    }

    private static bool VerifyXmlHasValidNodeTypePrivate(object? __xmlSource, XmlNodeType expectedNodeType)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return expectedNodeType == XmlNodeType.Element && XmlExtensionRuntime.ToDocument(source).Root is not null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlHasValidNodeType was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlHasValidNodeType is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlHasValidNodeType.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlHasValidNodeType.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlHasValidNodeType.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlHasValidNodeType completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlHasValidNodeType.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlHasValidNodeType could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlHasValidNodeType could not complete the requested XML operation.", exception);
        }
    }
}