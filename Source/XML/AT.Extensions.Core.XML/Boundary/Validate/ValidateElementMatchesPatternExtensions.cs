using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementMatchesPatternExtensions
    {
    public static bool ValidateElementMatchesPattern(this XDocument source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this XElement source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this XNode source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this XContainer source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this XmlDocument source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this XmlElement source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this XmlNode source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this string source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this StringBuilder source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this char[] source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this byte[] source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this Stream source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this MemoryStream source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this TextReader source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this FileInfo source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this Uri source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this HttpResponseMessage source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this HttpContent source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this DirectoryInfo source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this JsonDocument source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    public static bool ValidateElementMatchesPattern(this object source, string pattern)
        {
        return ValidateElementMatchesPatternPrivate(source, pattern);
    }

    private static bool ValidateElementMatchesPatternPrivate(object? __xmlSource, string pattern)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return Regex.IsMatch(value, pattern, RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementMatchesPattern was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementMatchesPattern is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementMatchesPattern.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementMatchesPattern.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementMatchesPattern.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementMatchesPattern completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementMatchesPattern.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementMatchesPattern could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementMatchesPattern could not complete the requested XML operation.", exception);
        }
    }
}