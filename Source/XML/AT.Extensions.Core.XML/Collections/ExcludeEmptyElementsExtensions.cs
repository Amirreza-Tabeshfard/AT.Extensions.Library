using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ExcludeEmptyElementsExtensions
    {
    public static IEnumerable<XElement> ExcludeEmptyElements(this XDocument source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this XElement source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this XNode source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this XContainer source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this XmlDocument source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this XmlElement source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this XmlNode source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this string source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this StringBuilder source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this char[] source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this byte[] source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this Stream source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this MemoryStream source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this TextReader source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this FileInfo source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this Uri source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this HttpResponseMessage source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this HttpContent source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this DirectoryInfo source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this JsonDocument source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExcludeEmptyElements(this object source)
        {
        return ExcludeEmptyElementsPrivate(source);
    }

    private static IEnumerable<XElement> ExcludeEmptyElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && string.IsNullOrWhiteSpace(e.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExcludeEmptyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExcludeEmptyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExcludeEmptyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExcludeEmptyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExcludeEmptyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExcludeEmptyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExcludeEmptyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExcludeEmptyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExcludeEmptyElements could not complete the requested XML operation.", exception);
        }
    }
}