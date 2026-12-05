using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Execute;

public static class ExecuteExtractAttributeFromElementByConditionExtensions
    {
    public static XElement? ExecuteExtractAttributeFromElementByCondition(this XDocument source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this XElement source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this XNode source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this XContainer source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this XmlDocument source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this XmlElement source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this XmlNode source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this string source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this StringBuilder source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this char[] source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this byte[] source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this Stream source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this MemoryStream source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this TextReader source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this FileInfo source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this Uri source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this HttpResponseMessage source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this HttpContent source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this DirectoryInfo source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this JsonDocument source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    public static XElement? ExecuteExtractAttributeFromElementByCondition(this object source, string attributeName, Func<XElement, bool> predicate)
        {
        return ExecuteExtractAttributeFromElementByConditionPrivate(source, attributeName, predicate);
    }

    private static XElement? ExecuteExtractAttributeFromElementByConditionPrivate(object? __xmlSource, string attributeName, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(predicate).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExecuteExtractAttributeFromElementByCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExecuteExtractAttributeFromElementByCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExecuteExtractAttributeFromElementByCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExecuteExtractAttributeFromElementByCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExecuteExtractAttributeFromElementByCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExecuteExtractAttributeFromElementByCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExecuteExtractAttributeFromElementByCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExecuteExtractAttributeFromElementByCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExecuteExtractAttributeFromElementByCondition could not complete the requested XML operation.", exception);
        }
    }
}