using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlDocumentValidExtensions
    {
    public static bool VerifyXmlDocumentValid(this object source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this XDocument source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this XElement source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this XNode source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this XContainer source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this XmlDocument source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this XmlElement source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this XmlNode source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this string source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this StringBuilder source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this char[] source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this byte[] source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this Stream source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this MemoryStream source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this TextReader source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this FileInfo source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this DirectoryInfo source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this Uri source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this HttpResponseMessage source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this HttpContent source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this JsonDocument source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    public static bool VerifyXmlDocumentValid(this IEnumerable<XElement> source)
        {
        return VerifyXmlDocumentValidPrivate(source);
    }

    private static bool VerifyXmlDocumentValidPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            try { _ = XmlExtensionRuntime.ToDocument(source); return true; }
            catch (Exception ex) when (ex is XmlException or InvalidOperationException or ArgumentException) { return false; }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlDocumentValid was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlDocumentValid is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlDocumentValid.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlDocumentValid.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlDocumentValid.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlDocumentValid completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlDocumentValid.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlDocumentValid could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlDocumentValid could not complete the requested XML operation.", exception);
        }
    }
}