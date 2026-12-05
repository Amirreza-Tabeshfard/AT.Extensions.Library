using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class VerifyElementsExistExtensions
    {
    public static IEnumerable<XElement> VerifyElementsExist(this XDocument source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this XElement source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this XNode source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this XContainer source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this XmlDocument source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this XmlElement source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this XmlNode source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this string source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this StringBuilder source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this char[] source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this byte[] source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this Stream source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this MemoryStream source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this TextReader source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this FileInfo source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this Uri source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this HttpResponseMessage source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this HttpContent source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this DirectoryInfo source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this JsonDocument source)
        {
        return VerifyElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> VerifyElementsExist(this object source)
        {
        return VerifyElementsExistPrivate(source);
    }

    private static IEnumerable<XElement> VerifyElementsExistPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementsExist was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementsExist is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementsExist.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementsExist.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementsExist.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementsExist completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementsExist.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementsExist could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementsExist could not complete the requested XML operation.", exception);
        }
    }
}