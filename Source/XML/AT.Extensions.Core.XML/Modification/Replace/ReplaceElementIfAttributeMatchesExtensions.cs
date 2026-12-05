using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceElementIfAttributeMatchesExtensions
    {
    public static XDocument ReplaceElementIfAttributeMatches(this XDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this XElement source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this XNode source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this XContainer source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this XmlDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this XmlElement source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this XmlNode source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this string source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this StringBuilder source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this char[] source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this byte[] source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this Stream source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this MemoryStream source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this TextReader source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this FileInfo source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this Uri source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this HttpResponseMessage source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this HttpContent source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this DirectoryInfo source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this JsonDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfAttributeMatches(this object source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceElementIfAttributeMatchesPrivate(source, attributeName, oldValue, newValue);
    }

    private static XDocument ReplaceElementIfAttributeMatchesPrivate(object? __xmlSource, string attributeName, string oldValue, string newValue)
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
            throw new InvalidOperationException("A required argument for ReplaceElementIfAttributeMatches was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceElementIfAttributeMatches is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceElementIfAttributeMatches.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceElementIfAttributeMatches.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceElementIfAttributeMatches.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceElementIfAttributeMatches completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceElementIfAttributeMatches.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceElementIfAttributeMatches could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceElementIfAttributeMatches could not complete the requested XML operation.", exception);
        }
    }
}