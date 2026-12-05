using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ReadElementsFromFileExtensions
    {
    public static List<XElement> ReadElementsFromFile(this object source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this XDocument source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this XElement source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this XNode source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this XContainer source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this XmlDocument source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this XmlElement source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this XmlNode source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this string source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this StringBuilder source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this char[] source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this byte[] source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this Stream source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this MemoryStream source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this TextReader source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this FileInfo source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this DirectoryInfo source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this Uri source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this HttpResponseMessage source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this HttpContent source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this JsonDocument source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    public static List<XElement> ReadElementsFromFile(this IEnumerable<XElement> source)
        {
        return ReadElementsFromFilePrivate(source);
    }

    private static List<XElement> ReadElementsFromFilePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ReadElementsFromFile was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReadElementsFromFile is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReadElementsFromFile.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReadElementsFromFile.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReadElementsFromFile.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReadElementsFromFile completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReadElementsFromFile.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReadElementsFromFile could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReadElementsFromFile could not complete the requested XML operation.", exception);
        }
    }
}