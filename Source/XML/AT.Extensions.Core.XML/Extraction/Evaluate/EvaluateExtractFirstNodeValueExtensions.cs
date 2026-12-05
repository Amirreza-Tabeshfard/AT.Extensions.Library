using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateExtractFirstNodeValueExtensions
    {
    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this XDocument source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this XElement source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this XNode source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this XContainer source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this XmlDocument source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this XmlElement source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this XmlNode source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this string source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this StringBuilder source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this char[] source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this byte[] source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this Stream source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this MemoryStream source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this TextReader source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this FileInfo source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this Uri source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this HttpResponseMessage source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this HttpContent source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this DirectoryInfo source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this JsonDocument source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    public static IEnumerable<XElement> EvaluateExtractFirstNodeValue(this object source, string value, int count)
        {
        return EvaluateExtractFirstNodeValuePrivate(source, value, count);
    }

    private static IEnumerable<XElement> EvaluateExtractFirstNodeValuePrivate(object? __xmlSource, string value, int count)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Take(count);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateExtractFirstNodeValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateExtractFirstNodeValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateExtractFirstNodeValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateExtractFirstNodeValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateExtractFirstNodeValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateExtractFirstNodeValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateExtractFirstNodeValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateExtractFirstNodeValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateExtractFirstNodeValue could not complete the requested XML operation.", exception);
        }
    }
}