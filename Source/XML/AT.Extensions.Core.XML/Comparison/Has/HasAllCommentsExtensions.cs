using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAllCommentsExtensions
    {
    public static bool HasAllComments(this XDocument source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this XElement source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this XNode source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this XContainer source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this XmlDocument source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this XmlElement source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this XmlNode source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this string source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this StringBuilder source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this char[] source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this byte[] source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this Stream source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this MemoryStream source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this TextReader source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this FileInfo source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this Uri source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this HttpResponseMessage source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this HttpContent source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this DirectoryInfo source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this JsonDocument source)
        {
        return HasAllCommentsPrivate(source);
    }

    public static bool HasAllComments(this object source)
        {
        return HasAllCommentsPrivate(source);
    }

    private static bool HasAllCommentsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var nodes = source.DescendantNodes().OfType<XComment>().ToList(); return nodes.Count > 0 && nodes.All(__LocalFunction0);

            Boolean __LocalFunction0(XComment n)
                {
            return n.Value is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAllComments was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAllComments is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAllComments.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAllComments.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAllComments.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAllComments completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAllComments.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAllComments could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAllComments could not complete the requested XML operation.", exception);
        }
    }
}