using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameCommentExtensions
    {
    public static XDocument RenameComment(this XDocument source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this XElement source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this XNode source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this XContainer source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this XmlDocument source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this XmlElement source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this XmlNode source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this string source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this StringBuilder source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this char[] source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this byte[] source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this Stream source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this MemoryStream source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this TextReader source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this FileInfo source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this Uri source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this HttpResponseMessage source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this HttpContent source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this DirectoryInfo source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this JsonDocument source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    public static XDocument RenameComment(this object source, string oldText, string newText)
        {
        return RenameCommentPrivate(source, oldText, newText);
    }

    private static XDocument RenameCommentPrivate(object? __xmlSource, string oldText, string newText)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(oldText); ArgumentNullException.ThrowIfNull(newText); foreach (var comment in source.DescendantNodes().OfType<XComment>().Where(__LocalFunction0).ToList()) comment.ReplaceWith(new XComment(newText)); return source;

            Boolean __LocalFunction0(XComment c)
                {
            return c.Value == oldText;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameComment could not complete the requested XML operation.", exception);
        }
    }
}