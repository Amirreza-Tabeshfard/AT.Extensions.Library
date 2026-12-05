using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeEndsWithExtensions
    {
    public static bool VerifyAttributeEndsWith(this XDocument source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this XElement source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this XNode source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this XContainer source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this XmlDocument source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this XmlElement source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this XmlNode source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this string source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this StringBuilder source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this char[] source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this byte[] source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this Stream source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this MemoryStream source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this TextReader source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this FileInfo source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this Uri source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this HttpResponseMessage source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this HttpContent source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this DirectoryInfo source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this JsonDocument source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    public static bool VerifyAttributeEndsWith(this object source, string attributeName, string expectedValue)
        {
        return VerifyAttributeEndsWithPrivate(source, attributeName, expectedValue);
    }

    private static bool VerifyAttributeEndsWithPrivate(object? __xmlSource, string attributeName, string expectedValue)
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
            return source.Attribute(attributeName) is { } a && a.Value.EndsWith(expectedValue, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeEndsWith was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeEndsWith is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeEndsWith.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeEndsWith.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeEndsWith.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeEndsWith completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeEndsWith.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeEndsWith could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeEndsWith could not complete the requested XML operation.", exception);
        }
    }
}