using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlContainsElementExtensions
    {
    public static bool ValidateXmlContainsElement(this object source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this XDocument source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this XElement source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this XNode source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this XContainer source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this XmlDocument source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this XmlElement source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this XmlNode source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this string source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this StringBuilder source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this char[] source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this byte[] source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this Stream source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this MemoryStream source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this TextReader source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this FileInfo source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this DirectoryInfo source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this Uri source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this HttpResponseMessage source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this HttpContent source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this JsonDocument source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    public static bool ValidateXmlContainsElement(this IEnumerable<XElement> source, string elementName)
        {
        return ValidateXmlContainsElementPrivate(source, elementName);
    }

    private static bool ValidateXmlContainsElementPrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Name.LocalName, elementName, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlContainsElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlContainsElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlContainsElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlContainsElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlContainsElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlContainsElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlContainsElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlContainsElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlContainsElement could not complete the requested XML operation.", exception);
        }
    }
}