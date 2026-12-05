using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveAllChildNodesByNameExtensions
    {
    public static XDocument RemoveAllChildNodesByName(this XDocument source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this XElement source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this XNode source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this XContainer source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this XmlDocument source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this XmlElement source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this XmlNode source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this string source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this StringBuilder source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this char[] source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this byte[] source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this Stream source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this MemoryStream source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this TextReader source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this FileInfo source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this Uri source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this HttpResponseMessage source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this HttpContent source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this DirectoryInfo source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this JsonDocument source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllChildNodesByName(this object source, string elementName)
        {
        return RemoveAllChildNodesByNamePrivate(source, elementName);
    }

    private static XDocument RemoveAllChildNodesByNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().SelectMany(__LocalFunction0).ToList()) element.Remove();
            return source;

            IEnumerable<XElement> __LocalFunction0(XElement e)
                {
            return e.Elements(elementName);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveAllChildNodesByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAllChildNodesByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAllChildNodesByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAllChildNodesByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAllChildNodesByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAllChildNodesByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAllChildNodesByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAllChildNodesByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAllChildNodesByName could not complete the requested XML operation.", exception);
        }
    }
}