using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceElementIfValueMatchesExtensions
    {
    public static XDocument ReplaceElementIfValueMatches(this XDocument source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this XElement source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this XNode source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this XContainer source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this XmlDocument source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this XmlElement source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this XmlNode source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this string source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this StringBuilder source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this char[] source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this byte[] source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this Stream source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this MemoryStream source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this TextReader source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this FileInfo source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this Uri source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this HttpResponseMessage source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this HttpContent source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this DirectoryInfo source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this JsonDocument source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementIfValueMatches(this object source, string oldValue, string newValue)
        {
        return ReplaceElementIfValueMatchesPrivate(source, oldValue, newValue);
    }

    private static XDocument ReplaceElementIfValueMatchesPrivate(object? __xmlSource, string oldValue, string newValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Value = newValue;
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && string.Equals(e.Value, oldValue, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceElementIfValueMatches was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceElementIfValueMatches is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceElementIfValueMatches.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceElementIfValueMatches.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceElementIfValueMatches.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceElementIfValueMatches completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceElementIfValueMatches.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceElementIfValueMatches could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceElementIfValueMatches could not complete the requested XML operation.", exception);
        }
    }
}