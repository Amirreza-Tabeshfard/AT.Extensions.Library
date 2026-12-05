using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractFirstChildElementValueExtensions
    {
    public static string? ExecuteExtractFirstChildElementValue(this XDocument source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this XElement source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this XNode source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this XContainer source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this XmlDocument source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this XmlElement source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this XmlNode source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this string source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this StringBuilder source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this char[] source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this byte[] source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this Stream source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this MemoryStream source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this TextReader source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this FileInfo source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this Uri source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this HttpResponseMessage source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this HttpContent source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this DirectoryInfo source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this JsonDocument source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    public static string? ExecuteExtractFirstChildElementValue(this object source, string value)
        {
        return ExecuteExtractFirstChildElementValuePrivate(source, value);
    }

    private static string? ExecuteExtractFirstChildElementValuePrivate(object? __xmlSource, string value)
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
            throw new InvalidOperationException("A required argument for ExecuteExtractFirstChildElementValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractFirstChildElementValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractFirstChildElementValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractFirstChildElementValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractFirstChildElementValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractFirstChildElementValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractFirstChildElementValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractFirstChildElementValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractFirstChildElementValue could not complete the requested XML operation.", exception);
        }
    }
}