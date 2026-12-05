using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ConvertElementsToListExtensions
    {
    public static List<XElement> ConvertElementsToList(this XDocument source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this XElement source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this XNode source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this XContainer source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this XmlDocument source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this XmlElement source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this XmlNode source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this string source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this StringBuilder source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this char[] source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this byte[] source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this Stream source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this MemoryStream source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this TextReader source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this FileInfo source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this Uri source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this HttpResponseMessage source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this HttpContent source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this DirectoryInfo source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this JsonDocument source)
        {
        return ConvertElementsToListPrivate(source);
    }

    public static List<XElement> ConvertElementsToList(this object source)
        {
        return ConvertElementsToListPrivate(source);
    }

    private static List<XElement> ConvertElementsToListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).ToList();

            XElement __LocalFunction0(XElement e)
                {
            return new XElement(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertElementsToList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertElementsToList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertElementsToList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertElementsToList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertElementsToList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertElementsToList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertElementsToList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertElementsToList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertElementsToList could not complete the requested XML operation.", exception);
        }
    }
}