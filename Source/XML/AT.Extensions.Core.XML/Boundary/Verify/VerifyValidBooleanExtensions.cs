using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidBooleanExtensions
    {
    public static bool VerifyValidBoolean(this object source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this XDocument source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this XElement source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this XNode source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this XContainer source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this XmlDocument source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this XmlElement source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this XmlNode source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this string source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this StringBuilder source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this char[] source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this byte[] source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this Stream source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this MemoryStream source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this TextReader source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this FileInfo source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this DirectoryInfo source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this Uri source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this HttpResponseMessage source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this HttpContent source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this JsonDocument source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    public static bool VerifyValidBoolean(this IEnumerable<XElement> source)
        {
        return VerifyValidBooleanPrivate(source);
    }

    private static bool VerifyValidBooleanPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return bool.TryParse(value, out _);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidBoolean was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidBoolean is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidBoolean.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidBoolean.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidBoolean.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidBoolean completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidBoolean.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidBoolean could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidBoolean could not complete the requested XML operation.", exception);
        }
    }
}