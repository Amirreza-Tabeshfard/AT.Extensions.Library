using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveAttributeByRegexExtensions
    {
    public static XDocument RemoveAttributeByRegex(this XDocument source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this XElement source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this XNode source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this XContainer source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this XmlDocument source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this XmlElement source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this XmlNode source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this string source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this StringBuilder source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this char[] source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this byte[] source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this Stream source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this MemoryStream source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this TextReader source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this FileInfo source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this Uri source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this HttpResponseMessage source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this HttpContent source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this DirectoryInfo source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this JsonDocument source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    public static XDocument RemoveAttributeByRegex(this object source, string attributeName, string pattern)
        {
        return RemoveAttributeByRegexPrivate(source, attributeName, pattern);
    }

    private static XDocument RemoveAttributeByRegexPrivate(object? __xmlSource, string attributeName, string pattern)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var attribute in source.Descendants().Attributes(attributeName).Where(__LocalFunction0).ToList()) attribute.Remove();
            return source;

            Boolean __LocalFunction0(XAttribute a)
                {
            return Regex.IsMatch(a.Value, pattern, RegexOptions.CultureInvariant);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveAttributeByRegex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAttributeByRegex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAttributeByRegex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAttributeByRegex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAttributeByRegex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAttributeByRegex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAttributeByRegex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAttributeByRegex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAttributeByRegex could not complete the requested XML operation.", exception);
        }
    }
}