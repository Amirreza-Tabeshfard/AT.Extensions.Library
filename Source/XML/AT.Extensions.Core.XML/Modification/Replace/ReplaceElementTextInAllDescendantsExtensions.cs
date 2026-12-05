using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceElementTextInAllDescendantsExtensions
    {
    public static XDocument ReplaceElementTextInAllDescendants(this XDocument source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this XElement source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this XNode source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this XContainer source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this XmlDocument source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this XmlElement source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this XmlNode source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this string source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this StringBuilder source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this char[] source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this byte[] source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this Stream source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this MemoryStream source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this TextReader source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this FileInfo source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this Uri source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this HttpResponseMessage source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this HttpContent source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this DirectoryInfo source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this JsonDocument source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceElementTextInAllDescendants(this object source, string oldValue, string newValue)
        {
        return ReplaceElementTextInAllDescendantsPrivate(source, oldValue, newValue);
    }

    private static XDocument ReplaceElementTextInAllDescendantsPrivate(object? __xmlSource, string oldValue, string newValue)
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
            throw new InvalidOperationException("A required argument for ReplaceElementTextInAllDescendants was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceElementTextInAllDescendants is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceElementTextInAllDescendants.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceElementTextInAllDescendants.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceElementTextInAllDescendants.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceElementTextInAllDescendants completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceElementTextInAllDescendants.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceElementTextInAllDescendants could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceElementTextInAllDescendants could not complete the requested XML operation.", exception);
        }
    }
}