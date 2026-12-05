using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidBase64Extensions
    {
    public static bool VerifyValidBase64(this object source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this XDocument source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this XElement source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this XNode source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this XContainer source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this XmlDocument source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this XmlElement source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this XmlNode source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this string source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this StringBuilder source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this char[] source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this byte[] source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this Stream source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this MemoryStream source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this TextReader source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this FileInfo source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this DirectoryInfo source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this Uri source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this HttpResponseMessage source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this HttpContent source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this JsonDocument source)
        {
        return VerifyValidBase64Private(source);
    }

    public static bool VerifyValidBase64(this IEnumerable<XElement> source)
        {
        return VerifyValidBase64Private(source);
    }

    private static bool VerifyValidBase64Private(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return TryBase64(value);

            static bool TryBase64(string text) { try { _ = Convert.FromBase64String(text); return true; } catch (FormatException) { return false; } }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidBase64 was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidBase64 is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidBase64.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidBase64.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidBase64.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidBase64 completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidBase64.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidBase64 could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidBase64 could not complete the requested XML operation.", exception);
        }
    }
}