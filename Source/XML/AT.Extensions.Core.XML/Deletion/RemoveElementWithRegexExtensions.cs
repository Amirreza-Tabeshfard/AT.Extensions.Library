using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementWithRegexExtensions
    {
    public static XDocument RemoveElementWithRegex(this XDocument source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this XElement source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this XNode source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this XContainer source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this XmlDocument source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this XmlElement source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this XmlNode source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this string source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this StringBuilder source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this char[] source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this byte[] source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this Stream source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this MemoryStream source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this TextReader source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this FileInfo source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this Uri source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this HttpResponseMessage source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this HttpContent source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this DirectoryInfo source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this JsonDocument source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementWithRegex(this object source, string pattern)
        {
        return RemoveElementWithRegexPrivate(source, pattern);
    }

    private static XDocument RemoveElementWithRegexPrivate(object? __xmlSource, string pattern)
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
            throw new InvalidOperationException("A required argument for RemoveElementWithRegex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementWithRegex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementWithRegex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementWithRegex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementWithRegex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementWithRegex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementWithRegex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementWithRegex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementWithRegex could not complete the requested XML operation.", exception);
        }
    }
}