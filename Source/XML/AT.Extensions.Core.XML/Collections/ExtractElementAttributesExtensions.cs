using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ExtractElementAttributesExtensions
    {
    public static IEnumerable<XAttribute> ExtractElementAttributes(this XDocument source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this XElement source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this XNode source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this XContainer source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this XmlDocument source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this XmlElement source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this XmlNode source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this string source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this StringBuilder source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this char[] source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this byte[] source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this Stream source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this MemoryStream source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this TextReader source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this FileInfo source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this Uri source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this HttpResponseMessage source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this HttpContent source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this DirectoryInfo source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this JsonDocument source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ExtractElementAttributes(this object source)
        {
        return ExtractElementAttributesPrivate(source);
    }

    private static IEnumerable<XAttribute> ExtractElementAttributesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0);

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementAttributes could not complete the requested XML operation.", exception);
        }
    }
}