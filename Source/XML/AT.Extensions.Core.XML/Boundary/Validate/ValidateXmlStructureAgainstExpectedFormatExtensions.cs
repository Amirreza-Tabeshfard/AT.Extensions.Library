using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlStructureAgainstExpectedFormatExtensions
    {
    public static bool ValidateXmlStructureAgainstExpectedFormat(this object source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this XDocument source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this XElement source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this XNode source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this XContainer source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this XmlDocument source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this XmlElement source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this XmlNode source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this string source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this StringBuilder source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this char[] source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this byte[] source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this Stream source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this MemoryStream source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this TextReader source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this FileInfo source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this DirectoryInfo source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this Uri source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this HttpResponseMessage source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this HttpContent source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this JsonDocument source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    public static bool ValidateXmlStructureAgainstExpectedFormat(this IEnumerable<XElement> source, XDocument expectedFormat)
        {
        return ValidateXmlStructureAgainstExpectedFormatPrivate(source, expectedFormat);
    }

    private static bool ValidateXmlStructureAgainstExpectedFormatPrivate(object? __xmlSource, XDocument expectedFormat)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Root is not null && expectedFormat.Root is not null && XNode.DeepEquals(new XElement(document.Root), new XElement(expectedFormat.Root));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlStructureAgainstExpectedFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlStructureAgainstExpectedFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlStructureAgainstExpectedFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlStructureAgainstExpectedFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlStructureAgainstExpectedFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlStructureAgainstExpectedFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlStructureAgainstExpectedFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlStructureAgainstExpectedFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlStructureAgainstExpectedFormat could not complete the requested XML operation.", exception);
        }
    }
}