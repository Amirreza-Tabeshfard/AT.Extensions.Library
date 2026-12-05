using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementHasNoChildrenExtensions
    {
    public static bool VerifyElementHasNoChildren(this XDocument source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this XElement source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this XNode source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this XContainer source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this XmlDocument source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this XmlElement source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this XmlNode source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this string source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this StringBuilder source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this char[] source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this byte[] source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this Stream source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this MemoryStream source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this TextReader source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this FileInfo source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this Uri source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this HttpResponseMessage source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this HttpContent source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this DirectoryInfo source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this JsonDocument source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    public static bool VerifyElementHasNoChildren(this object source)
        {
        return VerifyElementHasNoChildrenPrivate(source);
    }

    private static bool VerifyElementHasNoChildrenPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return XmlExtensionRuntime.AllElements(source).All(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementHasNoChildren was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementHasNoChildren is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementHasNoChildren.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementHasNoChildren.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementHasNoChildren.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementHasNoChildren completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementHasNoChildren.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementHasNoChildren could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementHasNoChildren could not complete the requested XML operation.", exception);
        }
    }
}