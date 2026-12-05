using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementExistsExtensions
    {
    public static bool ValidateElementExists(this XDocument source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this XElement source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this XNode source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this XContainer source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this XmlDocument source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this XmlElement source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this XmlNode source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this string source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this StringBuilder source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this char[] source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this byte[] source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this Stream source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this MemoryStream source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this TextReader source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this FileInfo source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this Uri source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this HttpResponseMessage source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this HttpContent source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this DirectoryInfo source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this JsonDocument source)
        {
        return ValidateElementExistsPrivate(source);
    }

    public static bool ValidateElementExists(this object source)
        {
        return ValidateElementExistsPrivate(source);
    }

    private static bool ValidateElementExistsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return XmlExtensionRuntime.AllElements(source).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementExists was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementExists is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementExists.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementExists.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementExists.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementExists completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementExists.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementExists could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementExists could not complete the requested XML operation.", exception);
        }
    }
}