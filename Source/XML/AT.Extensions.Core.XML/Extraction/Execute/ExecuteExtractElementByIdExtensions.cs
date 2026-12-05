using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractElementByIdExtensions
    {
    public static XElement? ExecuteExtractElementById(this XDocument source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this XElement source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this XNode source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this XContainer source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this XmlDocument source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this XmlElement source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this XmlNode source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this string source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this StringBuilder source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this char[] source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this byte[] source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this Stream source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this MemoryStream source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this TextReader source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this FileInfo source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this Uri source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this HttpResponseMessage source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this HttpContent source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this DirectoryInfo source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this JsonDocument source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    public static XElement? ExecuteExtractElementById(this object source, string id)
        {
        return ExecuteExtractElementByIdPrivate(source, id);
    }

    private static XElement? ExecuteExtractElementByIdPrivate(object? __xmlSource, string id)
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
            return e.Attribute("id")?.Value == id;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractElementById was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractElementById is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractElementById.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractElementById.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractElementById.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractElementById completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractElementById.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractElementById could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractElementById could not complete the requested XML operation.", exception);
        }
    }
}