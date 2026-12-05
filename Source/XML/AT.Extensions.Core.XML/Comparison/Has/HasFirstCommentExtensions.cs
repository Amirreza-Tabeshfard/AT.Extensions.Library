using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasFirstCommentExtensions
    {
    public static bool HasFirstComment(this XDocument source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this XElement source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this XNode source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this XContainer source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this XmlDocument source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this XmlElement source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this XmlNode source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this string source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this StringBuilder source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this char[] source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this byte[] source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this Stream source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this MemoryStream source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this TextReader source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this FileInfo source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this Uri source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this HttpResponseMessage source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this HttpContent source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this DirectoryInfo source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this JsonDocument source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    public static bool HasFirstComment(this object source, string? value = null)
        {
        return HasFirstCommentPrivate(source, value);
    }

    private static bool HasFirstCommentPrivate(object? __xmlSource, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var first = source.DescendantNodes().OfType<XComment>().FirstOrDefault(); return first is not null && (value is null || first.Value == value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasFirstComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasFirstComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasFirstComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasFirstComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasFirstComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasFirstComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasFirstComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasFirstComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasFirstComment could not complete the requested XML operation.", exception);
        }
    }
}