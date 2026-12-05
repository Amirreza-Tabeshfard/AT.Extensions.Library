using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateElementContainsNodeExtensions
    {
    public static XElement? EvaluateElementContainsNode(this XDocument source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this XElement source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this XNode source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this XContainer source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this XmlDocument source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this XmlElement source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this XmlNode source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this string source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this StringBuilder source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this char[] source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this byte[] source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this Stream source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this MemoryStream source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this TextReader source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this FileInfo source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this Uri source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this HttpResponseMessage source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this HttpContent source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this DirectoryInfo source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this JsonDocument source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    public static XElement? EvaluateElementContainsNode(this object source)
        {
        return EvaluateElementContainsNodePrivate(source);
    }

    private static XElement? EvaluateElementContainsNodePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for EvaluateElementContainsNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateElementContainsNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateElementContainsNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateElementContainsNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateElementContainsNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateElementContainsNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateElementContainsNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateElementContainsNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateElementContainsNode could not complete the requested XML operation.", exception);
        }
    }
}