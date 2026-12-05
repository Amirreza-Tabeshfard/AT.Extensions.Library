using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendEmptyElementExtensions
    {
    public static XElement AppendEmptyElement(this XDocument source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this XElement source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this XNode source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this XContainer source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this XmlDocument source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this XmlElement source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this XmlNode source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this string source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this StringBuilder source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this char[] source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this byte[] source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this Stream source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this MemoryStream source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this TextReader source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this FileInfo source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this Uri source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this HttpResponseMessage source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this HttpContent source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this DirectoryInfo source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this JsonDocument source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    public static XElement AppendEmptyElement(this object source, string elementName)
        {
        return AppendEmptyElementPrivate(source, elementName);
    }

    private static XElement AppendEmptyElementPrivate(object? __xmlSource, string elementName)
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
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); source.Add(new XElement(source.Name.Namespace + elementName)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendEmptyElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendEmptyElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendEmptyElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendEmptyElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendEmptyElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendEmptyElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendEmptyElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendEmptyElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendEmptyElement could not complete the requested XML operation.", exception);
        }
    }
}