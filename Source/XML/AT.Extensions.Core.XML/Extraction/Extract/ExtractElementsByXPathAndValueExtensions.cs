using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementsByXPathAndValueExtensions
    {
    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this XDocument source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this XElement source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this XNode source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this XContainer source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this XmlDocument source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this XmlElement source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this XmlNode source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this string source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this StringBuilder source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this char[] source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this byte[] source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this Stream source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this MemoryStream source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this TextReader source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this FileInfo source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this Uri source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this HttpResponseMessage source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this HttpContent source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this DirectoryInfo source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this JsonDocument source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    public static IEnumerable<XElement> ExtractElementsByXPathAndValue(this object source, string xpath, string value)
        {
        return ExtractElementsByXPathAndValuePrivate(source, xpath, value);
    }

    private static IEnumerable<XElement> ExtractElementsByXPathAndValuePrivate(object? __xmlSource, string xpath, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementsByXPathAndValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementsByXPathAndValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementsByXPathAndValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementsByXPathAndValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementsByXPathAndValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementsByXPathAndValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementsByXPathAndValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementsByXPathAndValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementsByXPathAndValue could not complete the requested XML operation.", exception);
        }
    }
}