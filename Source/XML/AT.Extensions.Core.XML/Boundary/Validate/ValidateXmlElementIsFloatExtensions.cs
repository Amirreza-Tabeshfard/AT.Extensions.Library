using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsFloatExtensions
    {
    public static bool ValidateXmlElementIsFloat(this XDocument source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this XElement source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this XNode source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this XContainer source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this XmlDocument source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this XmlElement source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this XmlNode source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this string source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this StringBuilder source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this char[] source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this byte[] source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this Stream source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this MemoryStream source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this TextReader source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this FileInfo source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this Uri source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this HttpContent source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this DirectoryInfo source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this JsonDocument source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    public static bool ValidateXmlElementIsFloat(this object source)
        {
        return ValidateXmlElementIsFloatPrivate(source);
    }

    private static bool ValidateXmlElementIsFloatPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsFloat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsFloat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsFloat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsFloat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsFloat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsFloat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsFloat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsFloat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsFloat could not complete the requested XML operation.", exception);
        }
    }
}