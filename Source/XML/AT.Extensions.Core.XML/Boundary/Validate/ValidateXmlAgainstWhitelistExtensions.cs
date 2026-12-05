using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAgainstWhitelistExtensions
    {
    public static bool ValidateXmlAgainstWhitelist(this object source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this XDocument source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this XElement source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this XNode source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this XContainer source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this XmlDocument source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this XmlElement source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this XmlNode source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this string source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this StringBuilder source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this char[] source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this byte[] source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this Stream source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this MemoryStream source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this TextReader source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this FileInfo source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this DirectoryInfo source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this Uri source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this HttpResponseMessage source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this HttpContent source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this JsonDocument source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    public static bool ValidateXmlAgainstWhitelist(this IEnumerable<XElement> source, IEnumerable<string> allowedValues)
        {
        return ValidateXmlAgainstWhitelistPrivate(source, allowedValues);
    }

    private static bool ValidateXmlAgainstWhitelistPrivate(object? __xmlSource, IEnumerable<string> allowedValues)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).All(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return allowedValues.Contains(e.Value, StringComparer.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAgainstWhitelist was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAgainstWhitelist is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAgainstWhitelist.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAgainstWhitelist.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAgainstWhitelist.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAgainstWhitelist completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAgainstWhitelist.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAgainstWhitelist could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAgainstWhitelist could not complete the requested XML operation.", exception);
        }
    }
}