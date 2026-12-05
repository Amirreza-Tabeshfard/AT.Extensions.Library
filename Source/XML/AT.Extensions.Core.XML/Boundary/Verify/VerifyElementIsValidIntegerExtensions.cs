using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementIsValidIntegerExtensions
    {
    public static bool VerifyElementIsValidInteger(this XDocument source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this XElement source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this XNode source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this XContainer source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this XmlDocument source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this XmlElement source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this XmlNode source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this string source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this StringBuilder source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this char[] source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this byte[] source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this Stream source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this MemoryStream source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this TextReader source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this FileInfo source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this Uri source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this HttpResponseMessage source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this HttpContent source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this DirectoryInfo source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this JsonDocument source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    public static bool VerifyElementIsValidInteger(this object source)
        {
        return VerifyElementIsValidIntegerPrivate(source);
    }

    private static bool VerifyElementIsValidIntegerPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementIsValidInteger was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementIsValidInteger is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementIsValidInteger.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementIsValidInteger.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementIsValidInteger.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementIsValidInteger completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementIsValidInteger.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementIsValidInteger could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementIsValidInteger could not complete the requested XML operation.", exception);
        }
    }
}