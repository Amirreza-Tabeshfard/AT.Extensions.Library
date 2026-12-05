using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceElementInParentExtensions
    {
    public static XDocument ReplaceElementInParent(this XDocument source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this XElement source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this XNode source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this XContainer source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this XmlDocument source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this XmlElement source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this XmlNode source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this string source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this StringBuilder source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this char[] source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this byte[] source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this Stream source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this MemoryStream source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this TextReader source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this FileInfo source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this Uri source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this HttpResponseMessage source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this HttpContent source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this DirectoryInfo source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this JsonDocument source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementInParent(this object source, string oldValue, string newValue)
        {
        return ReplaceElementInParentPrivate(source, oldValue, newValue);
    }

    private static XDocument ReplaceElementInParentPrivate(object? __xmlSource, string oldValue, string newValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Value = element.Value.Replace(oldValue, newValue, StringComparison.Ordinal);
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
            throw new InvalidOperationException("A required argument for ReplaceElementInParent was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceElementInParent is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceElementInParent.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceElementInParent.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceElementInParent.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceElementInParent completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceElementInParent.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceElementInParent could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceElementInParent could not complete the requested XML operation.", exception);
        }
    }
}