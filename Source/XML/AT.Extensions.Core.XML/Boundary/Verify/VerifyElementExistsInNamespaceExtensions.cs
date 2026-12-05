using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementExistsInNamespaceExtensions
    {
    public static bool VerifyElementExistsInNamespace(this XDocument source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this XElement source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this XNode source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this XContainer source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this XmlDocument source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this XmlElement source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this XmlNode source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this string source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this StringBuilder source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this char[] source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this byte[] source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this Stream source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this MemoryStream source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this TextReader source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this FileInfo source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this Uri source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this HttpResponseMessage source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this HttpContent source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this DirectoryInfo source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this JsonDocument source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    public static bool VerifyElementExistsInNamespace(this object source, XNamespace xmlNamespace)
        {
        return VerifyElementExistsInNamespacePrivate(source, xmlNamespace);
    }

    private static bool VerifyElementExistsInNamespacePrivate(object? __xmlSource, XNamespace xmlNamespace)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return XmlExtensionRuntime.AllElements(source).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.Namespace == xmlNamespace;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementExistsInNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementExistsInNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementExistsInNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementExistsInNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementExistsInNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementExistsInNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementExistsInNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementExistsInNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementExistsInNamespace could not complete the requested XML operation.", exception);
        }
    }
}