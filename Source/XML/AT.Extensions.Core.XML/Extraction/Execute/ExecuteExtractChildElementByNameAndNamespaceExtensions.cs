using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractChildElementByNameAndNamespaceExtensions
    {
    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this XDocument source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this XElement source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this XNode source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this XContainer source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this XmlDocument source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this XmlElement source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this XmlNode source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this string source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this StringBuilder source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this char[] source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this byte[] source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this Stream source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this MemoryStream source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this TextReader source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this FileInfo source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this Uri source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this HttpResponseMessage source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this HttpContent source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this DirectoryInfo source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this JsonDocument source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    public static XElement? ExecuteExtractChildElementByNameAndNamespace(this object source, string elementName, XNamespace xmlNamespace)
        {
        return ExecuteExtractChildElementByNameAndNamespacePrivate(source, elementName, xmlNamespace);
    }

    private static XElement? ExecuteExtractChildElementByNameAndNamespacePrivate(object? __xmlSource, string elementName, XNamespace xmlNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Name.Namespace == xmlNamespace;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractChildElementByNameAndNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractChildElementByNameAndNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractChildElementByNameAndNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractChildElementByNameAndNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractChildElementByNameAndNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractChildElementByNameAndNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractChildElementByNameAndNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractChildElementByNameAndNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractChildElementByNameAndNamespace could not complete the requested XML operation.", exception);
        }
    }
}