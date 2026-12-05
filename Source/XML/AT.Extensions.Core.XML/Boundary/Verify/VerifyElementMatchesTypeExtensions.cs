using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementMatchesTypeExtensions
    {
    public static bool VerifyElementMatchesType(this XDocument source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this XElement source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this XNode source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this XContainer source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this XmlDocument source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this XmlElement source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this XmlNode source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this string source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this StringBuilder source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this char[] source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this byte[] source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this Stream source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this MemoryStream source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this TextReader source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this FileInfo source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this Uri source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this HttpResponseMessage source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this HttpContent source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this DirectoryInfo source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this JsonDocument source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    public static bool VerifyElementMatchesType(this object source, string expectedType)
        {
        return VerifyElementMatchesTypePrivate(source, expectedType);
    }

    private static bool VerifyElementMatchesTypePrivate(object? __xmlSource, string expectedType)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return IsValueOfType(value, expectedType);

            static bool IsValueOfType(string text, string type)
                    {
                var normalizedType = type.ToLowerInvariant();
                if (normalizedType == "string") return true;
                if (normalizedType == "integer" || normalizedType == "int") return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);
                if (normalizedType == "decimal") return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out _);
                if (normalizedType == "double" || normalizedType == "float") return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
                if (normalizedType == "boolean" || normalizedType == "bool") return bool.TryParse(text, out _);
                if (normalizedType == "datetime" || normalizedType == "date") return DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out _);
                if (normalizedType == "guid") return Guid.TryParse(text, out _);
            return false;
            }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementMatchesType was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementMatchesType is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementMatchesType.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementMatchesType.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementMatchesType.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementMatchesType completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementMatchesType.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementMatchesType could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementMatchesType could not complete the requested XML operation.", exception);
        }
    }
}