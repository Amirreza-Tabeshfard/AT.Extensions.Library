using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsHexColorExtensions
    {
    public static bool ValidateXmlElementIsHexColor(this XDocument source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this XElement source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this XNode source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this XContainer source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this XmlDocument source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this XmlElement source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this XmlNode source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this string source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this StringBuilder source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this char[] source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this byte[] source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this Stream source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this MemoryStream source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this TextReader source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this FileInfo source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this Uri source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this HttpContent source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this DirectoryInfo source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this JsonDocument source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    public static bool ValidateXmlElementIsHexColor(this object source)
        {
        return ValidateXmlElementIsHexColorPrivate(source);
    }

    private static bool ValidateXmlElementIsHexColorPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return Regex.IsMatch(value, @"^#?(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6})$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsHexColor was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsHexColor is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsHexColor.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsHexColor.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsHexColor.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsHexColor completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsHexColor.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsHexColor could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsHexColor could not complete the requested XML operation.", exception);
        }
    }
}