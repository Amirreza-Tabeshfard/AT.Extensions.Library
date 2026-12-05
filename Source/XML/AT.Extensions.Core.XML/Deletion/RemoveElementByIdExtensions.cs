using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByIdExtensions
    {
    public static XDocument RemoveElementById(this XDocument source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this XElement source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this XNode source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this XContainer source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this XmlDocument source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this XmlElement source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this XmlNode source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this string source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this StringBuilder source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this char[] source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this byte[] source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this Stream source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this MemoryStream source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this TextReader source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this FileInfo source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this Uri source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this HttpResponseMessage source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this HttpContent source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this DirectoryInfo source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this JsonDocument source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    public static XDocument RemoveElementById(this object source, string id)
        {
        return RemoveElementByIdPrivate(source, id);
    }

    private static XDocument RemoveElementByIdPrivate(object? __xmlSource, string id)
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
            throw new InvalidOperationException("A required argument for RemoveElementById was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementById is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementById.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementById.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementById.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementById completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementById.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementById could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementById could not complete the requested XML operation.", exception);
        }
    }
}