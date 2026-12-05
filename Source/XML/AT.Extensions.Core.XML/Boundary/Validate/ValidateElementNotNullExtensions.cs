using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementNotNullExtensions
    {
    public static bool ValidateElementNotNull(this XDocument source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this XElement source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this XNode source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this XContainer source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this XmlDocument source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this XmlElement source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this XmlNode source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this string source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this StringBuilder source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this char[] source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this byte[] source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this Stream source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this MemoryStream source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this TextReader source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this FileInfo source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this Uri source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this HttpResponseMessage source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this HttpContent source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this DirectoryInfo source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this JsonDocument source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    public static bool ValidateElementNotNull(this object source)
        {
        return ValidateElementNotNullPrivate(source);
    }

    private static bool ValidateElementNotNullPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return source is XDocument document ? document.Root is not null : true;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementNotNull was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementNotNull is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementNotNull.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementNotNull.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementNotNull.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementNotNull completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementNotNull.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementNotNull could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementNotNull could not complete the requested XML operation.", exception);
        }
    }
}