using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendCommentWithCDATAExtensions
    {
    public static XElement AppendCommentWithCDATA(this XDocument source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this XElement source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this XNode source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this XContainer source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this XmlDocument source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this XmlElement source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this XmlNode source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this string source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this StringBuilder source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this char[] source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this byte[] source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this Stream source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this MemoryStream source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this TextReader source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this FileInfo source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this Uri source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this HttpResponseMessage source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this HttpContent source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this DirectoryInfo source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this JsonDocument source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    public static XElement AppendCommentWithCDATA(this object source, string commentText, string cdataText)
        {
        return AppendCommentWithCDATAPrivate(source, commentText, cdataText);
    }

    private static XElement AppendCommentWithCDATAPrivate(object? __xmlSource, string commentText, string cdataText)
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
            ArgumentNullException.ThrowIfNull(commentText); ArgumentNullException.ThrowIfNull(cdataText); source.Add(new XComment(commentText), new XCData(cdataText)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendCommentWithCDATA was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendCommentWithCDATA is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendCommentWithCDATA.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendCommentWithCDATA.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendCommentWithCDATA.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendCommentWithCDATA completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendCommentWithCDATA.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendCommentWithCDATA could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendCommentWithCDATA could not complete the requested XML operation.", exception);
        }
    }
}