using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAgainstRegexExtensions
    {
    public static bool ValidateXmlAgainstRegex(this object source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this XDocument source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this XElement source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this XNode source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this XContainer source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this XmlDocument source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this XmlElement source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this XmlNode source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this string source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this StringBuilder source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this char[] source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this byte[] source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this Stream source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this MemoryStream source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this TextReader source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this FileInfo source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this DirectoryInfo source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this Uri source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this HttpResponseMessage source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this HttpContent source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this JsonDocument source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    public static bool ValidateXmlAgainstRegex(this IEnumerable<XElement> source, string pattern)
        {
        return ValidateXmlAgainstRegexPrivate(source, pattern);
    }

    private static bool ValidateXmlAgainstRegexPrivate(object? __xmlSource, string pattern)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Regex.IsMatch(XmlExtensionRuntime.ToXmlString(source), pattern, RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAgainstRegex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAgainstRegex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAgainstRegex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAgainstRegex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAgainstRegex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAgainstRegex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAgainstRegex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAgainstRegex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAgainstRegex could not complete the requested XML operation.", exception);
        }
    }
}