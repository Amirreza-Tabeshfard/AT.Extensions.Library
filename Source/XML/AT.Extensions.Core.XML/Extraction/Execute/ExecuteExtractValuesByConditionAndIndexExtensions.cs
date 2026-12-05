using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractValuesByConditionAndIndexExtensions
    {
    public static string? ExecuteExtractValuesByConditionAndIndex(this XDocument source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this XElement source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this XNode source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this XContainer source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this XmlDocument source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this XmlElement source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this XmlNode source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this string source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this StringBuilder source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this char[] source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this byte[] source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this Stream source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this MemoryStream source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this TextReader source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this FileInfo source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this Uri source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this HttpResponseMessage source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this HttpContent source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this DirectoryInfo source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this JsonDocument source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    public static string? ExecuteExtractValuesByConditionAndIndex(this object source, string value, int index, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByConditionAndIndexPrivate(source, value, index, predicate);
    }

    private static string? ExecuteExtractValuesByConditionAndIndexPrivate(object? __xmlSource, string value, int index, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(predicate).Skip(index).Take(1).Select(__LocalFunction1).FirstOrDefault();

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
            throw new InvalidOperationException("A required argument for ExecuteExtractValuesByConditionAndIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractValuesByConditionAndIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractValuesByConditionAndIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractValuesByConditionAndIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractValuesByConditionAndIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractValuesByConditionAndIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractValuesByConditionAndIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractValuesByConditionAndIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractValuesByConditionAndIndex could not complete the requested XML operation.", exception);
        }
    }
}