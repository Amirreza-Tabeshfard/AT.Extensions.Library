using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementAttributesExtensions
    {
    public static IEnumerable<XAttribute> GetElementAttributes(this XDocument source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this XElement source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this XNode source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this XContainer source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this XmlDocument source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this XmlElement source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this XmlNode source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this string source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this StringBuilder source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this char[] source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this byte[] source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this Stream source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this MemoryStream source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this TextReader source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this FileInfo source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this Uri source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this HttpResponseMessage source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this HttpContent source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this DirectoryInfo source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this JsonDocument source)
        {
        return GetElementAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> GetElementAttributes(this object source)
        {
        return GetElementAttributesPrivate(source);
    }

    private static IEnumerable<XAttribute> GetElementAttributesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetElementAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementAttributes could not complete the requested XML operation.", exception);
        }
    }
}