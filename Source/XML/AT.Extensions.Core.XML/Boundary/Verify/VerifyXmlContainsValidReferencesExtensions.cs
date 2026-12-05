using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlContainsValidReferencesExtensions
    {
    public static bool VerifyXmlContainsValidReferences(this XDocument source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this XElement source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this XNode source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this XContainer source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this XmlDocument source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this XmlElement source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this XmlNode source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this string source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this StringBuilder source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this char[] source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this byte[] source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this Stream source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this MemoryStream source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this TextReader source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this FileInfo source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this Uri source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this HttpResponseMessage source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this HttpContent source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this DirectoryInfo source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this JsonDocument source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    public static bool VerifyXmlContainsValidReferences(this object source)
        {
        return VerifyXmlContainsValidReferencesPrivate(source);
    }

    private static bool VerifyXmlContainsValidReferencesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            try { _ = XmlExtensionRuntime.ToDocument(source); return true; }
            catch (XmlException) { return false; }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlContainsValidReferences was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlContainsValidReferences is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlContainsValidReferences.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlContainsValidReferences.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlContainsValidReferences.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlContainsValidReferences completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlContainsValidReferences.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlContainsValidReferences could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlContainsValidReferences could not complete the requested XML operation.", exception);
        }
    }
}