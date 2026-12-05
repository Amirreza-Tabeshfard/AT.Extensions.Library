using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementContainsOnlyNumbersExtensions
    {
    public static bool VerifyElementContainsOnlyNumbers(this XDocument source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this XElement source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this XNode source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this XContainer source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this XmlDocument source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this XmlElement source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this XmlNode source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this string source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this StringBuilder source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this char[] source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this byte[] source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this Stream source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this MemoryStream source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this TextReader source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this FileInfo source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this Uri source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this HttpResponseMessage source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this HttpContent source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this DirectoryInfo source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this JsonDocument source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    public static bool VerifyElementContainsOnlyNumbers(this object source)
        {
        return VerifyElementContainsOnlyNumbersPrivate(source);
    }

    private static bool VerifyElementContainsOnlyNumbersPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return value.Length > 0 && Regex.IsMatch(value, "^[0-9]+$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementContainsOnlyNumbers was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementContainsOnlyNumbers is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementContainsOnlyNumbers.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementContainsOnlyNumbers.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementContainsOnlyNumbers.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementContainsOnlyNumbers completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementContainsOnlyNumbers.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementContainsOnlyNumbers could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementContainsOnlyNumbers could not complete the requested XML operation.", exception);
        }
    }
}