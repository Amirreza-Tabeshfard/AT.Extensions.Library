using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateExtractNodeTextExtensions
    {
    public static string? EvaluateExtractNodeText(this XDocument source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this XElement source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this XNode source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this XContainer source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this XmlDocument source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this XmlElement source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this XmlNode source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this string source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this StringBuilder source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this char[] source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this byte[] source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this Stream source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this MemoryStream source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this TextReader source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this FileInfo source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this Uri source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this HttpResponseMessage source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this HttpContent source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this DirectoryInfo source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this JsonDocument source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    public static string? EvaluateExtractNodeText(this object source, string value)
        {
        return EvaluateExtractNodeTextPrivate(source, value);
    }

    private static string? EvaluateExtractNodeTextPrivate(object? __xmlSource, string value)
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
            throw new InvalidOperationException("A required argument for EvaluateExtractNodeText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateExtractNodeText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateExtractNodeText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateExtractNodeText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateExtractNodeText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateExtractNodeText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateExtractNodeText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateExtractNodeText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateExtractNodeText could not complete the requested XML operation.", exception);
        }
    }
}