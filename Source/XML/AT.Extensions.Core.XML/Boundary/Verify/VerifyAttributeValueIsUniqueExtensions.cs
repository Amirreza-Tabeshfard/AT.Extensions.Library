using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeValueIsUniqueExtensions
    {
    public static bool VerifyAttributeValueIsUnique(this XDocument source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this XElement source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this XNode source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this XContainer source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this XmlDocument source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this XmlElement source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this XmlNode source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this string source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this StringBuilder source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this char[] source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this byte[] source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this Stream source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this MemoryStream source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this TextReader source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this FileInfo source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this Uri source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this HttpResponseMessage source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this HttpContent source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this DirectoryInfo source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this JsonDocument source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    public static bool VerifyAttributeValueIsUnique(this object source, string attributeName)
        {
        return VerifyAttributeValueIsUniquePrivate(source, attributeName);
    }

    private static bool VerifyAttributeValueIsUniquePrivate(object? __xmlSource, string attributeName)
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
            return source.Attribute(attributeName) is { } current && XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).Count(__LocalFunction1) == 1;

            String? __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName)?.Value;
            }
            Boolean __LocalFunction1(String? v)
                {
            return string.Equals(v, current.Value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeValueIsUnique was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeValueIsUnique is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeValueIsUnique.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeValueIsUnique.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeValueIsUnique.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeValueIsUnique completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeValueIsUnique.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeValueIsUnique could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeValueIsUnique could not complete the requested XML operation.", exception);
        }
    }
}