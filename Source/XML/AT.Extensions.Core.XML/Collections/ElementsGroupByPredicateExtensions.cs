using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsGroupByPredicateExtensions
    {
    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this XDocument source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this XElement source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this XNode source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this XContainer source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this XmlElement source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this XmlNode source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this string source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this char[] source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this byte[] source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this Stream source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this TextReader source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this FileInfo source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this Uri source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this HttpContent source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicate(this object source, Func<XElement, bool> predicate)
        {
        return ElementsGroupByPredicatePrivate(source, predicate);
    }

    private static IEnumerable<IGrouping<string, XElement>> ElementsGroupByPredicatePrivate(object? __xmlSource, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(predicate);
            return XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0, StringComparer.Ordinal);

            String __LocalFunction0(XElement e)
                {
            return predicate(e) ? "True" : "False";
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsGroupByPredicate was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsGroupByPredicate is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsGroupByPredicate.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsGroupByPredicate.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsGroupByPredicate.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsGroupByPredicate completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsGroupByPredicate.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsGroupByPredicate could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsGroupByPredicate could not complete the requested XML operation.", exception);
        }
    }
}