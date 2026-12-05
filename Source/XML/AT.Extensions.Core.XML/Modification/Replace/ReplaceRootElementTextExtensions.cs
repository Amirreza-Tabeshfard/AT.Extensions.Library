using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceRootElementTextExtensions
    {
    public static XDocument ReplaceRootElementText(this XDocument source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this XElement source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this XNode source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this XContainer source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this XmlDocument source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this XmlElement source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this XmlNode source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this string source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this StringBuilder source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this char[] source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this byte[] source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this Stream source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this MemoryStream source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this TextReader source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this FileInfo source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this Uri source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this HttpResponseMessage source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this HttpContent source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this DirectoryInfo source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this JsonDocument source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceRootElementText(this object source, string oldValue, string newValue)
        {
        return ReplaceRootElementTextPrivate(source, oldValue, newValue);
    }

    private static XDocument ReplaceRootElementTextPrivate(object? __xmlSource, string oldValue, string newValue)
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
            throw new InvalidOperationException("A required argument for ReplaceRootElementText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceRootElementText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceRootElementText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceRootElementText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceRootElementText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceRootElementText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceRootElementText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceRootElementText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceRootElementText could not complete the requested XML operation.", exception);
        }
    }
}