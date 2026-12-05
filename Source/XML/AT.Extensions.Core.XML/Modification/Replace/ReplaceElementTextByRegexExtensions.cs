using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceElementTextByRegexExtensions
    {
    public static XDocument ReplaceElementTextByRegex(this XDocument source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this XElement source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this XNode source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this XContainer source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this XmlDocument source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this XmlElement source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this XmlNode source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this string source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this StringBuilder source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this char[] source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this byte[] source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this Stream source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this MemoryStream source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this TextReader source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this FileInfo source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this Uri source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this HttpResponseMessage source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this HttpContent source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this DirectoryInfo source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this JsonDocument source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    public static XDocument ReplaceElementTextByRegex(this object source, string pattern, string replacement)
        {
        return ReplaceElementTextByRegexPrivate(source, pattern, replacement);
    }

    private static XDocument ReplaceElementTextByRegexPrivate(object? __xmlSource, string pattern, string replacement)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Value = Regex.Replace(element.Value, pattern, replacement);
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceElementTextByRegex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceElementTextByRegex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceElementTextByRegex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceElementTextByRegex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceElementTextByRegex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceElementTextByRegex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceElementTextByRegex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceElementTextByRegex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceElementTextByRegex could not complete the requested XML operation.", exception);
        }
    }
}