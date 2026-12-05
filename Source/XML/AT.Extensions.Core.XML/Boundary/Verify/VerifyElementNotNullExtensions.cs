using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementNotNullExtensions
    {
    public static bool VerifyElementNotNull(this XDocument source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this XElement source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this XNode source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this XContainer source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this XmlDocument source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this XmlElement source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this XmlNode source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this string source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this StringBuilder source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this char[] source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this byte[] source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this Stream source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this MemoryStream source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this TextReader source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this FileInfo source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this Uri source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this HttpResponseMessage source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this HttpContent source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this DirectoryInfo source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this JsonDocument source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    public static bool VerifyElementNotNull(this object source)
        {
        return VerifyElementNotNullPrivate(source);
    }

    private static bool VerifyElementNotNullPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Root is not null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementNotNull was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementNotNull is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementNotNull.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementNotNull.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementNotNull.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementNotNull completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementNotNull.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementNotNull could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementNotNull could not complete the requested XML operation.", exception);
        }
    }
}