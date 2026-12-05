using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlSizeLimitExtensions
    {
    public static bool ValidateXmlSizeLimit(this object source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this XDocument source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this XElement source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this XNode source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this XContainer source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this XmlDocument source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this XmlElement source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this XmlNode source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this string source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this StringBuilder source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this char[] source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this byte[] source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this Stream source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this MemoryStream source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this TextReader source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this FileInfo source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this DirectoryInfo source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this Uri source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this HttpResponseMessage source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this HttpContent source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this JsonDocument source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    public static bool ValidateXmlSizeLimit(this IEnumerable<XElement> source, int maximum)
        {
        return ValidateXmlSizeLimitPrivate(source, maximum);
    }

    private static bool ValidateXmlSizeLimitPrivate(object? __xmlSource, int maximum)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Encoding.UTF8.GetByteCount(XmlExtensionRuntime.ToXmlString(source)) <= maximum;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlSizeLimit was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlSizeLimit is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlSizeLimit.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlSizeLimit.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlSizeLimit.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlSizeLimit completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlSizeLimit.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlSizeLimit could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlSizeLimit could not complete the requested XML operation.", exception);
        }
    }
}