using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlHasValidVersionExtensions
    {
    public static bool VerifyXmlHasValidVersion(this object source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this XDocument source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this XElement source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this XNode source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this XContainer source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this XmlDocument source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this XmlElement source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this XmlNode source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this string source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this StringBuilder source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this char[] source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this byte[] source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this Stream source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this MemoryStream source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this TextReader source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this FileInfo source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this DirectoryInfo source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this Uri source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this HttpResponseMessage source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this HttpContent source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this JsonDocument source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    public static bool VerifyXmlHasValidVersion(this IEnumerable<XElement> source)
        {
        return VerifyXmlHasValidVersionPrivate(source);
    }

    private static bool VerifyXmlHasValidVersionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for VerifyXmlHasValidVersion was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlHasValidVersion is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlHasValidVersion.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlHasValidVersion.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlHasValidVersion.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlHasValidVersion completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlHasValidVersion.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlHasValidVersion could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlHasValidVersion could not complete the requested XML operation.", exception);
        }
    }
}