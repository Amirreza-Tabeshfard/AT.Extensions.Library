using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceElementTextExtensions
    {
    public static XDocument ReplaceElementText(this XDocument source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this XElement source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this XNode source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this XContainer source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this XmlDocument source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this XmlElement source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this XmlNode source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this string source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this StringBuilder source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this char[] source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this byte[] source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this Stream source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this MemoryStream source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this TextReader source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this FileInfo source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this Uri source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this HttpResponseMessage source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this HttpContent source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this DirectoryInfo source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this JsonDocument source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementText(this object source, string oldValue, string newValue)
        {
        return ReplaceElementTextPrivate(source, oldValue, newValue);
    }

    private static XDocument ReplaceElementTextPrivate(object? __xmlSource, string oldValue, string newValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
                foreach (var element in source.Descendants().Where(__LocalFunction0).ToList())
            element.Value = element.Value.Replace(oldValue, newValue, StringComparison.Ordinal);
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && e.Value.Contains(oldValue, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceElementText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceElementText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceElementText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceElementText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceElementText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceElementText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceElementText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceElementText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceElementText could not complete the requested XML operation.", exception);
        }
    }
}