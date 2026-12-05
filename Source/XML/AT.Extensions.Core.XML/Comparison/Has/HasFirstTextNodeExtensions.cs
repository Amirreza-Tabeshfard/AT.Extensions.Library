using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasFirstTextNodeExtensions
    {
    public static bool HasFirstTextNode(this XDocument source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this XElement source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this XNode source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this XContainer source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this XmlDocument source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this XmlElement source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this XmlNode source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this string source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this StringBuilder source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this char[] source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this byte[] source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this Stream source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this MemoryStream source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this TextReader source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this FileInfo source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this Uri source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this HttpResponseMessage source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this HttpContent source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this DirectoryInfo source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this JsonDocument source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    public static bool HasFirstTextNode(this object source, string? value = null)
        {
        return HasFirstTextNodePrivate(source, value);
    }

    private static bool HasFirstTextNodePrivate(object? __xmlSource, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var first = source.DescendantNodes().OfType<XText>().FirstOrDefault(); return first is not null && (value is null || first.Value == value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasFirstTextNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasFirstTextNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasFirstTextNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasFirstTextNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasFirstTextNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasFirstTextNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasFirstTextNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasFirstTextNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasFirstTextNode could not complete the requested XML operation.", exception);
        }
    }
}