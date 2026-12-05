using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementsByTextExtensions
    {
    public static IEnumerable<XElement> ExtractElementsByText(this XDocument source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this XElement source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this XNode source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this XContainer source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this XmlDocument source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this XmlElement source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this XmlNode source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this string source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this StringBuilder source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this char[] source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this byte[] source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this Stream source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this MemoryStream source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this TextReader source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this FileInfo source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this Uri source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this HttpResponseMessage source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this HttpContent source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this DirectoryInfo source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this JsonDocument source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    public static IEnumerable<XElement> ExtractElementsByText(this object source, string value)
        {
        return ExtractElementsByTextPrivate(source, value);
    }

    private static IEnumerable<XElement> ExtractElementsByTextPrivate(object? __xmlSource, string value)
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
            return e.Value.Contains(value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementsByText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementsByText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementsByText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementsByText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementsByText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementsByText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementsByText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementsByText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementsByText could not complete the requested XML operation.", exception);
        }
    }
}