using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractValuesOfMultipleElementsByConditionExtensions
    {
    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this XDocument source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this XElement source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this XNode source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this XContainer source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this XmlDocument source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this XmlElement source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this XmlNode source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this string source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this StringBuilder source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this char[] source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this byte[] source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this Stream source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this MemoryStream source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this TextReader source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this FileInfo source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this Uri source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this HttpResponseMessage source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this HttpContent source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this DirectoryInfo source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this JsonDocument source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByCondition(this object source, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesOfMultipleElementsByConditionPrivate(source, value, predicate);
    }

    private static IEnumerable<XElement> ExecuteExtractValuesOfMultipleElementsByConditionPrivate(object? __xmlSource, string value, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(predicate);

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
            throw new InvalidOperationException("A required argument for ExecuteExtractValuesOfMultipleElementsByCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractValuesOfMultipleElementsByCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractValuesOfMultipleElementsByCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractValuesOfMultipleElementsByCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractValuesOfMultipleElementsByCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractValuesOfMultipleElementsByCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractValuesOfMultipleElementsByCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractValuesOfMultipleElementsByCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractValuesOfMultipleElementsByCondition could not complete the requested XML operation.", exception);
        }
    }
}