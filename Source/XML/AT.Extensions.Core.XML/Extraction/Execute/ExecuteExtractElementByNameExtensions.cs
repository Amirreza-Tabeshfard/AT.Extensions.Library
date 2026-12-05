using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractElementByNameExtensions
    {
    public static XElement? ExecuteExtractElementByName(this XDocument source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this XElement source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this XNode source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this XContainer source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this XmlDocument source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this XmlElement source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this XmlNode source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this string source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this StringBuilder source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this char[] source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this byte[] source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this Stream source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this MemoryStream source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this TextReader source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this FileInfo source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this Uri source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this HttpResponseMessage source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this HttpContent source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this DirectoryInfo source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this JsonDocument source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    public static XElement? ExecuteExtractElementByName(this object source, string elementName)
        {
        return ExecuteExtractElementByNamePrivate(source, elementName);
    }

    private static XElement? ExecuteExtractElementByNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractElementByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractElementByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractElementByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractElementByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractElementByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractElementByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractElementByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractElementByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractElementByName could not complete the requested XML operation.", exception);
        }
    }
}