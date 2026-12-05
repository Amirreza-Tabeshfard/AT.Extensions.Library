using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateHasAttributeValueExtensions
    {
    public static string? EvaluateHasAttributeValue(this XDocument source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this XElement source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this XNode source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this XContainer source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this XmlDocument source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this XmlElement source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this XmlNode source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this string source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this StringBuilder source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this char[] source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this byte[] source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this Stream source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this MemoryStream source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this TextReader source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this FileInfo source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this Uri source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this HttpResponseMessage source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this HttpContent source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this DirectoryInfo source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this JsonDocument source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    public static string? EvaluateHasAttributeValue(this object source, string attributeName, string value)
        {
        return EvaluateHasAttributeValuePrivate(source, attributeName, value);
    }

    private static string? EvaluateHasAttributeValuePrivate(object? __xmlSource, string attributeName, string value)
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
            throw new InvalidOperationException("A required argument for EvaluateHasAttributeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateHasAttributeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateHasAttributeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateHasAttributeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateHasAttributeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateHasAttributeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateHasAttributeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateHasAttributeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateHasAttributeValue could not complete the requested XML operation.", exception);
        }
    }
}