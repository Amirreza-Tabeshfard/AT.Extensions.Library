using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractChildElementsByXpathExtensions
    {
    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this XDocument source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this XElement source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this XNode source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this XContainer source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this XmlDocument source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this XmlElement source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this XmlNode source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this string source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this StringBuilder source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this char[] source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this byte[] source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this Stream source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this MemoryStream source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this TextReader source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this FileInfo source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this Uri source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this HttpResponseMessage source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this HttpContent source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this DirectoryInfo source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this JsonDocument source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByXpath(this object source, string xpath)
        {
        return ExecuteExtractChildElementsByXpathPrivate(source, xpath);
    }

    private static IEnumerable<XElement> ExecuteExtractChildElementsByXpathPrivate(object? __xmlSource, string xpath)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractChildElementsByXpath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractChildElementsByXpath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractChildElementsByXpath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractChildElementsByXpath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractChildElementsByXpath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractChildElementsByXpath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractChildElementsByXpath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractChildElementsByXpath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractChildElementsByXpath could not complete the requested XML operation.", exception);
        }
    }
}