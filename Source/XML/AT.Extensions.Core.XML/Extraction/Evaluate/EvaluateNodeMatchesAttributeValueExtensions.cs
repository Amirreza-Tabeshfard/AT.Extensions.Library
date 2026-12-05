using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateNodeMatchesAttributeValueExtensions
    {
    public static string? EvaluateNodeMatchesAttributeValue(this XDocument source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this XElement source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this XNode source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this XContainer source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this XmlDocument source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this XmlElement source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this XmlNode source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this string source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this StringBuilder source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this char[] source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this byte[] source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this Stream source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this MemoryStream source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this TextReader source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this FileInfo source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this Uri source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this HttpResponseMessage source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this HttpContent source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this DirectoryInfo source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this JsonDocument source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateNodeMatchesAttributeValue(this object source, string attributeName, string value)
        {
        return EvaluateNodeMatchesAttributeValuePrivate(source, attributeName, value);
    }

    private static string? EvaluateNodeMatchesAttributeValuePrivate(object? __xmlSource, string attributeName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1).Select(__LocalFunction2).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String? __LocalFunction2(XElement e)
                {
            return e.Attribute(attributeName)?.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateNodeMatchesAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateNodeMatchesAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateNodeMatchesAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateNodeMatchesAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateNodeMatchesAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateNodeMatchesAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateNodeMatchesAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateNodeMatchesAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateNodeMatchesAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}