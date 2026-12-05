using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateElementAsJsonExtensions
    {
    public static bool ValidateElementAsJson(this XDocument source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this XElement source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this XNode source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this XContainer source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this XmlDocument source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this XmlElement source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this XmlNode source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this string source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this StringBuilder source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this char[] source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this byte[] source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this Stream source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this MemoryStream source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this TextReader source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this FileInfo source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this Uri source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this HttpResponseMessage source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this HttpContent source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this DirectoryInfo source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this JsonDocument source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    public static bool ValidateElementAsJson(this object source)
        {
        return ValidateElementAsJsonPrivate(source);
    }

    private static bool ValidateElementAsJsonPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return TryParseJson(value);

            static bool TryParseJson(string text)
                    {
                try { using var _ = System.Text.Json.JsonDocument.Parse(text); return true; }
            catch (System.Text.Json.JsonException) { return false; }
            }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementAsJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementAsJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementAsJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementAsJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementAsJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementAsJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementAsJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementAsJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementAsJson could not complete the requested XML operation.", exception);
        }
    }
}