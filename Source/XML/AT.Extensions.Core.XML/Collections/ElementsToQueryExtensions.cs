using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToQueryExtensions
    {
    public static IQueryable<XElement> ElementsToQuery(this XDocument source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this XElement source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this XNode source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this XContainer source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this XmlDocument source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this XmlElement source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this XmlNode source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this string source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this StringBuilder source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this char[] source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this byte[] source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this Stream source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this MemoryStream source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this TextReader source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this FileInfo source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this Uri source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this HttpResponseMessage source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this HttpContent source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this DirectoryInfo source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this JsonDocument source)
        {
        return ElementsToQueryPrivate(source);
    }

    public static IQueryable<XElement> ElementsToQuery(this object source)
        {
        return ElementsToQueryPrivate(source);
    }

    private static IQueryable<XElement> ElementsToQueryPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).AsQueryable();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsToQuery was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToQuery is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToQuery.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToQuery.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToQuery.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToQuery completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToQuery.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToQuery could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToQuery could not complete the requested XML operation.", exception);
        }
    }
}