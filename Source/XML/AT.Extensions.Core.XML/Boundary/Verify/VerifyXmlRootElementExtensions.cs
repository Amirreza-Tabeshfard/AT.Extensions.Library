using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlRootElementExtensions
    {
    public static bool VerifyXmlRootElement(this XDocument source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this XElement source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this XNode source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this XContainer source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this XmlDocument source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this XmlElement source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this XmlNode source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this string source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this StringBuilder source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this char[] source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this byte[] source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this Stream source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this MemoryStream source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this TextReader source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this FileInfo source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this Uri source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this HttpResponseMessage source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this HttpContent source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this DirectoryInfo source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this JsonDocument source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    public static bool VerifyXmlRootElement(this object source)
        {
        return VerifyXmlRootElementPrivate(source);
    }

    private static bool VerifyXmlRootElementPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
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
            throw new InvalidOperationException("A required argument for VerifyXmlRootElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlRootElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlRootElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlRootElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlRootElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlRootElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlRootElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlRootElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlRootElement could not complete the requested XML operation.", exception);
        }
    }
}