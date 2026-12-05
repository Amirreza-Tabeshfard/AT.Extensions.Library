using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasLastTextNodeExtensions
    {
    public static bool HasLastTextNode(this XDocument source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this XElement source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this XNode source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this XContainer source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this XmlDocument source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this XmlElement source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this XmlNode source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this string source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this StringBuilder source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this char[] source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this byte[] source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this Stream source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this MemoryStream source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this TextReader source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this FileInfo source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this Uri source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this HttpResponseMessage source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this HttpContent source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this DirectoryInfo source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this JsonDocument source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    public static bool HasLastTextNode(this object source, string? value = null)
        {
        return HasLastTextNodePrivate(source, value);
    }

    private static bool HasLastTextNodePrivate(object? __xmlSource, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var last = source.DescendantNodes().OfType<XText>().LastOrDefault(); return last is not null && (value is null || last.Value == value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasLastTextNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasLastTextNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasLastTextNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasLastTextNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasLastTextNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasLastTextNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasLastTextNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasLastTextNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasLastTextNode could not complete the requested XML operation.", exception);
        }
    }
}