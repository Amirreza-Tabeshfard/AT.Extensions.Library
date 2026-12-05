using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceElementTextIfAttributeMatchesExtensions
    {
    public static XDocument ReplaceElementTextIfAttributeMatches(this XDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this XElement source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this XNode source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this XContainer source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this XmlDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this XmlElement source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this XmlNode source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this string source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this StringBuilder source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this char[] source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this byte[] source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this Stream source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this MemoryStream source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this TextReader source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this FileInfo source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this Uri source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this HttpResponseMessage source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this HttpContent source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this DirectoryInfo source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this JsonDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextIfAttributeMatches(this object source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementTextIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    private static XDocument ReplaceElementTextIfAttributeMatchesPrivate(object? __xmlSource, string attributeName, string oldValue, string newValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
                foreach (var element in source.Descendants().Where(__LocalFunction0).ToList())
            element.Value = newValue;
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && string.Equals(e.Attribute(attributeName)?.Value, oldValue, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceElementTextIfAttributeMatches was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceElementTextIfAttributeMatches is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceElementTextIfAttributeMatches.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceElementTextIfAttributeMatches.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceElementTextIfAttributeMatches.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceElementTextIfAttributeMatches completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceElementTextIfAttributeMatches.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceElementTextIfAttributeMatches could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceElementTextIfAttributeMatches could not complete the requested XML operation.", exception);
        }
    }
}