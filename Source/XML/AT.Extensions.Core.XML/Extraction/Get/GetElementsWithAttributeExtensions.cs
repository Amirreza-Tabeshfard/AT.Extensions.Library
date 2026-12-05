using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementsWithAttributeExtensions
    {
    public static IEnumerable<XElement> GetElementsWithAttribute(this XDocument source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this XElement source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this XNode source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this XContainer source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this XmlDocument source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this XmlElement source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this XmlNode source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this string source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this StringBuilder source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this char[] source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this byte[] source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this Stream source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this MemoryStream source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this TextReader source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this FileInfo source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this Uri source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this HttpResponseMessage source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this HttpContent source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this DirectoryInfo source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this JsonDocument source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GetElementsWithAttribute(this object source, string attributeName)
        {
        return GetElementsWithAttributePrivate(source, attributeName);
    }

    private static IEnumerable<XElement> GetElementsWithAttributePrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(attributeName)); return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementsWithAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementsWithAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementsWithAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementsWithAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementsWithAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementsWithAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementsWithAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementsWithAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementsWithAttribute could not complete the requested XML operation.", exception);
        }
    }
}