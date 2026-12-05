using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSortedCommentsExtensions
    {
    public static bool HasSortedComments(this XDocument source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this XElement source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this XNode source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this XContainer source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this XmlDocument source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this XmlElement source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this XmlNode source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this string source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this StringBuilder source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this char[] source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this byte[] source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this Stream source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this MemoryStream source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this TextReader source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this FileInfo source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this Uri source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this HttpResponseMessage source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this HttpContent source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this DirectoryInfo source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this JsonDocument source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    public static bool HasSortedComments(this object source, string? value = null)
        {
        return HasSortedCommentsPrivate(source, value);
    }

    private static bool HasSortedCommentsPrivate(object? __xmlSource, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var comments = source.DescendantNodes().OfType<XComment>().Select(__LocalFunction0).ToList(); if (value is not null) comments = comments.Where(__LocalFunction1).ToList(); return comments.SequenceEqual(comments.OrderBy(__LocalFunction2, StringComparer.Ordinal));

            String __LocalFunction0(XComment c)
                {
            return c.Value;
            }
            Boolean __LocalFunction1(String v)
                {
            return v == value;
            }
            String __LocalFunction2(String v)
                {
            return v;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasSortedComments was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSortedComments is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSortedComments.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSortedComments.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSortedComments.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSortedComments completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSortedComments.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSortedComments could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSortedComments could not complete the requested XML operation.", exception);
        }
    }
}