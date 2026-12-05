using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendEmptyNamespaceExtensions
    {
    public static XElement AppendEmptyNamespace(this XDocument source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this XElement source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this XNode source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this XContainer source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this XmlDocument source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this XmlElement source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this XmlNode source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this string source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this StringBuilder source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this char[] source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this byte[] source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this Stream source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this MemoryStream source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this TextReader source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this FileInfo source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this Uri source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this HttpResponseMessage source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this HttpContent source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this DirectoryInfo source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this JsonDocument source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    public static XElement AppendEmptyNamespace(this object source)
        {
        return AppendEmptyNamespacePrivate(source);
    }

    private static XElement AppendEmptyNamespacePrivate(object? __xmlSource)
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
            source.SetAttributeValue("xmlns", string.Empty); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendEmptyNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendEmptyNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendEmptyNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendEmptyNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendEmptyNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendEmptyNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendEmptyNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendEmptyNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendEmptyNamespace could not complete the requested XML operation.", exception);
        }
    }
}