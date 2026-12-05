using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlIsWellFormedExtensions
    {
    public static bool VerifyXmlIsWellFormed(this object source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this XDocument source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this XElement source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this XNode source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this XContainer source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this XmlDocument source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this XmlElement source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this XmlNode source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this string source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this StringBuilder source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this char[] source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this byte[] source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this Stream source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this MemoryStream source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this TextReader source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this FileInfo source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this DirectoryInfo source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this Uri source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this HttpResponseMessage source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this HttpContent source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this JsonDocument source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    public static bool VerifyXmlIsWellFormed(this IEnumerable<XElement> source)
        {
        return VerifyXmlIsWellFormedPrivate(source);
    }

    private static bool VerifyXmlIsWellFormedPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Root is not null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlIsWellFormed was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlIsWellFormed is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlIsWellFormed.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlIsWellFormed.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlIsWellFormed.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlIsWellFormed completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlIsWellFormed.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlIsWellFormed could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlIsWellFormed could not complete the requested XML operation.", exception);
        }
    }
}