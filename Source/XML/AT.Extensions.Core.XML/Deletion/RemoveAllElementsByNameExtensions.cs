using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveAllElementsByNameExtensions
    {
    public static XDocument RemoveAllElementsByName(this XDocument source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this XElement source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this XNode source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this XContainer source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this XmlDocument source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this XmlElement source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this XmlNode source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this string source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this StringBuilder source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this char[] source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this byte[] source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this Stream source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this MemoryStream source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this TextReader source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this FileInfo source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this Uri source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this HttpResponseMessage source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this HttpContent source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this DirectoryInfo source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this JsonDocument source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    public static XDocument RemoveAllElementsByName(this object source, string elementName)
        {
        return RemoveAllElementsByNamePrivate(source, elementName);
    }

    private static XDocument RemoveAllElementsByNamePrivate(object? __xmlSource, string elementName)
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
            throw new InvalidOperationException("A required argument for RemoveAllElementsByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAllElementsByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAllElementsByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAllElementsByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAllElementsByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAllElementsByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAllElementsByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAllElementsByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAllElementsByName could not complete the requested XML operation.", exception);
        }
    }
}