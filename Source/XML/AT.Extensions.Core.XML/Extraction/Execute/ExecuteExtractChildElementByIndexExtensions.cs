using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractChildElementByIndexExtensions
    {
    public static XElement? ExecuteExtractChildElementByIndex(this XDocument source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this XElement source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this XNode source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this XContainer source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this XmlDocument source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this XmlElement source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this XmlNode source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this string source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this StringBuilder source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this char[] source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this byte[] source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this Stream source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this MemoryStream source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this TextReader source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this FileInfo source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this Uri source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this HttpResponseMessage source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this HttpContent source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this DirectoryInfo source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this JsonDocument source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    public static XElement? ExecuteExtractChildElementByIndex(this object source, int index)
        {
        return ExecuteExtractChildElementByIndexPrivate(source, index);
    }

    private static XElement? ExecuteExtractChildElementByIndexPrivate(object? __xmlSource, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Skip(index).Take(1).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractChildElementByIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractChildElementByIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractChildElementByIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractChildElementByIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractChildElementByIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractChildElementByIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractChildElementByIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractChildElementByIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractChildElementByIndex could not complete the requested XML operation.", exception);
        }
    }
}