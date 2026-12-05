using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateGuidFormatExtensions
    {
    public static bool ValidateGuidFormat(this object source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this XDocument source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this XElement source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this XNode source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this XContainer source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this XmlDocument source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this XmlElement source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this XmlNode source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this string source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this StringBuilder source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this char[] source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this byte[] source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this Stream source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this MemoryStream source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this TextReader source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this FileInfo source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this DirectoryInfo source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this Uri source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this HttpResponseMessage source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this HttpContent source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this JsonDocument source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    public static bool ValidateGuidFormat(this IEnumerable<XElement> source)
        {
        return ValidateGuidFormatPrivate(source);
    }

    private static bool ValidateGuidFormatPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Guid.TryParse(value, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateGuidFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateGuidFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateGuidFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateGuidFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateGuidFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateGuidFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateGuidFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateGuidFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateGuidFormat could not complete the requested XML operation.", exception);
        }
    }
}