using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlWithoutCDATAExtensions
    {
    public static bool ValidateXmlWithoutCDATA(this object source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this XDocument source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this XElement source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this XNode source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this XContainer source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this XmlDocument source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this XmlElement source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this XmlNode source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this string source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this StringBuilder source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this char[] source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this byte[] source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this Stream source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this MemoryStream source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this TextReader source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this FileInfo source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this DirectoryInfo source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this Uri source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this HttpResponseMessage source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this HttpContent source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this JsonDocument source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    public static bool ValidateXmlWithoutCDATA(this IEnumerable<XElement> source)
        {
        return ValidateXmlWithoutCDATAPrivate(source);
    }

    private static bool ValidateXmlWithoutCDATAPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return !document.DescendantNodes().OfType<XCData>().Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlWithoutCDATA was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlWithoutCDATA is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlWithoutCDATA.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlWithoutCDATA.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlWithoutCDATA.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlWithoutCDATA completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlWithoutCDATA.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlWithoutCDATA could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlWithoutCDATA could not complete the requested XML operation.", exception);
        }
    }
}