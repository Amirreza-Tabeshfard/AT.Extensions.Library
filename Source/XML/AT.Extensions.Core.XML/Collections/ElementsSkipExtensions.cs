using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSkipExtensions
    {
    public static IEnumerable<XElement> ElementsSkip(this XDocument source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this XElement source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this XNode source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this XContainer source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this XmlDocument source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this XmlElement source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this XmlNode source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this string source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this StringBuilder source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this char[] source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this byte[] source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this Stream source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this MemoryStream source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this TextReader source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this FileInfo source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this Uri source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this HttpResponseMessage source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this HttpContent source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this DirectoryInfo source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this JsonDocument source)
        {
        return ElementsSkipPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkip(this object source)
        {
        return ElementsSkipPrivate(source);
    }

    private static IEnumerable<XElement> ElementsSkipPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsSkip was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSkip is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSkip.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSkip.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSkip.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSkip completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSkip.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSkip could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSkip could not complete the requested XML operation.", exception);
        }
    }
}