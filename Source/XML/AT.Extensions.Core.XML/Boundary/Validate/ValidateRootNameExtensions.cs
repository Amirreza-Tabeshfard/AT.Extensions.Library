using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateRootNameExtensions
    {
    public static bool ValidateRootName(this XDocument source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this XElement source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this XNode source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this XContainer source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this XmlDocument source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this XmlElement source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this XmlNode source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this string source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this StringBuilder source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this char[] source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this byte[] source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this Stream source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this MemoryStream source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this TextReader source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this FileInfo source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this Uri source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this HttpResponseMessage source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this HttpContent source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this DirectoryInfo source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this JsonDocument source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    public static bool ValidateRootName(this object source, string expectedName)
        {
        return ValidateRootNamePrivate(source, expectedName);
    }

    private static bool ValidateRootNamePrivate(object? __xmlSource, string expectedName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return string.Equals((source as XDocument)?.Root?.Name.LocalName ?? (source as XElement)?.Name.LocalName, expectedName, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateRootName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateRootName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateRootName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateRootName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateRootName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateRootName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateRootName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateRootName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateRootName could not complete the requested XML operation.", exception);
        }
    }
}