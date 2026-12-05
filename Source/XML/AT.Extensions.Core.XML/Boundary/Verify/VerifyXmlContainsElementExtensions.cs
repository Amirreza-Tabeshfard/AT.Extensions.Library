using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlContainsElementExtensions
    {
    public static bool VerifyXmlContainsElement(this XDocument source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this XElement source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this XNode source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this XContainer source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this XmlDocument source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this XmlElement source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this XmlNode source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this string source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this StringBuilder source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this char[] source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this byte[] source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this Stream source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this MemoryStream source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this TextReader source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this FileInfo source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this Uri source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this HttpResponseMessage source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this HttpContent source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this DirectoryInfo source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this JsonDocument source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    public static bool VerifyXmlContainsElement(this object source, string elementName)
        {
        return VerifyXmlContainsElementPrivate(source, elementName);
    }

    private static bool VerifyXmlContainsElementPrivate(object? __xmlSource, string elementName)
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
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlContainsElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlContainsElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlContainsElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlContainsElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlContainsElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlContainsElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlContainsElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlContainsElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlContainsElement could not complete the requested XML operation.", exception);
        }
    }
}