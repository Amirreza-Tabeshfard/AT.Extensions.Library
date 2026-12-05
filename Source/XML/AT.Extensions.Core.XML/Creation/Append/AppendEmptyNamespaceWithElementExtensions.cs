using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendEmptyNamespaceWithElementExtensions
    {
    public static XElement AppendEmptyNamespaceWithElement(this XDocument source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this XElement source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this XNode source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this XContainer source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this XmlDocument source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this XmlElement source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this XmlNode source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this string source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this StringBuilder source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this char[] source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this byte[] source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this Stream source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this MemoryStream source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this TextReader source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this FileInfo source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this Uri source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this HttpResponseMessage source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this HttpContent source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this DirectoryInfo source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this JsonDocument source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyNamespaceWithElement(this object source, string elementName)
        {
        return AppendEmptyNamespaceWithElementPrivate(source, elementName);
    }

    private static XElement AppendEmptyNamespaceWithElementPrivate(object? __xmlSource, string elementName)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); source.Add(new XElement(XNamespace.None + elementName)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendEmptyNamespaceWithElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendEmptyNamespaceWithElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendEmptyNamespaceWithElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendEmptyNamespaceWithElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendEmptyNamespaceWithElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendEmptyNamespaceWithElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendEmptyNamespaceWithElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendEmptyNamespaceWithElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendEmptyNamespaceWithElement could not complete the requested XML operation.", exception);
        }
    }
}