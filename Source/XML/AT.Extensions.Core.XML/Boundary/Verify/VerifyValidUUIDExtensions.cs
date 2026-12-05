using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidUUIDExtensions
    {
    public static bool VerifyValidUUID(this object source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this XDocument source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this XElement source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this XNode source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this XContainer source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this XmlDocument source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this XmlElement source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this XmlNode source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this string source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this StringBuilder source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this char[] source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this byte[] source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this Stream source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this MemoryStream source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this TextReader source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this FileInfo source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this DirectoryInfo source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this Uri source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this HttpResponseMessage source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this HttpContent source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this JsonDocument source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    public static bool VerifyValidUUID(this IEnumerable<XElement> source)
        {
        return VerifyValidUUIDPrivate(source);
    }

    private static bool VerifyValidUUIDPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Guid.TryParse(value, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidUUID was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidUUID is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidUUID.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidUUID.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidUUID.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidUUID completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidUUID.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidUUID could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidUUID could not complete the requested XML operation.", exception);
        }
    }
}