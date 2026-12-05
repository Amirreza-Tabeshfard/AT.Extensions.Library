using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementLengthExtensions
    {
    public static bool ValidateXmlElementLength(this XDocument source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this XElement source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this XNode source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this XContainer source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this XmlDocument source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this XmlElement source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this XmlNode source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this string source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this StringBuilder source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this char[] source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this byte[] source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this Stream source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this MemoryStream source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this TextReader source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this FileInfo source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this Uri source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this HttpResponseMessage source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this HttpContent source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this DirectoryInfo source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this JsonDocument source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    public static bool ValidateXmlElementLength(this object source, int maximum)
        {
        return ValidateXmlElementLengthPrivate(source, maximum);
    }

    private static bool ValidateXmlElementLengthPrivate(object? __xmlSource, int maximum)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return value.Length <= maximum;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementLength was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementLength is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementLength.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementLength.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementLength.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementLength completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementLength.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementLength could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementLength could not complete the requested XML operation.", exception);
        }
    }
}