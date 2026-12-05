using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidEmailExtensions
    {
    public static bool VerifyValidEmail(this object source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this XDocument source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this XElement source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this XNode source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this XContainer source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this XmlDocument source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this XmlElement source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this XmlNode source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this string source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this StringBuilder source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this char[] source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this byte[] source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this Stream source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this MemoryStream source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this TextReader source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this FileInfo source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this DirectoryInfo source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this Uri source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this HttpResponseMessage source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this HttpContent source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this JsonDocument source)
        {
        return VerifyValidEmailPrivate(source);
    }

    public static bool VerifyValidEmail(this IEnumerable<XElement> source)
        {
        return VerifyValidEmailPrivate(source);
    }

    private static bool VerifyValidEmailPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidEmail was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidEmail is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidEmail.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidEmail.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidEmail.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidEmail completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidEmail.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidEmail could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidEmail could not complete the requested XML operation.", exception);
        }
    }
}