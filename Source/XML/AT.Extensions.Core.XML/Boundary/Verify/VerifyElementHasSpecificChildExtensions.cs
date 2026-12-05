using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementHasSpecificChildExtensions
    {
    public static bool VerifyElementHasSpecificChild(this XDocument source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this XElement source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this XNode source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this XContainer source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this XmlDocument source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this XmlElement source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this XmlNode source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this string source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this StringBuilder source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this char[] source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this byte[] source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this Stream source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this MemoryStream source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this TextReader source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this FileInfo source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this Uri source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this HttpResponseMessage source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this HttpContent source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this DirectoryInfo source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this JsonDocument source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    public static bool VerifyElementHasSpecificChild(this object source, string childElementName)
        {
        return VerifyElementHasSpecificChildPrivate(source, childElementName);
    }

    private static bool VerifyElementHasSpecificChildPrivate(object? __xmlSource, string childElementName)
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
                Boolean __LocalFunction1(XElement child)
                    {
                return child.Name.LocalName == childElementName;
                }
            return e.Elements().Any(__LocalFunction1);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementHasSpecificChild was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementHasSpecificChild is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementHasSpecificChild.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementHasSpecificChild.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementHasSpecificChild.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementHasSpecificChild completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementHasSpecificChild.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementHasSpecificChild could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementHasSpecificChild could not complete the requested XML operation.", exception);
        }
    }
}