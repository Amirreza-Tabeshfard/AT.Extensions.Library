using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementWithAttributeExtensions
    {
    public static XElement? ExtractElementWithAttribute(this XDocument source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this XElement source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this XNode source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this XContainer source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this XmlDocument source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this XmlElement source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this XmlNode source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this string source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this StringBuilder source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this char[] source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this byte[] source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this Stream source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this MemoryStream source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this TextReader source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this FileInfo source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this Uri source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this HttpResponseMessage source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this HttpContent source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this DirectoryInfo source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this JsonDocument source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    public static XElement? ExtractElementWithAttribute(this object source, string attributeName)
        {
        return ExtractElementWithAttributePrivate(source, attributeName);
    }

    private static XElement? ExtractElementWithAttributePrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).FirstOrDefault();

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
            throw new InvalidOperationException("A required argument for ExtractElementWithAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementWithAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementWithAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementWithAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementWithAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementWithAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementWithAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementWithAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementWithAttribute could not complete the requested XML operation.", exception);
        }
    }
}