using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidIntegerExtensions
    {
    public static bool VerifyValidInteger(this object source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this XDocument source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this XElement source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this XNode source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this XContainer source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this XmlDocument source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this XmlElement source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this XmlNode source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this string source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this StringBuilder source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this char[] source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this byte[] source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this Stream source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this MemoryStream source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this TextReader source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this FileInfo source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this DirectoryInfo source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this Uri source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this HttpResponseMessage source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this HttpContent source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this JsonDocument source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    public static bool VerifyValidInteger(this IEnumerable<XElement> source)
        {
        return VerifyValidIntegerPrivate(source);
    }

    private static bool VerifyValidIntegerPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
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
            throw new InvalidOperationException("A required argument for VerifyValidInteger was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidInteger is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidInteger.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidInteger.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidInteger.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidInteger completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidInteger.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidInteger could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidInteger could not complete the requested XML operation.", exception);
        }
    }
}