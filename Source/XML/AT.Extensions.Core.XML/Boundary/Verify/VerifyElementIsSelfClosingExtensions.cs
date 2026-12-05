using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementIsSelfClosingExtensions
    {
    public static bool VerifyElementIsSelfClosing(this XDocument source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this XElement source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this XNode source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this XContainer source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this XmlDocument source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this XmlElement source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this XmlNode source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this string source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this StringBuilder source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this char[] source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this byte[] source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this Stream source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this MemoryStream source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this TextReader source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this FileInfo source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this Uri source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this HttpResponseMessage source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this HttpContent source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this DirectoryInfo source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this JsonDocument source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    public static bool VerifyElementIsSelfClosing(this object source)
        {
        return VerifyElementIsSelfClosingPrivate(source);
    }

    private static bool VerifyElementIsSelfClosingPrivate(object? __xmlSource)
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
            return !e.HasElements && !e.Nodes().Any();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementIsSelfClosing was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementIsSelfClosing is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementIsSelfClosing.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementIsSelfClosing.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementIsSelfClosing.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementIsSelfClosing completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementIsSelfClosing.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementIsSelfClosing could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementIsSelfClosing could not complete the requested XML operation.", exception);
        }
    }
}