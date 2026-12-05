using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeNotNullExtensions
    {
    public static bool VerifyAttributeNotNull(this XDocument source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this XElement source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this XNode source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this XContainer source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this XmlDocument source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this XmlElement source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this XmlNode source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this string source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this StringBuilder source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this char[] source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this byte[] source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this Stream source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this MemoryStream source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this TextReader source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this FileInfo source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this Uri source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this HttpResponseMessage source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this HttpContent source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this DirectoryInfo source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this JsonDocument source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    public static bool VerifyAttributeNotNull(this object source, string attributeName)
        {
        return VerifyAttributeNotNullPrivate(source, attributeName);
    }

    private static bool VerifyAttributeNotNullPrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            var value = source.Value;
            return source.Attribute(attributeName) is { } a;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeNotNull was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeNotNull is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeNotNull.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeNotNull.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeNotNull.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeNotNull completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeNotNull.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeNotNull could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeNotNull could not complete the requested XML operation.", exception);
        }
    }
}