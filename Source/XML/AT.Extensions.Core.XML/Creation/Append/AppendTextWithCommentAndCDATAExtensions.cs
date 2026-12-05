using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Append;

public static class AppendTextWithCommentAndCDATAExtensions
    {
    public static XElement AppendTextWithCommentAndCDATA(this XDocument source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this XElement source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this XNode source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this XContainer source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this XmlDocument source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this XmlElement source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this XmlNode source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this string source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this StringBuilder source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this char[] source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this byte[] source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this Stream source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this MemoryStream source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this TextReader source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this FileInfo source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this Uri source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this HttpResponseMessage source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this HttpContent source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this DirectoryInfo source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this JsonDocument source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    public static XElement AppendTextWithCommentAndCDATA(this object source, string text, string commentText, string cdataText)
        {
        return AppendTextWithCommentAndCDATAPrivate(source, text, commentText, cdataText);
    }

    private static XElement AppendTextWithCommentAndCDATAPrivate(object? __xmlSource, string text, string commentText, string cdataText)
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
            ArgumentNullException.ThrowIfNull(text); ArgumentNullException.ThrowIfNull(commentText); ArgumentNullException.ThrowIfNull(cdataText); source.Add(new XText(text), new XComment(commentText), new XCData(cdataText)); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendTextWithCommentAndCDATA was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendTextWithCommentAndCDATA is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendTextWithCommentAndCDATA.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendTextWithCommentAndCDATA.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendTextWithCommentAndCDATA.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendTextWithCommentAndCDATA completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendTextWithCommentAndCDATA.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendTextWithCommentAndCDATA could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendTextWithCommentAndCDATA could not complete the requested XML operation.", exception);
        }
    }
}