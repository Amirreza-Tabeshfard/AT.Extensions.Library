using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FindElementsByIdExtensions
    {
    public static XElement? FindElementsById(this XDocument source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this XElement source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this XNode source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this XContainer source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this XmlDocument source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this XmlElement source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this XmlNode source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this string source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this StringBuilder source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this char[] source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this byte[] source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this Stream source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this MemoryStream source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this TextReader source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this FileInfo source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this Uri source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this HttpResponseMessage source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this HttpContent source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this DirectoryInfo source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this JsonDocument source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    public static XElement? FindElementsById(this object source, string id)
        {
        return FindElementsByIdPrivate(source, id);
    }

    private static XElement? FindElementsByIdPrivate(object? __xmlSource, string id)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute("id")?.Value == id;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for FindElementsById was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FindElementsById is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FindElementsById.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FindElementsById.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FindElementsById.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FindElementsById completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FindElementsById.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FindElementsById could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FindElementsById could not complete the requested XML operation.", exception);
        }
    }
}