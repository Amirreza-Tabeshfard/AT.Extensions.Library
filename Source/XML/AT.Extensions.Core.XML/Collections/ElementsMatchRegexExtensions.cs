using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsMatchRegexExtensions
    {
    public static IEnumerable<XElement> ElementsMatchRegex(this XDocument source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this XElement source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this XNode source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this XContainer source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this XmlDocument source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this XmlElement source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this XmlNode source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this string source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this StringBuilder source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this char[] source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this byte[] source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this Stream source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this MemoryStream source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this TextReader source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this FileInfo source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this Uri source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this HttpResponseMessage source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this HttpContent source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this DirectoryInfo source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this JsonDocument source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    public static IEnumerable<XElement> ElementsMatchRegex(this object source, string pattern)
        {
        return ElementsMatchRegexPrivate(source, pattern);
    }

    private static IEnumerable<XElement> ElementsMatchRegexPrivate(object? __xmlSource, string pattern)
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
            throw new InvalidOperationException("A required argument for ElementsMatchRegex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsMatchRegex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsMatchRegex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsMatchRegex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsMatchRegex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsMatchRegex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsMatchRegex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsMatchRegex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsMatchRegex could not complete the requested XML operation.", exception);
        }
    }
}