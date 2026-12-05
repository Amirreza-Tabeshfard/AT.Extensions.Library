using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsFilterByPredicateExtensions
    {
    public static IEnumerable<XElement> ElementsFilterByPredicate(this XDocument source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this XElement source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this XNode source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this XContainer source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this XmlElement source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this XmlNode source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this string source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this char[] source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this byte[] source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this Stream source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this TextReader source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this FileInfo source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this Uri source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this HttpContent source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<XElement> ElementsFilterByPredicate(this object source, Func<XElement, bool> predicate)
        {
        return ElementsFilterByPredicatePrivate(source, predicate);
    }

    private static IEnumerable<XElement> ElementsFilterByPredicatePrivate(object? __xmlSource, Func<XElement, bool> predicate)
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
            return predicate(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsFilterByPredicate was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsFilterByPredicate is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsFilterByPredicate.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsFilterByPredicate.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsFilterByPredicate.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsFilterByPredicate completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsFilterByPredicate.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsFilterByPredicate could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsFilterByPredicate could not complete the requested XML operation.", exception);
        }
    }
}