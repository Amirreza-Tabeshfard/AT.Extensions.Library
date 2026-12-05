using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateAttributeInRangeExtensions
    {
    public static bool ValidateAttributeInRange(this XDocument source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this XElement source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this XNode source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this XContainer source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this XmlDocument source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this XmlElement source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this XmlNode source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this string source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this StringBuilder source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this char[] source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this byte[] source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this Stream source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this MemoryStream source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this TextReader source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this FileInfo source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this Uri source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this HttpResponseMessage source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this HttpContent source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this DirectoryInfo source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this JsonDocument source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    public static bool ValidateAttributeInRange(this object source, string attributeName, double minimum, double maximum)
        {
        return ValidateAttributeInRangePrivate(source, attributeName, minimum, maximum);
    }

    private static bool ValidateAttributeInRangePrivate(object? __xmlSource, string attributeName, double minimum, double maximum)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            var value = source.Attribute(attributeName)?.Value;
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && number >= minimum && number <= maximum;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateAttributeInRange was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateAttributeInRange is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateAttributeInRange.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateAttributeInRange.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateAttributeInRange.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateAttributeInRange completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateAttributeInRange.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateAttributeInRange could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateAttributeInRange could not complete the requested XML operation.", exception);
        }
    }
}