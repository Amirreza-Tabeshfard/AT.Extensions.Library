using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsIntegerExtensions
    {
    public static bool ValidateXmlElementIsInteger(this XDocument source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this XElement source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this XNode source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this XContainer source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this XmlDocument source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this XmlElement source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this XmlNode source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this string source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this StringBuilder source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this char[] source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this byte[] source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this Stream source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this MemoryStream source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this TextReader source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this FileInfo source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this Uri source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this HttpContent source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this DirectoryInfo source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this JsonDocument source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    public static bool ValidateXmlElementIsInteger(this object source)
        {
        return ValidateXmlElementIsIntegerPrivate(source);
    }

    private static bool ValidateXmlElementIsIntegerPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsInteger was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsInteger is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsInteger.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsInteger.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsInteger.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsInteger completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsInteger.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsInteger could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsInteger could not complete the requested XML operation.", exception);
        }
    }
}