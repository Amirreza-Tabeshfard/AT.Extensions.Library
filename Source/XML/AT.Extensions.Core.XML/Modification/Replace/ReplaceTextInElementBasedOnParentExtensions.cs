using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceTextInElementBasedOnParentExtensions
    {
    public static XDocument ReplaceTextInElementBasedOnParent(this XDocument source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this XElement source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this XNode source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this XContainer source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this XmlDocument source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this XmlElement source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this XmlNode source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this string source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this StringBuilder source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this char[] source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this byte[] source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this Stream source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this MemoryStream source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this TextReader source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this FileInfo source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this Uri source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this HttpResponseMessage source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this HttpContent source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this DirectoryInfo source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this JsonDocument source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceTextInElementBasedOnParent(this object source, string oldValue, string newValue)
        {
        return ReplaceTextInElementBasedOnParentPrivate(source, oldValue, newValue);
    }

    private static XDocument ReplaceTextInElementBasedOnParentPrivate(object? __xmlSource, string oldValue, string newValue)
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
            throw new InvalidOperationException("A required argument for ReplaceTextInElementBasedOnParent was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceTextInElementBasedOnParent is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceTextInElementBasedOnParent.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceTextInElementBasedOnParent.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceTextInElementBasedOnParent.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceTextInElementBasedOnParent completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceTextInElementBasedOnParent.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceTextInElementBasedOnParent could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceTextInElementBasedOnParent could not complete the requested XML operation.", exception);
        }
    }
}