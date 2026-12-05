using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SplitElementsByConditionExtensions
    {
    public static IEnumerable<XElement> SplitElementsByCondition(this XDocument source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this XElement source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this XNode source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this XContainer source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this XmlDocument source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this XmlElement source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this XmlNode source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this string source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this StringBuilder source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this char[] source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this byte[] source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this Stream source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this MemoryStream source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this TextReader source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this FileInfo source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this Uri source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this HttpResponseMessage source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this HttpContent source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this DirectoryInfo source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this JsonDocument source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    public static IEnumerable<XElement> SplitElementsByCondition(this object source)
        {
        return SplitElementsByConditionPrivate(source);
    }

    private static IEnumerable<XElement> SplitElementsByConditionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for SplitElementsByCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SplitElementsByCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SplitElementsByCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SplitElementsByCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SplitElementsByCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SplitElementsByCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SplitElementsByCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SplitElementsByCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SplitElementsByCondition could not complete the requested XML operation.", exception);
        }
    }
}