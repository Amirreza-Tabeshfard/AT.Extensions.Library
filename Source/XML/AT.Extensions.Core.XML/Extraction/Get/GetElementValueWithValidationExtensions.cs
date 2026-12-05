using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementValueWithValidationExtensions
    {
    public static string? GetElementValueWithValidation(this XDocument source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this XElement source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this XNode source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this XContainer source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this XmlDocument source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this XmlElement source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this XmlNode source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this string source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this StringBuilder source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this char[] source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this byte[] source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this Stream source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this MemoryStream source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this TextReader source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this FileInfo source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this Uri source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this HttpResponseMessage source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this HttpContent source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this DirectoryInfo source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this JsonDocument source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    public static string? GetElementValueWithValidation(this object source, Func<string, bool> validator, string? elementName = null)
        {
        return GetElementValueWithValidationPrivate(source, validator, elementName);
    }

    private static string? GetElementValueWithValidationPrivate(object? __xmlSource, Func<string, bool> validator, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(validator); var element = string.IsNullOrWhiteSpace(elementName) ? XmlExtensionRuntime.AllElements(source).FirstOrDefault() : XmlExtensionRuntime.FindElement(source, elementName); return element is not null && validator(element.Value) ? element.Value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementValueWithValidation was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValueWithValidation is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValueWithValidation.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValueWithValidation.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValueWithValidation.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValueWithValidation completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValueWithValidation.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValueWithValidation could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValueWithValidation could not complete the requested XML operation.", exception);
        }
    }
}