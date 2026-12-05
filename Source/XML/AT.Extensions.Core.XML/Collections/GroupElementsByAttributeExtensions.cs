using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GroupElementsByAttributeExtensions
    {
    public static IEnumerable<XElement> GroupElementsByAttribute(this XDocument source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this XElement source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this XNode source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this XContainer source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this XmlDocument source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this XmlElement source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this XmlNode source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this string source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this StringBuilder source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this char[] source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this byte[] source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this Stream source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this MemoryStream source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this TextReader source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this FileInfo source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this Uri source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this HttpResponseMessage source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this HttpContent source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this DirectoryInfo source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this JsonDocument source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> GroupElementsByAttribute(this object source, string attributeName)
        {
        return GroupElementsByAttributePrivate(source, attributeName);
    }

    private static IEnumerable<XElement> GroupElementsByAttributePrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source) .Where(__LocalFunction0);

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
            throw new InvalidOperationException("A required argument for GroupElementsByAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GroupElementsByAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GroupElementsByAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GroupElementsByAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GroupElementsByAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GroupElementsByAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GroupElementsByAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GroupElementsByAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GroupElementsByAttribute could not complete the requested XML operation.", exception);
        }
    }
}