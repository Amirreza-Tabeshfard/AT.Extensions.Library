using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractMultipleAttributesByXpathExtensions
    {
    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this XDocument source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this XElement source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this XNode source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this XContainer source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this XmlDocument source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this XmlElement source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this XmlNode source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this string source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this StringBuilder source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this char[] source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this byte[] source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this Stream source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this MemoryStream source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this TextReader source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this FileInfo source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this Uri source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this HttpResponseMessage source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this HttpContent source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this DirectoryInfo source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this JsonDocument source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    public static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpath(this object source, string xpath, string attributeName)
        {
        return ExecuteExtractMultipleAttributesByXpathPrivate(source, xpath, attributeName);
    }

    private static IEnumerable<XAttribute> ExecuteExtractMultipleAttributesByXpathPrivate(object? __xmlSource, string xpath, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return source.XPathSelectElements(xpath).Where(__LocalFunction0).SelectMany(__LocalFunction1);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            IEnumerable<XAttribute> __LocalFunction1(XElement e)
                {
            return e.Attributes();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractMultipleAttributesByXpath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractMultipleAttributesByXpath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractMultipleAttributesByXpath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractMultipleAttributesByXpath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractMultipleAttributesByXpath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractMultipleAttributesByXpath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractMultipleAttributesByXpath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractMultipleAttributesByXpath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractMultipleAttributesByXpath could not complete the requested XML operation.", exception);
        }
    }
}