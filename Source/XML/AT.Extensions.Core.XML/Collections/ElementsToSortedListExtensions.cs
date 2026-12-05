using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToSortedListExtensions
    {
    public static SortedList<string, XElement> ElementsToSortedList(this XDocument source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this XElement source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this XNode source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this XContainer source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this XmlDocument source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this XmlElement source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this XmlNode source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this string source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this StringBuilder source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this char[] source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this byte[] source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this Stream source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this MemoryStream source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this TextReader source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this FileInfo source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this Uri source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this HttpResponseMessage source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this HttpContent source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this DirectoryInfo source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this JsonDocument source)
        {
        return ElementsToSortedListPrivate(source);
    }

    public static SortedList<string, XElement> ElementsToSortedList(this object source)
        {
        return ElementsToSortedListPrivate(source);
    }

    private static SortedList<string, XElement> ElementsToSortedListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var result = new SortedList<string, XElement>(StringComparer.OrdinalIgnoreCase);
            foreach (var element in XmlExtensionRuntime.AllElements(source)) if (!result.ContainsKey(element.Name.LocalName)) result.Add(element.Name.LocalName, new XElement(element));
            return result;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsToSortedList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToSortedList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToSortedList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToSortedList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToSortedList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToSortedList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToSortedList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToSortedList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToSortedList could not complete the requested XML operation.", exception);
        }
    }
}