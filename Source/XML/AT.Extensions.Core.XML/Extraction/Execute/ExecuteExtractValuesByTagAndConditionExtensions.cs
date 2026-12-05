using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractValuesByTagAndConditionExtensions
    {
    public static string? ExecuteExtractValuesByTagAndCondition(this XDocument source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this XElement source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this XNode source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this XContainer source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this XmlDocument source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this XmlElement source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this XmlNode source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this string source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this StringBuilder source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this char[] source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this byte[] source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this Stream source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this MemoryStream source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this TextReader source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this FileInfo source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this Uri source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this HttpResponseMessage source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this HttpContent source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this DirectoryInfo source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this JsonDocument source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    public static string? ExecuteExtractValuesByTagAndCondition(this object source, string elementName, string value, Func<XElement, bool> predicate)
        {
        return ExecuteExtractValuesByTagAndConditionPrivate(source, elementName, value, predicate);
    }

    private static string? ExecuteExtractValuesByTagAndConditionPrivate(object? __xmlSource, string elementName, string value, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1).Where(predicate).Select(__LocalFunction2).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
            }
            String __LocalFunction2(XElement e)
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
            throw new InvalidOperationException("A required argument for ExecuteExtractValuesByTagAndCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractValuesByTagAndCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractValuesByTagAndCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractValuesByTagAndCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractValuesByTagAndCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractValuesByTagAndCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractValuesByTagAndCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractValuesByTagAndCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractValuesByTagAndCondition could not complete the requested XML operation.", exception);
        }
    }
}