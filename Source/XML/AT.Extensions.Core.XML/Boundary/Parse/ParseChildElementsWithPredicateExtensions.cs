using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseChildElementsWithPredicateExtensions
    {
    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this XDocument source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this XElement source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this XNode source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this XContainer source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this XmlElement source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this XmlNode source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this string source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this char[] source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this byte[] source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this Stream source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this TextReader source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this FileInfo source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this Uri source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this HttpContent source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ParseChildElementsWithPredicate(this object source, Func<XElement, bool> predicate)
        {
        return ParseChildElementsWithPredicatePrivate(source, predicate);
    }

    private static IEnumerable<XElement> ParseChildElementsWithPredicatePrivate(object? __xmlSource, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            return source.Elements().Where(predicate);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseChildElementsWithPredicate was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseChildElementsWithPredicate is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseChildElementsWithPredicate.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseChildElementsWithPredicate.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseChildElementsWithPredicate.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseChildElementsWithPredicate completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseChildElementsWithPredicate.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseChildElementsWithPredicate could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseChildElementsWithPredicate could not complete the requested XML operation.", exception);
        }
    }
}