using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateGetTextContentFromElementExtensions
    {
    public static string? EvaluateGetTextContentFromElement(this XDocument source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this XElement source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this XNode source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this XContainer source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this XmlDocument source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this XmlElement source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this XmlNode source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this string source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this StringBuilder source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this char[] source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this byte[] source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this Stream source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this MemoryStream source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this TextReader source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this FileInfo source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this Uri source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this HttpResponseMessage source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this HttpContent source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this DirectoryInfo source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this JsonDocument source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    public static string? EvaluateGetTextContentFromElement(this object source, string value)
        {
        return EvaluateGetTextContentFromElementPrivate(source, value);
    }

    private static string? EvaluateGetTextContentFromElementPrivate(object? __xmlSource, string value)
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
            throw new InvalidOperationException("A required argument for EvaluateGetTextContentFromElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateGetTextContentFromElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateGetTextContentFromElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateGetTextContentFromElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateGetTextContentFromElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateGetTextContentFromElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateGetTextContentFromElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateGetTextContentFromElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateGetTextContentFromElement could not complete the requested XML operation.", exception);
        }
    }
}