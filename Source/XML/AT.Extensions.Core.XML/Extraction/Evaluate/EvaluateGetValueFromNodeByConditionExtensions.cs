using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateGetValueFromNodeByConditionExtensions
    {
    public static string? EvaluateGetValueFromNodeByCondition(this XDocument source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this XElement source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this XNode source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this XContainer source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this XmlDocument source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this XmlElement source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this XmlNode source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this string source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this StringBuilder source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this char[] source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this byte[] source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this Stream source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this MemoryStream source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this TextReader source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this FileInfo source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this Uri source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this HttpResponseMessage source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this HttpContent source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this DirectoryInfo source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this JsonDocument source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    public static string? EvaluateGetValueFromNodeByCondition(this object source, string value, Func<XElement, bool> predicate)
        {
        return EvaluateGetValueFromNodeByConditionPrivate(source, value, predicate);
    }

    private static string? EvaluateGetValueFromNodeByConditionPrivate(object? __xmlSource, string value, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(predicate).Select(__LocalFunction1).FirstOrDefault();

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
            throw new InvalidOperationException("A required argument for EvaluateGetValueFromNodeByCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateGetValueFromNodeByCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateGetValueFromNodeByCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateGetValueFromNodeByCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateGetValueFromNodeByCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateGetValueFromNodeByCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateGetValueFromNodeByCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateGetValueFromNodeByCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateGetValueFromNodeByCondition could not complete the requested XML operation.", exception);
        }
    }
}