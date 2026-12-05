using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementExistsExtensions
    {
    public static bool VerifyElementExists(this XDocument source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this XElement source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this XNode source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this XContainer source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this XmlDocument source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this XmlElement source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this XmlNode source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this string source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this StringBuilder source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this char[] source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this byte[] source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this Stream source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this MemoryStream source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this TextReader source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this FileInfo source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this Uri source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this HttpResponseMessage source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this HttpContent source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this DirectoryInfo source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this JsonDocument source)
        {
        return VerifyElementExistsPrivate(source);
    }

    public static bool VerifyElementExists(this object source)
        {
        return VerifyElementExistsPrivate(source);
    }

    private static bool VerifyElementExistsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return XmlExtensionRuntime.AllElements(source).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementExists was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementExists is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementExists.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementExists.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementExists.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementExists completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementExists.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementExists could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementExists could not complete the requested XML operation.", exception);
        }
    }
}