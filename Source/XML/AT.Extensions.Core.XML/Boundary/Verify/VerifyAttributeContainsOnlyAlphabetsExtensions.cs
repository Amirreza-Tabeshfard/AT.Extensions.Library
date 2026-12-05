using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeContainsOnlyAlphabetsExtensions
    {
    public static bool VerifyAttributeContainsOnlyAlphabets(this XDocument source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this XElement source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this XNode source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this XContainer source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this XmlDocument source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this XmlElement source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this XmlNode source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this string source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this StringBuilder source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this char[] source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this byte[] source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this Stream source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this MemoryStream source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this TextReader source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this FileInfo source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this Uri source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this HttpResponseMessage source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this HttpContent source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this DirectoryInfo source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this JsonDocument source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    public static bool VerifyAttributeContainsOnlyAlphabets(this object source, string attributeName)
        {
        return VerifyAttributeContainsOnlyAlphabetsPrivate(source, attributeName);
    }

    private static bool VerifyAttributeContainsOnlyAlphabetsPrivate(object? __xmlSource, string attributeName)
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
            return source.Attribute(attributeName) is { } a && Regex.IsMatch(a.Value, "^[A-Za-z]+$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeContainsOnlyAlphabets was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeContainsOnlyAlphabets is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeContainsOnlyAlphabets.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeContainsOnlyAlphabets.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeContainsOnlyAlphabets.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeContainsOnlyAlphabets completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeContainsOnlyAlphabets.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeContainsOnlyAlphabets could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeContainsOnlyAlphabets could not complete the requested XML operation.", exception);
        }
    }
}