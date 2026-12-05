using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidXmlNodeExtensions
    {
    public static bool VerifyValidXmlNode(this object source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this XDocument source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this XElement source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this XNode source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this XContainer source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this XmlDocument source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this XmlElement source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this XmlNode source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this string source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this StringBuilder source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this char[] source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this byte[] source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this Stream source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this MemoryStream source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this TextReader source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this FileInfo source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this DirectoryInfo source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this Uri source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this HttpResponseMessage source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this HttpContent source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this JsonDocument source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    public static bool VerifyValidXmlNode(this IEnumerable<XElement> source)
        {
        return VerifyValidXmlNodePrivate(source);
    }

    private static bool VerifyValidXmlNodePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for VerifyValidXmlNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidXmlNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidXmlNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidXmlNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidXmlNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidXmlNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidXmlNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidXmlNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidXmlNode could not complete the requested XML operation.", exception);
        }
    }
}