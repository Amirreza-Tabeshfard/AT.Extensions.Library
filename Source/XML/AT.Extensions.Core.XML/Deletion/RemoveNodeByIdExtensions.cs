using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveNodeByIdExtensions
    {
    public static XDocument RemoveNodeById(this XDocument source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this XElement source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this XNode source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this XContainer source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this XmlDocument source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this XmlElement source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this XmlNode source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this string source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this StringBuilder source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this char[] source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this byte[] source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this Stream source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this MemoryStream source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this TextReader source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this FileInfo source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this Uri source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this HttpResponseMessage source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this HttpContent source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this DirectoryInfo source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this JsonDocument source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    public static XDocument RemoveNodeById(this object source, string id)
        {
        return RemoveNodeByIdPrivate(source, id);
    }

    private static XDocument RemoveNodeByIdPrivate(object? __xmlSource, string id)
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
            throw new InvalidOperationException("A required argument for RemoveNodeById was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveNodeById is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveNodeById.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveNodeById.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveNodeById.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveNodeById completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveNodeById.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveNodeById could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveNodeById could not complete the requested XML operation.", exception);
        }
    }
}