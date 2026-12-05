using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByRegexPatternExtensions
    {
    public static XDocument RemoveElementByRegexPattern(this XDocument source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this XElement source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this XNode source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this XContainer source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this XmlDocument source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this XmlElement source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this XmlNode source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this string source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this StringBuilder source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this char[] source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this byte[] source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this Stream source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this MemoryStream source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this TextReader source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this FileInfo source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this Uri source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this HttpResponseMessage source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this HttpContent source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this DirectoryInfo source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this JsonDocument source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    public static XDocument RemoveElementByRegexPattern(this object source, string pattern)
        {
        return RemoveElementByRegexPatternPrivate(source, pattern);
    }

    private static XDocument RemoveElementByRegexPatternPrivate(object? __xmlSource, string pattern)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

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
            throw new InvalidOperationException("A required argument for RemoveElementByRegexPattern was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByRegexPattern is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByRegexPattern.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByRegexPattern.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByRegexPattern.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByRegexPattern completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByRegexPattern.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByRegexPattern could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByRegexPattern could not complete the requested XML operation.", exception);
        }
    }
}