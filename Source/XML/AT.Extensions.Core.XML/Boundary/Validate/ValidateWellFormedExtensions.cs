using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateWellFormedExtensions
    {
    public static bool ValidateWellFormed(this object source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this XDocument source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this XElement source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this XNode source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this XContainer source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this XmlDocument source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this XmlElement source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this XmlNode source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this string source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this StringBuilder source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this char[] source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this byte[] source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this Stream source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this MemoryStream source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this TextReader source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this FileInfo source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this DirectoryInfo source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this Uri source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this HttpResponseMessage source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this HttpContent source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this JsonDocument source)
        {
        return ValidateWellFormedPrivate(source);
    }

    public static bool ValidateWellFormed(this IEnumerable<XElement> source)
        {
        return ValidateWellFormedPrivate(source);
    }

    private static bool ValidateWellFormedPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            try { _ = XmlExtensionRuntime.ToDocument(source); return true; }
            catch (Exception ex) when (ex is XmlException or InvalidOperationException or ArgumentException) { return false; }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateWellFormed was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateWellFormed is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateWellFormed.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateWellFormed.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateWellFormed.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateWellFormed completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateWellFormed.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateWellFormed could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateWellFormed could not complete the requested XML operation.", exception);
        }
    }
}