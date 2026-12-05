using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateNodeMatchesXPathExtensions
    {
    public static XElement? EvaluateNodeMatchesXPath(this XDocument source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this XElement source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this XNode source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this XContainer source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this XmlDocument source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this XmlElement source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this XmlNode source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this string source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this StringBuilder source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this char[] source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this byte[] source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this Stream source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this MemoryStream source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this TextReader source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this FileInfo source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this Uri source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this HttpResponseMessage source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this HttpContent source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this DirectoryInfo source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this JsonDocument source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    public static XElement? EvaluateNodeMatchesXPath(this object source, string xpath)
        {
        return EvaluateNodeMatchesXPathPrivate(source, xpath);
    }

    private static XElement? EvaluateNodeMatchesXPathPrivate(object? __xmlSource, string xpath)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateNodeMatchesXPath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateNodeMatchesXPath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateNodeMatchesXPath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateNodeMatchesXPath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateNodeMatchesXPath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateNodeMatchesXPath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateNodeMatchesXPath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateNodeMatchesXPath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateNodeMatchesXPath could not complete the requested XML operation.", exception);
        }
    }
}