using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FindElementByIdExtensions
    {
    public static XElement? FindElementById(this XDocument source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this XElement source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this XNode source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this XContainer source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this XmlDocument source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this XmlElement source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this XmlNode source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this string source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this StringBuilder source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this char[] source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this byte[] source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this Stream source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this MemoryStream source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this TextReader source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this FileInfo source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this Uri source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this HttpResponseMessage source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this HttpContent source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this DirectoryInfo source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this JsonDocument source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    public static XElement? FindElementById(this object source, string id)
        {
        return FindElementByIdPrivate(source, id);
    }

    private static XElement? FindElementByIdPrivate(object? __xmlSource, string id)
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
            throw new InvalidOperationException("A required argument for FindElementById was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FindElementById is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FindElementById.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FindElementById.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FindElementById.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FindElementById completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FindElementById.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FindElementById could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FindElementById could not complete the requested XML operation.", exception);
        }
    }
}