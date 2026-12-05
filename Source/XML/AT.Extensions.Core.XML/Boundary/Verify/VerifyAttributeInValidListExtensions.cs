using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeInValidListExtensions
    {
    public static bool VerifyAttributeInValidList(this XDocument source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this XElement source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this XNode source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this XContainer source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this XmlDocument source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this XmlElement source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this XmlNode source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this string source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this StringBuilder source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this char[] source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this byte[] source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this Stream source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this MemoryStream source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this TextReader source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this FileInfo source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this Uri source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this HttpResponseMessage source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this HttpContent source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this DirectoryInfo source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this JsonDocument source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    public static bool VerifyAttributeInValidList(this object source, string attributeName, IEnumerable<string> validValues)
        {
        return VerifyAttributeInValidListPrivate(source, attributeName, validValues);
    }

    private static bool VerifyAttributeInValidListPrivate(object? __xmlSource, string attributeName, IEnumerable<string> validValues)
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
            return source.Attribute(attributeName) is { } a && validValues.Contains(a.Value, StringComparer.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeInValidList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeInValidList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeInValidList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeInValidList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeInValidList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeInValidList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeInValidList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeInValidList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeInValidList could not complete the requested XML operation.", exception);
        }
    }
}