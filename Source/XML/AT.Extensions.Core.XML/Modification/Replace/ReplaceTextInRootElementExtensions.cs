using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceTextInRootElementExtensions
    {
    public static XDocument ReplaceTextInRootElement(this XDocument source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this XElement source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this XNode source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this XContainer source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this XmlDocument source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this XmlElement source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this XmlNode source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this string source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this StringBuilder source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this char[] source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this byte[] source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this Stream source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this MemoryStream source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this TextReader source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this FileInfo source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this Uri source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this HttpResponseMessage source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this HttpContent source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this DirectoryInfo source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this JsonDocument source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInRootElement(this object source, string oldValue, string newValue)
        {
        return ReplaceTextInRootElementPrivate(source, oldValue, newValue);
    }

    private static XDocument ReplaceTextInRootElementPrivate(object? __xmlSource, string oldValue, string newValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (source.Root is { HasElements: false } root && root.Value.Contains(oldValue, StringComparison.Ordinal)) root.Value = root.Value.Replace(oldValue, newValue, StringComparison.Ordinal);
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceTextInRootElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceTextInRootElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceTextInRootElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceTextInRootElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceTextInRootElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceTextInRootElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceTextInRootElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceTextInRootElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceTextInRootElement could not complete the requested XML operation.", exception);
        }
    }
}