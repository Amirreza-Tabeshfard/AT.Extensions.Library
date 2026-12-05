using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractElementValueByXpathExtensions
    {
    public static string? ExecuteExtractElementValueByXpath(this XDocument source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this XElement source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this XNode source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this XContainer source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this XmlDocument source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this XmlElement source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this XmlNode source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this string source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this StringBuilder source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this char[] source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this byte[] source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this Stream source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this MemoryStream source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this TextReader source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this FileInfo source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this Uri source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this HttpResponseMessage source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this HttpContent source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this DirectoryInfo source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this JsonDocument source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    public static string? ExecuteExtractElementValueByXpath(this object source, string xpath, string value)
        {
        return ExecuteExtractElementValueByXpathPrivate(source, xpath, value);
    }

    private static string? ExecuteExtractElementValueByXpathPrivate(object? __xmlSource, string xpath, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(__LocalFunction0).Select(__LocalFunction1).FirstOrDefault();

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
            throw new InvalidOperationException("A required argument for ExecuteExtractElementValueByXpath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractElementValueByXpath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractElementValueByXpath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractElementValueByXpath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractElementValueByXpath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractElementValueByXpath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractElementValueByXpath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractElementValueByXpath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractElementValueByXpath could not complete the requested XML operation.", exception);
        }
    }
}