using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlContainsValidCDATAExtensions
    {
    public static bool VerifyXmlContainsValidCDATA(this XDocument source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this XElement source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this XNode source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this XContainer source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this XmlDocument source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this XmlElement source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this XmlNode source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this string source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this StringBuilder source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this char[] source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this byte[] source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this Stream source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this MemoryStream source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this TextReader source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this FileInfo source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this Uri source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this HttpResponseMessage source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this HttpContent source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this DirectoryInfo source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this JsonDocument source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    public static bool VerifyXmlContainsValidCDATA(this object source)
        {
        return VerifyXmlContainsValidCDATAPrivate(source);
    }

    private static bool VerifyXmlContainsValidCDATAPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.DescendantNodes().OfType<XCData>().Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlContainsValidCDATA was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlContainsValidCDATA is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlContainsValidCDATA.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlContainsValidCDATA.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlContainsValidCDATA.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlContainsValidCDATA completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlContainsValidCDATA.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlContainsValidCDATA could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlContainsValidCDATA could not complete the requested XML operation.", exception);
        }
    }
}