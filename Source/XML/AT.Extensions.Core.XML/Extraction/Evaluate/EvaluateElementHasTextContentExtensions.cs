using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateElementHasTextContentExtensions
    {
    public static string? EvaluateElementHasTextContent(this XDocument source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this XElement source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this XNode source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this XContainer source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this XmlDocument source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this XmlElement source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this XmlNode source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this string source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this StringBuilder source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this char[] source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this byte[] source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this Stream source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this MemoryStream source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this TextReader source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this FileInfo source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this Uri source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this HttpResponseMessage source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this HttpContent source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this DirectoryInfo source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this JsonDocument source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    public static string? EvaluateElementHasTextContent(this object source, string value)
        {
        return EvaluateElementHasTextContentPrivate(source, value);
    }

    private static string? EvaluateElementHasTextContentPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Select(__LocalFunction1).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String __LocalFunction1(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateElementHasTextContent was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateElementHasTextContent is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateElementHasTextContent.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateElementHasTextContent.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateElementHasTextContent.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateElementHasTextContent completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateElementHasTextContent.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateElementHasTextContent could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateElementHasTextContent could not complete the requested XML operation.", exception);
        }
    }
}