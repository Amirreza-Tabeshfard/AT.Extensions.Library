using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementsDeepCopyExtensions
    {
    public static IEnumerable<XElement> GetElementsDeepCopy(this XDocument source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this XElement source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this XNode source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this XContainer source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this XmlDocument source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this XmlElement source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this XmlNode source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this string source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this StringBuilder source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this char[] source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this byte[] source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this Stream source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this MemoryStream source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this TextReader source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this FileInfo source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this Uri source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this HttpResponseMessage source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this HttpContent source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this DirectoryInfo source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this JsonDocument source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    public static IEnumerable<XElement> GetElementsDeepCopy(this object source)
        {
        return GetElementsDeepCopyPrivate(source);
    }

    private static IEnumerable<XElement> GetElementsDeepCopyPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetElementsDeepCopy was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementsDeepCopy is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementsDeepCopy.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementsDeepCopy.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementsDeepCopy.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementsDeepCopy completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementsDeepCopy.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementsDeepCopy could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementsDeepCopy could not complete the requested XML operation.", exception);
        }
    }
}