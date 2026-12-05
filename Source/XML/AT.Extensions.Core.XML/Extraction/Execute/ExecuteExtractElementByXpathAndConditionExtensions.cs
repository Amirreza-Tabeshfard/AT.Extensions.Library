using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractElementByXpathAndConditionExtensions
    {
    public static XElement? ExecuteExtractElementByXpathAndCondition(this XDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this XElement source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this XNode source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this XContainer source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this XmlDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this XmlElement source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this XmlNode source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this string source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this StringBuilder source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this char[] source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this byte[] source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this Stream source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this MemoryStream source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this TextReader source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this FileInfo source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this Uri source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this HttpResponseMessage source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this HttpContent source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this DirectoryInfo source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this JsonDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathAndCondition(this object source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathAndConditionPrivate(source, xpath, predicate);
    }

    private static XElement? ExecuteExtractElementByXpathAndConditionPrivate(object? __xmlSource, string xpath, Func<XElement, bool> predicate)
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
            throw new InvalidOperationException("A required argument for ExecuteExtractElementByXpathAndCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractElementByXpathAndCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractElementByXpathAndCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractElementByXpathAndCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractElementByXpathAndCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractElementByXpathAndCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractElementByXpathAndCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractElementByXpathAndCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractElementByXpathAndCondition could not complete the requested XML operation.", exception);
        }
    }
}