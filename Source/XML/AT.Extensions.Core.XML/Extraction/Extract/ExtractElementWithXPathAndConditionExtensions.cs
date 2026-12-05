using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementWithXPathAndConditionExtensions
    {
    public static XElement? ExtractElementWithXPathAndCondition(this XDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this XElement source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this XNode source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this XContainer source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this XmlDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this XmlElement source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this XmlNode source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this string source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this StringBuilder source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this char[] source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this byte[] source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this Stream source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this MemoryStream source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this TextReader source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this FileInfo source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this Uri source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this HttpResponseMessage source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this HttpContent source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this DirectoryInfo source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this JsonDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExtractElementWithXPathAndCondition(this object source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    private static XElement? ExtractElementWithXPathAndConditionPrivate(object? __xmlSource, string xpath, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(predicate).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementWithXPathAndCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementWithXPathAndCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementWithXPathAndCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementWithXPathAndCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementWithXPathAndCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementWithXPathAndCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementWithXPathAndCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementWithXPathAndCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementWithXPathAndCondition could not complete the requested XML operation.", exception);
        }
    }
}