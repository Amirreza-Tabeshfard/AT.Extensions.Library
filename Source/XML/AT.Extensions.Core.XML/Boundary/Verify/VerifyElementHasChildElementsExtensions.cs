using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementHasChildElementsExtensions
    {
    public static bool VerifyElementHasChildElements(this XDocument source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this XElement source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this XNode source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this XContainer source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this XmlDocument source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this XmlElement source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this XmlNode source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this string source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this StringBuilder source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this char[] source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this byte[] source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this Stream source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this MemoryStream source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this TextReader source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this FileInfo source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this Uri source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this HttpResponseMessage source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this HttpContent source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this DirectoryInfo source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this JsonDocument source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    public static bool VerifyElementHasChildElements(this object source)
        {
        return VerifyElementHasChildElementsPrivate(source);
    }

    private static bool VerifyElementHasChildElementsPrivate(object? __xmlSource)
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
            return e.Elements().Any();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementHasChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementHasChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementHasChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementHasChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementHasChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementHasChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementHasChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementHasChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementHasChildElements could not complete the requested XML operation.", exception);
        }
    }
}