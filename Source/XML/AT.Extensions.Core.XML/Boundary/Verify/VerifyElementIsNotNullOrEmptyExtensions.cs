using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementIsNotNullOrEmptyExtensions
    {
    public static bool VerifyElementIsNotNullOrEmpty(this XDocument source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this XElement source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this XNode source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this XContainer source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this XmlDocument source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this XmlElement source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this XmlNode source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this string source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this StringBuilder source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this char[] source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this byte[] source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this Stream source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this MemoryStream source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this TextReader source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this FileInfo source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this Uri source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this HttpResponseMessage source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this HttpContent source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this DirectoryInfo source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this JsonDocument source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    public static bool VerifyElementIsNotNullOrEmpty(this object source)
        {
        return VerifyElementIsNotNullOrEmptyPrivate(source);
    }

    private static bool VerifyElementIsNotNullOrEmptyPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for VerifyElementIsNotNullOrEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementIsNotNullOrEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementIsNotNullOrEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementIsNotNullOrEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementIsNotNullOrEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementIsNotNullOrEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementIsNotNullOrEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementIsNotNullOrEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementIsNotNullOrEmpty could not complete the requested XML operation.", exception);
        }
    }
}