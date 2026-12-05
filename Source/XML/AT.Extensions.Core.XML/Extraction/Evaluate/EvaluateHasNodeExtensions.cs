using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateHasNodeExtensions
    {
    public static XElement? EvaluateHasNode(this XDocument source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this XElement source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this XNode source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this XContainer source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this XmlDocument source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this XmlElement source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this XmlNode source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this string source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this StringBuilder source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this char[] source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this byte[] source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this Stream source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this MemoryStream source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this TextReader source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this FileInfo source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this Uri source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this HttpResponseMessage source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this HttpContent source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this DirectoryInfo source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this JsonDocument source)
        {
        return EvaluateHasNodePrivate(source);
    }

    public static XElement? EvaluateHasNode(this object source)
        {
        return EvaluateHasNodePrivate(source);
    }

    private static XElement? EvaluateHasNodePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for EvaluateHasNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateHasNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateHasNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateHasNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateHasNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateHasNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateHasNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateHasNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateHasNode could not complete the requested XML operation.", exception);
        }
    }
}