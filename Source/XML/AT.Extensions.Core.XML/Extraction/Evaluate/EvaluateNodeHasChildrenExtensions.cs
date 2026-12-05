using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateNodeHasChildrenExtensions
    {
    public static XElement? EvaluateNodeHasChildren(this XDocument source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this XElement source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this XNode source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this XContainer source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this XmlDocument source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this XmlElement source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this XmlNode source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this string source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this StringBuilder source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this char[] source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this byte[] source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this Stream source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this MemoryStream source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this TextReader source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this FileInfo source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this Uri source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this HttpResponseMessage source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this HttpContent source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this DirectoryInfo source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this JsonDocument source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    public static XElement? EvaluateNodeHasChildren(this object source)
        {
        return EvaluateNodeHasChildrenPrivate(source);
    }

    private static XElement? EvaluateNodeHasChildrenPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateNodeHasChildren was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateNodeHasChildren is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateNodeHasChildren.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateNodeHasChildren.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateNodeHasChildren.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateNodeHasChildren completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateNodeHasChildren.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateNodeHasChildren could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateNodeHasChildren could not complete the requested XML operation.", exception);
        }
    }
}