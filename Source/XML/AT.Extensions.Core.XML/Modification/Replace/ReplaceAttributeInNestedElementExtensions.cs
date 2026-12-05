using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceAttributeInNestedElementExtensions
    {
    public static XDocument ReplaceAttributeInNestedElement(this XDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this XElement source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this XNode source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this XContainer source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this XmlDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this XmlElement source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this XmlNode source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this string source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this StringBuilder source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this char[] source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this byte[] source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this Stream source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this MemoryStream source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this TextReader source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this FileInfo source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this Uri source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this HttpResponseMessage source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this HttpContent source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this DirectoryInfo source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this JsonDocument source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    public static XDocument ReplaceAttributeInNestedElement(this object source, string attributeName, string oldValue, string newValue)
        {
        return ReplaceAttributeInNestedElementPrivate(source, attributeName, oldValue, newValue);
    }

    private static XDocument ReplaceAttributeInNestedElementPrivate(object? __xmlSource, string attributeName, string oldValue, string newValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var attributes = source.Descendants().Attributes(attributeName).Where(__LocalFunction0).ToList();
            foreach (var attribute in attributes) attribute.Value = attribute.Value.Replace(oldValue, newValue, StringComparison.Ordinal);
            return source;

            Boolean __LocalFunction0(XAttribute a)
                {
            return a.Value.Contains(oldValue, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceAttributeInNestedElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceAttributeInNestedElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceAttributeInNestedElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceAttributeInNestedElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceAttributeInNestedElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceAttributeInNestedElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceAttributeInNestedElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceAttributeInNestedElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceAttributeInNestedElement could not complete the requested XML operation.", exception);
        }
    }
}