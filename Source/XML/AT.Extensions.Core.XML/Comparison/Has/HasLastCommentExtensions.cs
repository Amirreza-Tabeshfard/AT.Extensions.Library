using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasLastCommentExtensions
    {
    public static bool HasLastComment(this XDocument source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this XElement source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this XNode source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this XContainer source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this XmlDocument source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this XmlElement source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this XmlNode source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this string source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this StringBuilder source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this char[] source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this byte[] source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this Stream source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this MemoryStream source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this TextReader source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this FileInfo source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this Uri source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this HttpResponseMessage source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this HttpContent source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this DirectoryInfo source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this JsonDocument source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    public static bool HasLastComment(this object source, string? value = null)
        {
        return HasLastCommentPrivate(source, value);
    }

    private static bool HasLastCommentPrivate(object? __xmlSource, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var last = source.DescendantNodes().OfType<XComment>().LastOrDefault(); return last is not null && (value is null || last.Value == value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasLastComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasLastComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasLastComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasLastComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasLastComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasLastComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasLastComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasLastComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasLastComment could not complete the requested XML operation.", exception);
        }
    }
}