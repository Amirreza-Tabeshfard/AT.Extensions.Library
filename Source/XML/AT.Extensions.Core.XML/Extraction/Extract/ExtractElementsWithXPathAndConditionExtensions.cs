using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementsWithXPathAndConditionExtensions
    {
    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this XDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this XElement source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this XNode source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this XContainer source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this XmlDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this XmlElement source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this XmlNode source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this string source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this StringBuilder source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this char[] source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this byte[] source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this Stream source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this MemoryStream source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this TextReader source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this FileInfo source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this Uri source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this HttpResponseMessage source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this HttpContent source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this DirectoryInfo source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this JsonDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsWithXPathAndCondition(this object source, string xpath, Func<XElement, bool> predicate)
        {
        return ExtractElementsWithXPathAndConditionPrivate(source, xpath, predicate);
    }

    private static IEnumerable<XElement> ExtractElementsWithXPathAndConditionPrivate(object? __xmlSource, string xpath, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(predicate);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementsWithXPathAndCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementsWithXPathAndCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementsWithXPathAndCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementsWithXPathAndCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementsWithXPathAndCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementsWithXPathAndCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementsWithXPathAndCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementsWithXPathAndCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementsWithXPathAndCondition could not complete the requested XML operation.", exception);
        }
    }
}