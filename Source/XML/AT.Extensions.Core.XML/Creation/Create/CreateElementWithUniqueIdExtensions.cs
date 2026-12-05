using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithUniqueIdExtensions
    {
    public static XElement CreateElementWithUniqueId(this string elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this StringBuilder elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this char[] elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this byte[] elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this XDocument elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this XElement elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this XmlDocument elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this XmlNode elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this Stream elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this MemoryStream elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this TextReader elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this FileInfo elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this Uri elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    public static XElement CreateElementWithUniqueId(this object elementName, string? value = null)
        {
        return CreateElementWithUniqueIdPrivate(elementName, value);
    }

    private static XElement CreateElementWithUniqueIdPrivate(object? __xmlSource, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); return new XElement(elementName, new XAttribute("id", Guid.NewGuid().ToString("D")), value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithUniqueId was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithUniqueId is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithUniqueId.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithUniqueId.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithUniqueId.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithUniqueId completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithUniqueId.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithUniqueId could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithUniqueId could not complete the requested XML operation.", exception);
        }
    }
}