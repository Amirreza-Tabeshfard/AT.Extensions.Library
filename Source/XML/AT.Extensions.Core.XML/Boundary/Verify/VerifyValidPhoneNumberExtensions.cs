using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidPhoneNumberExtensions
    {
    public static bool VerifyValidPhoneNumber(this object source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this XDocument source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this XElement source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this XNode source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this XContainer source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this XmlDocument source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this XmlElement source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this XmlNode source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this string source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this StringBuilder source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this char[] source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this byte[] source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this Stream source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this MemoryStream source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this TextReader source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this FileInfo source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this DirectoryInfo source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this Uri source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this HttpResponseMessage source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this HttpContent source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this JsonDocument source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    public static bool VerifyValidPhoneNumber(this IEnumerable<XElement> source)
        {
        return VerifyValidPhoneNumberPrivate(source);
    }

    private static bool VerifyValidPhoneNumberPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Regex.IsMatch(value, @"^\+?[0-9 ()-]{7,20}$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidPhoneNumber was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidPhoneNumber is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidPhoneNumber.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidPhoneNumber.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidPhoneNumber.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidPhoneNumber completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidPhoneNumber.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidPhoneNumber could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidPhoneNumber could not complete the requested XML operation.", exception);
        }
    }
}