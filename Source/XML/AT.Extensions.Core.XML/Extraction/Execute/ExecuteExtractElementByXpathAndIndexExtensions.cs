using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractElementByXpathAndIndexExtensions
    {
    public static XElement? ExecuteExtractElementByXpathAndIndex(this XDocument source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this XElement source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this XNode source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this XContainer source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this XmlDocument source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this XmlElement source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this XmlNode source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this string source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this StringBuilder source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this char[] source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this byte[] source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this Stream source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this MemoryStream source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this TextReader source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this FileInfo source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this Uri source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this HttpResponseMessage source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this HttpContent source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this DirectoryInfo source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this JsonDocument source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    public static XElement? ExecuteExtractElementByXpathAndIndex(this object source, string xpath, int index)
        {
        return ExecuteExtractElementByXpathAndIndexPrivate(source, xpath, index);
    }

    private static XElement? ExecuteExtractElementByXpathAndIndexPrivate(object? __xmlSource, string xpath, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Skip(index).Take(1).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractElementByXpathAndIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractElementByXpathAndIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractElementByXpathAndIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractElementByXpathAndIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractElementByXpathAndIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractElementByXpathAndIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractElementByXpathAndIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractElementByXpathAndIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractElementByXpathAndIndex could not complete the requested XML operation.", exception);
        }
    }
}