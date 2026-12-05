using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementIfMatchedWithRegexExtensions
    {
    public static XDocument RemoveElementIfMatchedWithRegex(this XDocument source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this XElement source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this XNode source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this XContainer source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this XmlDocument source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this XmlElement source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this XmlNode source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this string source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this StringBuilder source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this char[] source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this byte[] source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this Stream source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this MemoryStream source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this TextReader source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this FileInfo source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this Uri source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this HttpResponseMessage source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this HttpContent source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this DirectoryInfo source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this JsonDocument source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    public static XDocument RemoveElementIfMatchedWithRegex(this object source, string pattern)
        {
        return RemoveElementIfMatchedWithRegexPrivate(source, pattern);
    }

    private static XDocument RemoveElementIfMatchedWithRegexPrivate(object? __xmlSource, string pattern)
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
            throw new InvalidOperationException("A required argument for RemoveElementIfMatchedWithRegex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementIfMatchedWithRegex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementIfMatchedWithRegex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementIfMatchedWithRegex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementIfMatchedWithRegex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementIfMatchedWithRegex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementIfMatchedWithRegex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementIfMatchedWithRegex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementIfMatchedWithRegex could not complete the requested XML operation.", exception);
        }
    }
}