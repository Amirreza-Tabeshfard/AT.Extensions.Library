using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlVersionExtensions
    {
    public static bool VerifyXmlVersion(this object source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this XDocument source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this XElement source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this XNode source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this XContainer source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this XmlDocument source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this XmlElement source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this XmlNode source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this string source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this StringBuilder source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this char[] source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this byte[] source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this Stream source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this MemoryStream source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this TextReader source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this FileInfo source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this DirectoryInfo source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this Uri source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this HttpResponseMessage source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this HttpContent source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this JsonDocument source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    public static bool VerifyXmlVersion(this IEnumerable<XElement> source)
        {
        return VerifyXmlVersionPrivate(source);
    }

    private static bool VerifyXmlVersionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Declaration is null || document.Declaration.Version is "1.0" or "1.1";

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlVersion was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlVersion is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlVersion.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlVersion.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlVersion.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlVersion completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlVersion.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlVersion could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlVersion could not complete the requested XML operation.", exception);
        }
    }
}