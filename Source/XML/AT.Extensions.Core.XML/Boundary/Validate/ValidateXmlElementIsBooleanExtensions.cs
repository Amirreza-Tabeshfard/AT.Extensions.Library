using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementIsBooleanExtensions
    {
    public static bool ValidateXmlElementIsBoolean(this XDocument source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this XElement source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this XNode source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this XContainer source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this XmlDocument source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this XmlElement source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this XmlNode source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this string source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this StringBuilder source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this char[] source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this byte[] source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this Stream source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this MemoryStream source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this TextReader source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this FileInfo source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this Uri source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this HttpResponseMessage source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this HttpContent source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this DirectoryInfo source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this JsonDocument source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    public static bool ValidateXmlElementIsBoolean(this object source)
        {
        return ValidateXmlElementIsBooleanPrivate(source);
    }

    private static bool ValidateXmlElementIsBooleanPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return bool.TryParse(value, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementIsBoolean was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementIsBoolean is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementIsBoolean.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementIsBoolean.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementIsBoolean.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementIsBoolean completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementIsBoolean.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementIsBoolean could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementIsBoolean could not complete the requested XML operation.", exception);
        }
    }
}