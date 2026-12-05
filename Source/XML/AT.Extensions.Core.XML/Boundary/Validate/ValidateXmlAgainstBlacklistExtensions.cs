using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAgainstBlacklistExtensions
    {
    public static bool ValidateXmlAgainstBlacklist(this object source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this XDocument source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this XElement source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this XNode source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this XContainer source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this XmlDocument source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this XmlElement source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this XmlNode source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this string source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this StringBuilder source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this char[] source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this byte[] source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this Stream source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this MemoryStream source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this TextReader source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this FileInfo source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this DirectoryInfo source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this Uri source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this HttpResponseMessage source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this HttpContent source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this JsonDocument source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    public static bool ValidateXmlAgainstBlacklist(this IEnumerable<XElement> source, IEnumerable<string> blockedValues)
        {
        return ValidateXmlAgainstBlacklistPrivate(source, blockedValues);
    }

    private static bool ValidateXmlAgainstBlacklistPrivate(object? __xmlSource, IEnumerable<string> blockedValues)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return !XmlExtensionRuntime.AllElements(document).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return blockedValues.Contains(e.Value, StringComparer.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAgainstBlacklist was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAgainstBlacklist is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAgainstBlacklist.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAgainstBlacklist.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAgainstBlacklist.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAgainstBlacklist completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAgainstBlacklist.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAgainstBlacklist could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAgainstBlacklist could not complete the requested XML operation.", exception);
        }
    }
}