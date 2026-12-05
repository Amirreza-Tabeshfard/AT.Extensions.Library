using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ReadElementsFromTextExtensions
    {
    public static List<XElement> ReadElementsFromText(this object source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this XDocument source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this XElement source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this XNode source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this XContainer source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this XmlDocument source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this XmlElement source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this XmlNode source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this string source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this StringBuilder source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this char[] source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this byte[] source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this Stream source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this MemoryStream source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this TextReader source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this FileInfo source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this DirectoryInfo source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this Uri source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this HttpResponseMessage source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this HttpContent source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this JsonDocument source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    public static List<XElement> ReadElementsFromText(this IEnumerable<XElement> source)
        {
        return ReadElementsFromTextPrivate(source);
    }

    private static List<XElement> ReadElementsFromTextPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ReadElementsFromText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReadElementsFromText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReadElementsFromText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReadElementsFromText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReadElementsFromText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReadElementsFromText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReadElementsFromText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReadElementsFromText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReadElementsFromText could not complete the requested XML operation.", exception);
        }
    }
}