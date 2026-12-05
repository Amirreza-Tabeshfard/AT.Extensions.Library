using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementIsValidJsonExtensions
    {
    public static bool VerifyElementIsValidJson(this XDocument source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this XElement source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this XNode source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this XContainer source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this XmlDocument source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this XmlElement source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this XmlNode source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this string source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this StringBuilder source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this char[] source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this byte[] source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this Stream source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this MemoryStream source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this TextReader source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this FileInfo source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this Uri source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this HttpResponseMessage source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this HttpContent source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this DirectoryInfo source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this JsonDocument source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    public static bool VerifyElementIsValidJson(this object source)
        {
        return VerifyElementIsValidJsonPrivate(source);
    }

    private static bool VerifyElementIsValidJsonPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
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
            throw new InvalidOperationException("A required argument for VerifyElementIsValidJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementIsValidJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementIsValidJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementIsValidJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementIsValidJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementIsValidJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementIsValidJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementIsValidJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementIsValidJson could not complete the requested XML operation.", exception);
        }
    }
}