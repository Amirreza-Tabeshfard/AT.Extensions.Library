using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextNodeExtensions
    {
    public static XElement AppendTextNode(this XDocument source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this XElement source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this XNode source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this XContainer source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this XmlDocument source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this XmlElement source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this XmlNode source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this string source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this StringBuilder source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this char[] source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this byte[] source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this Stream source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this MemoryStream source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this TextReader source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this FileInfo source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this Uri source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this HttpResponseMessage source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this HttpContent source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this DirectoryInfo source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this JsonDocument source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    public static XElement AppendTextNode(this object source, string text)
        {
        return AppendTextNodePrivate(source, text);
    }

    private static XElement AppendTextNodePrivate(object? __xmlSource, string text)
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
            ArgumentNullException.ThrowIfNull(text); source.Add(new XText(text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextNode could not complete the requested XML operation.", exception);
        }
    }
}