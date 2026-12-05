using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveAllElementsByXPathExtensions
    {
    public static XDocument RemoveAllElementsByXPath(this XDocument source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this XElement source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this XNode source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this XContainer source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this XmlDocument source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this XmlElement source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this XmlNode source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this string source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this StringBuilder source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this char[] source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this byte[] source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this Stream source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this MemoryStream source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this TextReader source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this FileInfo source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this Uri source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this HttpResponseMessage source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this HttpContent source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this DirectoryInfo source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this JsonDocument source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    public static XDocument RemoveAllElementsByXPath(this object source, string xpath)
        {
        return RemoveAllElementsByXPathPrivate(source, xpath);
    }

    private static XDocument RemoveAllElementsByXPathPrivate(object? __xmlSource, string xpath)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.XPathSelectElements(xpath).ToList()) element.Remove();
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveAllElementsByXPath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAllElementsByXPath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAllElementsByXPath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAllElementsByXPath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAllElementsByXPath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAllElementsByXPath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAllElementsByXPath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAllElementsByXPath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAllElementsByXPath could not complete the requested XML operation.", exception);
        }
    }
}