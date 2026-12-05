using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractMultipleAttributeValuesByXpathExtensions
    {
    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this XDocument source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this XElement source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this XNode source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this XContainer source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this XmlDocument source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this XmlElement source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this XmlNode source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this string source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this StringBuilder source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this char[] source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this byte[] source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this Stream source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this MemoryStream source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this TextReader source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this FileInfo source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this Uri source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this HttpResponseMessage source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this HttpContent source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this DirectoryInfo source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this JsonDocument source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    public static string? ExecuteExtractMultipleAttributeValuesByXpath(this object source, string xpath, string attributeName, string value)
        {
        return ExecuteExtractMultipleAttributeValuesByXpathPrivate(source, xpath, attributeName, value);
    }

    private static string? ExecuteExtractMultipleAttributeValuesByXpathPrivate(object? __xmlSource, string xpath, string attributeName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(__LocalFunction0).Where(__LocalFunction1).Select(__LocalFunction2).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String? __LocalFunction2(XElement e)
                {
            return e.Attribute(attributeName)?.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractMultipleAttributeValuesByXpath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractMultipleAttributeValuesByXpath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractMultipleAttributeValuesByXpath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractMultipleAttributeValuesByXpath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractMultipleAttributeValuesByXpath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractMultipleAttributeValuesByXpath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractMultipleAttributeValuesByXpath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractMultipleAttributeValuesByXpath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractMultipleAttributeValuesByXpath could not complete the requested XML operation.", exception);
        }
    }
}