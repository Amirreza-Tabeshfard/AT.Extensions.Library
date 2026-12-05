using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasRootValuesExtensions
    {
    public static bool HasRootValues(this XDocument source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this XElement source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this XNode source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this XContainer source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this XmlDocument source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this XmlElement source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this XmlNode source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this string source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this StringBuilder source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this char[] source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this byte[] source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this Stream source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this MemoryStream source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this TextReader source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this FileInfo source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this Uri source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this HttpResponseMessage source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this HttpContent source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this DirectoryInfo source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this JsonDocument source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    public static bool HasRootValues(this object source, string value)
        {
        return HasRootValuesPrivate(source, value);
    }

    private static bool HasRootValuesPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(value); var root = source is XElement e ? e : (source as XDocument)?.Root; return root is not null && root.Value == value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasRootValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasRootValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasRootValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasRootValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasRootValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasRootValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasRootValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasRootValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasRootValues could not complete the requested XML operation.", exception);
        }
    }
}