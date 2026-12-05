using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ReadElementsFromStreamExtensions
    {
    public static List<XElement> ReadElementsFromStream(this object source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this XDocument source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this XElement source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this XNode source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this XContainer source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this XmlDocument source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this XmlElement source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this XmlNode source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this string source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this StringBuilder source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this char[] source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this byte[] source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this Stream source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this MemoryStream source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this TextReader source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this FileInfo source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this DirectoryInfo source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this Uri source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this HttpResponseMessage source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this HttpContent source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this JsonDocument source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    public static List<XElement> ReadElementsFromStream(this IEnumerable<XElement> source)
        {
        return ReadElementsFromStreamPrivate(source);
    }

    private static List<XElement> ReadElementsFromStreamPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).Select(__LocalFunction0).ToList();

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
            throw new InvalidOperationException("A required argument for ReadElementsFromStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReadElementsFromStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReadElementsFromStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReadElementsFromStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReadElementsFromStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReadElementsFromStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReadElementsFromStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReadElementsFromStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReadElementsFromStream could not complete the requested XML operation.", exception);
        }
    }
}