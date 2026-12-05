using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AddElementsExtensions
    {
    public static IEnumerable<XElement> AddElements(this XDocument source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this XElement source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this XNode source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this XContainer source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this XmlDocument source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this XmlElement source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this XmlNode source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this string source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this StringBuilder source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this char[] source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this byte[] source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this Stream source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this MemoryStream source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this TextReader source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this FileInfo source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this Uri source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this HttpResponseMessage source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this HttpContent source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this DirectoryInfo source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this JsonDocument source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    public static IEnumerable<XElement> AddElements(this object source, params XElement[] elements)
        {
        return AddElementsPrivate(source, elements);
    }

    private static IEnumerable<XElement> AddElementsPrivate(object? __xmlSource, params XElement[] elements)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(elements);
            var target = source is XDocument document && document.Root is not null ? document.Root : source;
                foreach (var element in elements)
            if (element is not null) target.Add(new XElement(element));
            return XmlExtensionRuntime.AllElements(source).ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AddElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AddElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AddElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AddElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AddElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AddElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AddElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AddElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AddElements could not complete the requested XML operation.", exception);
        }
    }
}