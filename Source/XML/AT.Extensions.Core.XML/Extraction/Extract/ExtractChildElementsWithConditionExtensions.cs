using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractChildElementsWithConditionExtensions
    {
    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this XDocument source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this XElement source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this XNode source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this XContainer source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this XmlElement source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this XmlNode source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this string source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this char[] source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this byte[] source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this Stream source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this TextReader source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this FileInfo source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this Uri source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this HttpContent source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> ExtractChildElementsWithCondition(this object source, Func<XElement, bool> predicate)
        {
        return ExtractChildElementsWithConditionPrivate(source, predicate);
    }

    private static IEnumerable<XElement> ExtractChildElementsWithConditionPrivate(object? __xmlSource, Func<XElement, bool> predicate)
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
            throw new InvalidOperationException("A required argument for ExtractChildElementsWithCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractChildElementsWithCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractChildElementsWithCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractChildElementsWithCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractChildElementsWithCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractChildElementsWithCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractChildElementsWithCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractChildElementsWithCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractChildElementsWithCondition could not complete the requested XML operation.", exception);
        }
    }
}