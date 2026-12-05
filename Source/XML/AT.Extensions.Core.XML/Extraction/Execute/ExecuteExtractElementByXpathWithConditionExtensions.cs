using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractElementByXpathWithConditionExtensions
    {
    public static XElement? ExecuteExtractElementByXpathWithCondition(this XDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this XElement source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this XNode source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this XContainer source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this XmlDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this XmlElement source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this XmlNode source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this string source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this StringBuilder source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this char[] source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this byte[] source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this Stream source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this MemoryStream source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this TextReader source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this FileInfo source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this Uri source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this HttpResponseMessage source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this HttpContent source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this DirectoryInfo source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this JsonDocument source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    public static XElement? ExecuteExtractElementByXpathWithCondition(this object source, string xpath, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementByXpathWithConditionPrivate(source, xpath, predicate);
    }

    private static XElement? ExecuteExtractElementByXpathWithConditionPrivate(object? __xmlSource, string xpath, Func<XElement, bool> predicate)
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
            throw new InvalidOperationException("A required argument for ExecuteExtractElementByXpathWithCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractElementByXpathWithCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractElementByXpathWithCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractElementByXpathWithCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractElementByXpathWithCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractElementByXpathWithCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractElementByXpathWithCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractElementByXpathWithCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractElementByXpathWithCondition could not complete the requested XML operation.", exception);
        }
    }
}