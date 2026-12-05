using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractElementValueByXpathWithConditionExtensions
    {
    public static string? ExecuteExtractElementValueByXpathWithCondition(this XDocument source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this XElement source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this XNode source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this XContainer source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this XmlDocument source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this XmlElement source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this XmlNode source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this string source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this StringBuilder source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this char[] source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this byte[] source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this Stream source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this MemoryStream source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this TextReader source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this FileInfo source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this Uri source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this HttpResponseMessage source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this HttpContent source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this DirectoryInfo source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this JsonDocument source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    public static string? ExecuteExtractElementValueByXpathWithCondition(this object source, string xpath, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractElementValueByXpathWithConditionPrivate(source, xpath, value, predicate);
    }

    private static string? ExecuteExtractElementValueByXpathWithConditionPrivate(object? __xmlSource, string xpath, string value, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(__LocalFunction0).Where(predicate).Select(__LocalFunction1).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String __LocalFunction1(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractElementValueByXpathWithCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractElementValueByXpathWithCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractElementValueByXpathWithCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractElementValueByXpathWithCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractElementValueByXpathWithCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractElementValueByXpathWithCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractElementValueByXpathWithCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractElementValueByXpathWithCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractElementValueByXpathWithCondition could not complete the requested XML operation.", exception);
        }
    }
}