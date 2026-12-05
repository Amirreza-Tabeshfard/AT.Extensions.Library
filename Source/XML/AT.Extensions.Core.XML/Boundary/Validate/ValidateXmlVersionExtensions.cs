using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlVersionExtensions
    {
    public static bool ValidateXmlVersion(this object source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this XDocument source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this XElement source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this XNode source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this XContainer source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this XmlDocument source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this XmlElement source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this XmlNode source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this string source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this StringBuilder source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this char[] source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this byte[] source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this Stream source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this MemoryStream source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this TextReader source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this FileInfo source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this DirectoryInfo source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this Uri source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this HttpResponseMessage source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this HttpContent source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this JsonDocument source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    public static bool ValidateXmlVersion(this IEnumerable<XElement> source)
        {
        return ValidateXmlVersionPrivate(source);
    }

    private static bool ValidateXmlVersionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Declaration is null || document.Declaration.Version is "1.0" or "1.1";

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlVersion was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlVersion is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlVersion.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlVersion.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlVersion.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlVersion completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlVersion.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlVersion could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlVersion could not complete the requested XML operation.", exception);
        }
    }
}