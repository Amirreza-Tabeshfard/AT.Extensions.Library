using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementNotEmptyExtensions
    {
    public static bool VerifyElementNotEmpty(this XDocument source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this XElement source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this XNode source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this XContainer source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this XmlDocument source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this XmlElement source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this XmlNode source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this string source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this StringBuilder source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this char[] source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this byte[] source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this Stream source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this MemoryStream source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this TextReader source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this FileInfo source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this Uri source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this HttpResponseMessage source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this HttpContent source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this DirectoryInfo source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this JsonDocument source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    public static bool VerifyElementNotEmpty(this object source)
        {
        return VerifyElementNotEmptyPrivate(source);
    }

    private static bool VerifyElementNotEmptyPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return !string.IsNullOrWhiteSpace(value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementNotEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementNotEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementNotEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementNotEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementNotEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementNotEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementNotEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementNotEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementNotEmpty could not complete the requested XML operation.", exception);
        }
    }
}