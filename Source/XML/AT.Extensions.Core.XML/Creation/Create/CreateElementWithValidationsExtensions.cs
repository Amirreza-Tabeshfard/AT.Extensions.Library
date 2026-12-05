using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithValidationsExtensions
    {
    public static XElement CreateElementWithValidations(this string elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this StringBuilder elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this char[] elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this byte[] elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this XDocument elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this XElement elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this XmlDocument elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this XmlNode elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this Stream elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this MemoryStream elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this TextReader elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this FileInfo elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this Uri elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    public static XElement CreateElementWithValidations(this object elementName, string value, Func<string, bool> validator)
        {
        return CreateElementWithValidationsPrivate(elementName, value, validator);
    }

    private static XElement CreateElementWithValidationsPrivate(object? __xmlSource, string value, Func<string, bool> validator)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(validator); if (!validator(value)) throw new ArgumentException("The supplied value did not pass validation.", nameof(value)); return new XElement(elementName, value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithValidations was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithValidations is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithValidations.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithValidations.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithValidations.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithValidations completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithValidations.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithValidations could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithValidations could not complete the requested XML operation.", exception);
        }
    }
}