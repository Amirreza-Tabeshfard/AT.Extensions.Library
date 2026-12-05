using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsDateExtensions
    {
    public static bool ValidateXmlElementIsDate(this XDocument source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this XElement source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this XNode source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this XContainer source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this XmlDocument source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this XmlElement source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this XmlNode source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this string source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this StringBuilder source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this char[] source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this byte[] source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this Stream source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this MemoryStream source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this TextReader source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this FileInfo source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this Uri source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this HttpContent source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this DirectoryInfo source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this JsonDocument source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    public static bool ValidateXmlElementIsDate(this object source)
        {
        return ValidateXmlElementIsDatePrivate(source);
    }

    private static bool ValidateXmlElementIsDatePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsDate was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsDate is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsDate.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsDate.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsDate.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsDate completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsDate.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsDate could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsDate could not complete the requested XML operation.", exception);
        }
    }
}