using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractChildElementsByTagAndAttributeExtensions
    {
    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this XDocument source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this XElement source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this XNode source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this XContainer source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this XmlDocument source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this XmlElement source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this XmlNode source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this string source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this StringBuilder source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this char[] source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this byte[] source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this Stream source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this MemoryStream source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this TextReader source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this FileInfo source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this Uri source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this HttpResponseMessage source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this HttpContent source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this DirectoryInfo source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this JsonDocument source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttribute(this object source, string attributeName, string elementName)
        {
        return ExecuteExtractChildElementsByTagAndAttributePrivate(source, attributeName, elementName);
    }

    private static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndAttributePrivate(object? __xmlSource, string attributeName, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractChildElementsByTagAndAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractChildElementsByTagAndAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractChildElementsByTagAndAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractChildElementsByTagAndAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractChildElementsByTagAndAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractChildElementsByTagAndAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractChildElementsByTagAndAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractChildElementsByTagAndAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractChildElementsByTagAndAttribute could not complete the requested XML operation.", exception);
        }
    }
}