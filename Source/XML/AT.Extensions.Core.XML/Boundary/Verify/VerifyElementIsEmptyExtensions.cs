using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementIsEmptyExtensions
    {
    public static bool VerifyElementIsEmpty(this XDocument source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this XElement source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this XNode source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this XContainer source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this XmlDocument source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this XmlElement source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this XmlNode source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this string source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this StringBuilder source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this char[] source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this byte[] source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this Stream source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this MemoryStream source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this TextReader source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this FileInfo source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this Uri source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this HttpResponseMessage source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this HttpContent source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this DirectoryInfo source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this JsonDocument source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    public static bool VerifyElementIsEmpty(this object source)
        {
        return VerifyElementIsEmptyPrivate(source);
    }

    private static bool VerifyElementIsEmptyPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return string.IsNullOrWhiteSpace(value) && !XmlExtensionRuntime.AllElements(source).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.HasElements;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementIsEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementIsEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementIsEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementIsEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementIsEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementIsEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementIsEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementIsEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementIsEmpty could not complete the requested XML operation.", exception);
        }
    }
}