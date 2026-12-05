using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementsByConditionExtensions
    {
    public static IEnumerable<XElement> ExtractElementsByCondition(this XDocument source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this XElement source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this XNode source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this XContainer source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this XmlElement source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this XmlNode source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this string source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this char[] source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this byte[] source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this Stream source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this TextReader source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this FileInfo source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this Uri source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this HttpContent source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractElementsByCondition(this object source, Func<XElement, bool> predicate)
        {
        return ExtractElementsByConditionPrivate(source, predicate);
    }

    private static IEnumerable<XElement> ExtractElementsByConditionPrivate(object? __xmlSource, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(predicate);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementsByCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementsByCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementsByCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementsByCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementsByCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementsByCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementsByCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementsByCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementsByCondition could not complete the requested XML operation.", exception);
        }
    }
}