using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementAsUrlExtensions
    {
    public static bool ValidateElementAsUrl(this XDocument source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this XElement source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this XNode source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this XContainer source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this XmlDocument source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this XmlElement source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this XmlNode source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this string source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this StringBuilder source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this char[] source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this byte[] source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this Stream source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this MemoryStream source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this TextReader source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this FileInfo source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this Uri source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this HttpResponseMessage source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this HttpContent source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this DirectoryInfo source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this JsonDocument source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    public static bool ValidateElementAsUrl(this object source)
        {
        return ValidateElementAsUrlPrivate(source);
    }

    private static bool ValidateElementAsUrlPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return Uri.TryCreate(value, UriKind.Absolute, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementAsUrl was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementAsUrl is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementAsUrl.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementAsUrl.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementAsUrl.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementAsUrl completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementAsUrl.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementAsUrl could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementAsUrl could not complete the requested XML operation.", exception);
        }
    }
}