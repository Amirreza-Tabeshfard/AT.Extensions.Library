using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementByConditionExtensions
    {
    public static XElement? ExtractElementByCondition(this XDocument source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this XElement source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this XNode source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this XContainer source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this XmlElement source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this XmlNode source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this string source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this char[] source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this byte[] source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this Stream source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this TextReader source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this FileInfo source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this Uri source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this HttpContent source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    public static XElement? ExtractElementByCondition(this object source, Func<XElement, bool> predicate)
        {
        return ExtractElementByConditionPrivate(source, predicate);
    }

    private static XElement? ExtractElementByConditionPrivate(object? __xmlSource, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(predicate).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementByCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementByCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementByCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementByCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementByCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementByCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementByCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementByCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementByCondition could not complete the requested XML operation.", exception);
        }
    }
}