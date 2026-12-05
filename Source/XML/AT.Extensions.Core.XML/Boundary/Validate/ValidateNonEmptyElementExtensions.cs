using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateNonEmptyElementExtensions
    {
    public static bool ValidateNonEmptyElement(this object source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this XDocument source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this XElement source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this XNode source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this XContainer source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this XmlDocument source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this XmlElement source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this XmlNode source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this string source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this StringBuilder source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this char[] source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this byte[] source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this Stream source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this MemoryStream source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this TextReader source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this FileInfo source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this DirectoryInfo source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this Uri source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this HttpResponseMessage source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this HttpContent source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this JsonDocument source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    public static bool ValidateNonEmptyElement(this IEnumerable<XElement> source)
        {
        return ValidateNonEmptyElementPrivate(source);
    }

    private static bool ValidateNonEmptyElementPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return !string.IsNullOrWhiteSpace(value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateNonEmptyElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateNonEmptyElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateNonEmptyElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateNonEmptyElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateNonEmptyElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateNonEmptyElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateNonEmptyElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateNonEmptyElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateNonEmptyElement could not complete the requested XML operation.", exception);
        }
    }
}