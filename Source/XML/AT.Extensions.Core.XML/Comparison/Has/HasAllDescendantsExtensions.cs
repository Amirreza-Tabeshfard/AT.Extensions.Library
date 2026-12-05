using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAllDescendantsExtensions
    {
    public static bool HasAllDescendants(this XDocument source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this XElement source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this XNode source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this XContainer source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this XmlDocument source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this XmlElement source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this XmlNode source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this string source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this StringBuilder source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this char[] source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this byte[] source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this Stream source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this MemoryStream source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this TextReader source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this FileInfo source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this Uri source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this HttpResponseMessage source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this HttpContent source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this DirectoryInfo source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this JsonDocument source)
        {
        return HasAllDescendantsPrivate(source);
    }

    public static bool HasAllDescendants(this object source)
        {
        return HasAllDescendantsPrivate(source);
    }

    private static bool HasAllDescendantsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return source.Descendants().Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAllDescendants was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAllDescendants is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAllDescendants.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAllDescendants.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAllDescendants.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAllDescendants completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAllDescendants.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAllDescendants could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAllDescendants could not complete the requested XML operation.", exception);
        }
    }
}