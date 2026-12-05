using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithCDataExtensions
    {
    public static XElement CreateElementWithCData(this string elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this StringBuilder elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this char[] elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this byte[] elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this XDocument elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this XElement elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this XmlDocument elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this XmlNode elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this Stream elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this MemoryStream elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this TextReader elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this FileInfo elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this Uri elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    public static XElement CreateElementWithCData(this object elementName, string value)
        {
        return CreateElementWithCDataPrivate(elementName, value);
    }

    private static XElement CreateElementWithCDataPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(value); return new XElement(elementName, new XCData(value));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithCData was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithCData is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithCData.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithCData.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithCData.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithCData completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithCData.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithCData could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithCData could not complete the requested XML operation.", exception);
        }
    }
}