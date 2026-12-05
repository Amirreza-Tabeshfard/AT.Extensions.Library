using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractChildElementsByTagAndConditionExtensions
    {
    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this XDocument source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this XElement source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this XNode source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this XContainer source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this XmlDocument source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this XmlElement source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this XmlNode source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this string source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this StringBuilder source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this char[] source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this byte[] source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this Stream source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this MemoryStream source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this TextReader source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this FileInfo source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this Uri source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this HttpResponseMessage source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this HttpContent source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this DirectoryInfo source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this JsonDocument source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndCondition(this object source, string elementName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractChildElementsByTagAndConditionPrivate(source, elementName, predicate);
    }

    private static IEnumerable<XElement> ExecuteExtractChildElementsByTagAndConditionPrivate(object? __xmlSource, string elementName, Func<XElement, bool> predicate)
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
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractChildElementsByTagAndCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractChildElementsByTagAndCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractChildElementsByTagAndCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractChildElementsByTagAndCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractChildElementsByTagAndCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractChildElementsByTagAndCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractChildElementsByTagAndCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractChildElementsByTagAndCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractChildElementsByTagAndCondition could not complete the requested XML operation.", exception);
        }
    }
}