using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateIsValidXmlNodeExtensions
    {
    public static XElement? EvaluateIsValidXmlNode(this XDocument source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this XElement source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this XNode source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this XContainer source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this XmlDocument source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this XmlElement source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this XmlNode source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this string source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this StringBuilder source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this char[] source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this byte[] source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this Stream source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this MemoryStream source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this TextReader source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this FileInfo source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this Uri source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this HttpResponseMessage source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this HttpContent source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this DirectoryInfo source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this JsonDocument source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    public static XElement? EvaluateIsValidXmlNode(this object source)
        {
        return EvaluateIsValidXmlNodePrivate(source);
    }

    private static XElement? EvaluateIsValidXmlNodePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for EvaluateIsValidXmlNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateIsValidXmlNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateIsValidXmlNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateIsValidXmlNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateIsValidXmlNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateIsValidXmlNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateIsValidXmlNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateIsValidXmlNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateIsValidXmlNode could not complete the requested XML operation.", exception);
        }
    }
}