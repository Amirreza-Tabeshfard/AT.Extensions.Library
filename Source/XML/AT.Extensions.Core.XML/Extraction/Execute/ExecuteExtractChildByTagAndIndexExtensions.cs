using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractChildByTagAndIndexExtensions
    {
    public static XElement? ExecuteExtractChildByTagAndIndex(this XDocument source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this XElement source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this XNode source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this XContainer source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this XmlDocument source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this XmlElement source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this XmlNode source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this string source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this StringBuilder source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this char[] source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this byte[] source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this Stream source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this MemoryStream source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this TextReader source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this FileInfo source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this Uri source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this HttpResponseMessage source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this HttpContent source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this DirectoryInfo source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this JsonDocument source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    public static XElement? ExecuteExtractChildByTagAndIndex(this object source, string elementName, int index)
        {
        return ExecuteExtractChildByTagAndIndexPrivate(source, elementName, index);
    }

    private static XElement? ExecuteExtractChildByTagAndIndexPrivate(object? __xmlSource, string elementName, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Skip(index).Take(1).FirstOrDefault();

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
            throw new InvalidOperationException("A required argument for ExecuteExtractChildByTagAndIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractChildByTagAndIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractChildByTagAndIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractChildByTagAndIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractChildByTagAndIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractChildByTagAndIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractChildByTagAndIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractChildByTagAndIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractChildByTagAndIndex could not complete the requested XML operation.", exception);
        }
    }
}