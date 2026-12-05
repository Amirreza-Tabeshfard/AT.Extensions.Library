using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveChildElementByIdExtensions
    {
    public static XDocument RemoveChildElementById(this XDocument source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this XElement source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this XNode source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this XContainer source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this XmlDocument source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this XmlElement source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this XmlNode source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this string source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this StringBuilder source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this char[] source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this byte[] source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this Stream source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this MemoryStream source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this TextReader source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this FileInfo source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this Uri source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this HttpResponseMessage source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this HttpContent source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this DirectoryInfo source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this JsonDocument source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    public static XDocument RemoveChildElementById(this object source, string id)
        {
        return RemoveChildElementByIdPrivate(source, id);
    }

    private static XDocument RemoveChildElementByIdPrivate(object? __xmlSource, string id)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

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
            throw new InvalidOperationException("A required argument for RemoveChildElementById was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveChildElementById is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveChildElementById.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveChildElementById.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveChildElementById.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveChildElementById completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveChildElementById.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveChildElementById could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveChildElementById could not complete the requested XML operation.", exception);
        }
    }
}