using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class MatchElementsByPatternExtensions
    {
    public static IEnumerable<XElement> MatchElementsByPattern(this XDocument source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this XElement source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this XNode source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this XContainer source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this XmlDocument source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this XmlElement source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this XmlNode source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this string source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this StringBuilder source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this char[] source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this byte[] source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this Stream source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this MemoryStream source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this TextReader source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this FileInfo source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this Uri source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this HttpResponseMessage source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this HttpContent source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this DirectoryInfo source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this JsonDocument source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    public static IEnumerable<XElement> MatchElementsByPattern(this object source, string pattern)
        {
        return MatchElementsByPatternPrivate(source, pattern);
    }

    private static IEnumerable<XElement> MatchElementsByPatternPrivate(object? __xmlSource, string pattern)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source) .Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return Regex.IsMatch(e.Value, pattern, RegexOptions.CultureInvariant);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for MatchElementsByPattern was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MatchElementsByPattern is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MatchElementsByPattern.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MatchElementsByPattern.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MatchElementsByPattern.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MatchElementsByPattern completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MatchElementsByPattern.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MatchElementsByPattern could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MatchElementsByPattern could not complete the requested XML operation.", exception);
        }
    }
}