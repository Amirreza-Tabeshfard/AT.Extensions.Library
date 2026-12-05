using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasDeepEqualityExtensions
    {
    public static bool HasDeepEquality(this XDocument source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this XElement source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this XNode source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this XContainer source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this XmlDocument source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this XmlElement source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this XmlNode source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this string source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this StringBuilder source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this char[] source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this byte[] source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this Stream source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this MemoryStream source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this TextReader source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this FileInfo source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this Uri source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this HttpResponseMessage source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this HttpContent source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this DirectoryInfo source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this JsonDocument source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    public static bool HasDeepEquality(this object source, XNode other)
        {
        return HasDeepEqualityPrivate(source, other);
    }

    private static bool HasDeepEqualityPrivate(object? __xmlSource, XNode other)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XNode;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(other); return XNode.DeepEquals(source, other);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasDeepEquality was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasDeepEquality is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasDeepEquality.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasDeepEquality.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasDeepEquality.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasDeepEquality completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasDeepEquality.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasDeepEquality could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasDeepEquality could not complete the requested XML operation.", exception);
        }
    }
}