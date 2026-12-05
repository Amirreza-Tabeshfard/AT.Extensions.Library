using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendCommentExtensions
    {
    public static XElement AppendComment(this XDocument source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this XElement source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this XNode source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this XContainer source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this XmlDocument source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this XmlElement source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this XmlNode source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this string source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this StringBuilder source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this char[] source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this byte[] source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this Stream source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this MemoryStream source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this TextReader source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this FileInfo source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this Uri source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this HttpResponseMessage source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this HttpContent source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this DirectoryInfo source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this JsonDocument source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    public static XElement AppendComment(this object source, string text)
        {
        return AppendCommentPrivate(source, text);
    }

    private static XElement AppendCommentPrivate(object? __xmlSource, string text)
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
            ArgumentNullException.ThrowIfNull(text); source.Add(new XComment(text)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendComment could not complete the requested XML operation.", exception);
        }
    }
}