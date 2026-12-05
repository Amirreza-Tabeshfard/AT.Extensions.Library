using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementTextMatchesExtensions
    {
    public static bool VerifyElementTextMatches(this XDocument source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this XElement source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this XNode source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this XContainer source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this XmlDocument source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this XmlElement source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this XmlNode source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this string source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this StringBuilder source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this char[] source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this byte[] source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this Stream source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this MemoryStream source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this TextReader source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this FileInfo source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this Uri source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this HttpResponseMessage source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this HttpContent source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this DirectoryInfo source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this JsonDocument source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    public static bool VerifyElementTextMatches(this object source, string pattern)
        {
        return VerifyElementTextMatchesPrivate(source, pattern);
    }

    private static bool VerifyElementTextMatchesPrivate(object? __xmlSource, string pattern)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Regex.IsMatch(value, pattern, RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementTextMatches was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementTextMatches is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementTextMatches.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementTextMatches.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementTextMatches.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementTextMatches completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementTextMatches.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementTextMatches could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementTextMatches could not complete the requested XML operation.", exception);
        }
    }
}