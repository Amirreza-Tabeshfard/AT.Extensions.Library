using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidXmlExtensions
    {
    public static bool VerifyValidXml(this object source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this XDocument source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this XElement source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this XNode source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this XContainer source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this XmlDocument source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this XmlElement source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this XmlNode source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this string source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this StringBuilder source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this char[] source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this byte[] source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this Stream source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this MemoryStream source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this TextReader source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this FileInfo source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this DirectoryInfo source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this Uri source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this HttpResponseMessage source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this HttpContent source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this JsonDocument source)
        {
        return VerifyValidXmlPrivate(source);
    }

    public static bool VerifyValidXml(this IEnumerable<XElement> source)
        {
        return VerifyValidXmlPrivate(source);
    }

    private static bool VerifyValidXmlPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for VerifyValidXml was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidXml is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidXml.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidXml.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidXml.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidXml completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidXml.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidXml could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidXml could not complete the requested XML operation.", exception);
        }
    }
}