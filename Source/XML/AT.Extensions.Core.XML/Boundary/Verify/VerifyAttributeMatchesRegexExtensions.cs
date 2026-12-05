using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyAttributeMatchesRegexExtensions
    {
    public static bool VerifyAttributeMatchesRegex(this XDocument source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this XElement source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this XNode source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this XContainer source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this XmlDocument source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this XmlElement source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this XmlNode source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this string source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this StringBuilder source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this char[] source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this byte[] source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this Stream source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this MemoryStream source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this TextReader source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this FileInfo source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this Uri source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this HttpResponseMessage source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this HttpContent source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this DirectoryInfo source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this JsonDocument source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    public static bool VerifyAttributeMatchesRegex(this object source, string attributeName, string pattern)
        {
        return VerifyAttributeMatchesRegexPrivate(source, attributeName, pattern);
    }

    private static bool VerifyAttributeMatchesRegexPrivate(object? __xmlSource, string attributeName, string pattern)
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
            return source.Attribute(attributeName) is { } a && Regex.IsMatch(a.Value, pattern, RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyAttributeMatchesRegex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyAttributeMatchesRegex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyAttributeMatchesRegex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyAttributeMatchesRegex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyAttributeMatchesRegex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyAttributeMatchesRegex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyAttributeMatchesRegex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyAttributeMatchesRegex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyAttributeMatchesRegex could not complete the requested XML operation.", exception);
        }
    }
}