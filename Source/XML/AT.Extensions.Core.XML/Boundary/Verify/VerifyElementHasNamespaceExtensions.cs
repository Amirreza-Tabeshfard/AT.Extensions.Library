using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementHasNamespaceExtensions
    {
    public static bool VerifyElementHasNamespace(this XDocument source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this XElement source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this XNode source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this XContainer source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this XmlDocument source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this XmlElement source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this XmlNode source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this string source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this StringBuilder source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this char[] source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this byte[] source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this Stream source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this MemoryStream source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this TextReader source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this FileInfo source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this Uri source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this HttpResponseMessage source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this HttpContent source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this DirectoryInfo source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this JsonDocument source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    public static bool VerifyElementHasNamespace(this object source)
        {
        return VerifyElementHasNamespacePrivate(source);
    }

    private static bool VerifyElementHasNamespacePrivate(object? __xmlSource)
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
            return e.Name.NamespaceName.Length > 0;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementHasNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementHasNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementHasNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementHasNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementHasNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementHasNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementHasNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementHasNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementHasNamespace could not complete the requested XML operation.", exception);
        }
    }
}