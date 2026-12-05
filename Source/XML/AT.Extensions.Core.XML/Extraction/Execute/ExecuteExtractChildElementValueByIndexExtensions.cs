using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractChildElementValueByIndexExtensions
    {
    public static string? ExecuteExtractChildElementValueByIndex(this XDocument source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this XElement source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this XNode source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this XContainer source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this XmlDocument source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this XmlElement source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this XmlNode source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this string source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this StringBuilder source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this char[] source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this byte[] source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this Stream source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this MemoryStream source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this TextReader source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this FileInfo source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this Uri source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this HttpResponseMessage source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this HttpContent source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this DirectoryInfo source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this JsonDocument source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    public static string? ExecuteExtractChildElementValueByIndex(this object source, string value, int index)
        {
        return ExecuteExtractChildElementValueByIndexPrivate(source, value, index);
    }

    private static string? ExecuteExtractChildElementValueByIndexPrivate(object? __xmlSource, string value, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Skip(index).Take(1).Select(__LocalFunction1).FirstOrDefault();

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
            throw new InvalidOperationException("A required argument for ExecuteExtractChildElementValueByIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractChildElementValueByIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractChildElementValueByIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractChildElementValueByIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractChildElementValueByIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractChildElementValueByIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractChildElementValueByIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractChildElementValueByIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractChildElementValueByIndex could not complete the requested XML operation.", exception);
        }
    }
}