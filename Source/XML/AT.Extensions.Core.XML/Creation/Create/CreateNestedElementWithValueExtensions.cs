using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateNestedElementWithValueExtensions
    {
    public static XElement CreateNestedElementWithValue(this string elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this StringBuilder elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this char[] elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this byte[] elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this XDocument elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this XElement elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this XmlDocument elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this XmlNode elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this Stream elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this MemoryStream elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this TextReader elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this FileInfo elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this Uri elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    public static XElement CreateNestedElementWithValue(this object elementName, string childName, string value)
        {
        return CreateNestedElementWithValuePrivate(elementName, childName, value);
    }

    private static XElement CreateNestedElementWithValuePrivate(object? __xmlSource, string childName, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (string.IsNullOrWhiteSpace(childName)) throw new ArgumentException("A non-empty value is required.", nameof(childName)); return new XElement(elementName, new XElement(childName, value));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateNestedElementWithValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateNestedElementWithValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateNestedElementWithValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateNestedElementWithValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateNestedElementWithValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateNestedElementWithValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateNestedElementWithValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateNestedElementWithValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateNestedElementWithValue could not complete the requested XML operation.", exception);
        }
    }
}