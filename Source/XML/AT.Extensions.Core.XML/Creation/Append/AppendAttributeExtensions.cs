using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendAttributeExtensions
    {
    public static XElement AppendAttribute(this XDocument source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this XElement source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this XNode source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this XContainer source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this XmlDocument source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this XmlElement source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this XmlNode source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this string source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this StringBuilder source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this char[] source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this byte[] source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this Stream source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this MemoryStream source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this TextReader source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this FileInfo source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this Uri source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this HttpResponseMessage source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this HttpContent source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this DirectoryInfo source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this JsonDocument source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    public static XElement AppendAttribute(this object source, string attributeName, string value)
        {
        return AppendAttributePrivate(source, attributeName, value);
    }

    private static XElement AppendAttributePrivate(object? __xmlSource, string attributeName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(attributeName)) throw new ArgumentException("A non-empty value is required.", nameof(attributeName)); ArgumentNullException.ThrowIfNull(value); source.SetAttributeValue(attributeName, value); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendAttribute could not complete the requested XML operation.", exception);
        }
    }
}