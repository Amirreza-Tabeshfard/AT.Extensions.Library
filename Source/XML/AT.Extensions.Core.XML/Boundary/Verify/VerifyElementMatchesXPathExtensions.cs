using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementMatchesXPathExtensions
    {
    public static bool VerifyElementMatchesXPath(this XDocument source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this XElement source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this XNode source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this XContainer source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this XmlDocument source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this XmlElement source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this XmlNode source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this string source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this StringBuilder source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this char[] source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this byte[] source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this Stream source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this MemoryStream source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this TextReader source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this FileInfo source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this Uri source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this HttpResponseMessage source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this HttpContent source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this DirectoryInfo source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this JsonDocument source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    public static bool VerifyElementMatchesXPath(this object source, string xpath)
        {
        return VerifyElementMatchesXPathPrivate(source, xpath);
    }

    private static bool VerifyElementMatchesXPathPrivate(object? __xmlSource, string xpath)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.XPathSelectElements(xpath).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementMatchesXPath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementMatchesXPath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementMatchesXPath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementMatchesXPath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementMatchesXPath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementMatchesXPath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementMatchesXPath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementMatchesXPath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementMatchesXPath could not complete the requested XML operation.", exception);
        }
    }
}