using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlContainsElementWithSpecificValueExtensions
    {
    public static bool VerifyXmlContainsElementWithSpecificValue(this XDocument source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this XElement source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this XNode source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this XContainer source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this XmlDocument source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this XmlElement source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this XmlNode source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this string source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this StringBuilder source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this char[] source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this byte[] source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this Stream source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this MemoryStream source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this TextReader source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this FileInfo source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this Uri source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this HttpResponseMessage source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this HttpContent source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this DirectoryInfo source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this JsonDocument source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    public static bool VerifyXmlContainsElementWithSpecificValue(this object source, string elementName, string expectedValue)
        {
        return VerifyXmlContainsElementWithSpecificValuePrivate(source, elementName, expectedValue);
    }

    private static bool VerifyXmlContainsElementWithSpecificValuePrivate(object? __xmlSource, string elementName, string expectedValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName && e.Value == expectedValue;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlContainsElementWithSpecificValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlContainsElementWithSpecificValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlContainsElementWithSpecificValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlContainsElementWithSpecificValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlContainsElementWithSpecificValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlContainsElementWithSpecificValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlContainsElementWithSpecificValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlContainsElementWithSpecificValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlContainsElementWithSpecificValue could not complete the requested XML operation.", exception);
        }
    }
}