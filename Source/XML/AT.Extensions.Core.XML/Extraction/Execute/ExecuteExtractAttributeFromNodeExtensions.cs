using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractAttributeFromNodeExtensions
    {
    public static XElement? ExecuteExtractAttributeFromNode(this XDocument source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this XElement source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this XNode source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this XContainer source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this XmlDocument source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this XmlElement source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this XmlNode source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this string source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this StringBuilder source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this char[] source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this byte[] source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this Stream source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this MemoryStream source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this TextReader source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this FileInfo source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this Uri source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this HttpResponseMessage source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this HttpContent source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this DirectoryInfo source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this JsonDocument source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    public static XElement? ExecuteExtractAttributeFromNode(this object source, string attributeName)
        {
        return ExecuteExtractAttributeFromNodePrivate(source, attributeName);
    }

    private static XElement? ExecuteExtractAttributeFromNodePrivate(object? __xmlSource, string attributeName)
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
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractAttributeFromNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractAttributeFromNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractAttributeFromNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractAttributeFromNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractAttributeFromNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractAttributeFromNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractAttributeFromNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractAttributeFromNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractAttributeFromNode could not complete the requested XML operation.", exception);
        }
    }
}