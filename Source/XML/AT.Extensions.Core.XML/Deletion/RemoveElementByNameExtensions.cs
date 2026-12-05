using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByNameExtensions
    {
    public static XDocument RemoveElementByName(this XDocument source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this XElement source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this XNode source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this XContainer source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this XmlDocument source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this XmlElement source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this XmlNode source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this string source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this StringBuilder source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this char[] source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this byte[] source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this Stream source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this MemoryStream source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this TextReader source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this FileInfo source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this Uri source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this HttpResponseMessage source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this HttpContent source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this DirectoryInfo source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this JsonDocument source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    public static XDocument RemoveElementByName(this object source, string elementName)
        {
        return RemoveElementByNamePrivate(source, elementName);
    }

    private static XDocument RemoveElementByNamePrivate(object? __xmlSource, string elementName)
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
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByName could not complete the requested XML operation.", exception);
        }
    }
}