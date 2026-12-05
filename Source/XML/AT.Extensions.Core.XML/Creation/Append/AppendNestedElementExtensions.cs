using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendNestedElementExtensions
    {
    public static XElement AppendNestedElement(this XDocument source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this XElement source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this XNode source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this XContainer source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this XmlDocument source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this XmlElement source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this XmlNode source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this string source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this StringBuilder source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this char[] source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this byte[] source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this Stream source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this MemoryStream source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this TextReader source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this FileInfo source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this Uri source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this HttpResponseMessage source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this HttpContent source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this DirectoryInfo source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this JsonDocument source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    public static XElement AppendNestedElement(this object source, string parentName, string childName, string? value = null)
        {
        return AppendNestedElementPrivate(source, parentName, childName, value);
    }

    private static XElement AppendNestedElementPrivate(object? __xmlSource, string parentName, string childName, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(parentName)) throw new ArgumentException("A non-empty value is required.", nameof(parentName)); if (string.IsNullOrWhiteSpace(childName)) throw new ArgumentException("A non-empty value is required.", nameof(childName)); source.Add(new XElement(source.Name.Namespace + parentName, new XElement(source.Name.Namespace + childName, value))); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendNestedElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendNestedElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendNestedElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendNestedElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendNestedElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendNestedElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendNestedElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendNestedElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendNestedElement could not complete the requested XML operation.", exception);
        }
    }
}