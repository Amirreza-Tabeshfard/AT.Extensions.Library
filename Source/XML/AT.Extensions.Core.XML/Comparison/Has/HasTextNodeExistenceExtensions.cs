using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasTextNodeExistenceExtensions
    {
    public static bool HasTextNodeExistence(this XDocument source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this XElement source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this XNode source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this XContainer source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this XmlDocument source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this XmlElement source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this XmlNode source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this string source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this StringBuilder source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this char[] source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this byte[] source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this Stream source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this MemoryStream source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this TextReader source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this FileInfo source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this Uri source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this HttpResponseMessage source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this HttpContent source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this DirectoryInfo source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this JsonDocument source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    public static bool HasTextNodeExistence(this object source, string? value = null)
        {
        return HasTextNodeExistencePrivate(source, value);
    }

    private static bool HasTextNodeExistencePrivate(object? __xmlSource, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var nodes = source.DescendantNodes().OfType<XText>(); return value is null ? nodes.Any() : nodes.Any(__LocalFunction0);

            Boolean __LocalFunction0(XText n)
                {
            return n.Value == value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasTextNodeExistence was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasTextNodeExistence is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasTextNodeExistence.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasTextNodeExistence.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasTextNodeExistence.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasTextNodeExistence completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasTextNodeExistence.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasTextNodeExistence could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasTextNodeExistence could not complete the requested XML operation.", exception);
        }
    }
}