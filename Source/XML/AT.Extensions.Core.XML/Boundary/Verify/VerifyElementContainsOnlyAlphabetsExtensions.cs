using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementContainsOnlyAlphabetsExtensions
    {
    public static bool VerifyElementContainsOnlyAlphabets(this XDocument source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this XElement source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this XNode source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this XContainer source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this XmlDocument source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this XmlElement source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this XmlNode source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this string source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this StringBuilder source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this char[] source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this byte[] source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this Stream source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this MemoryStream source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this TextReader source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this FileInfo source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this Uri source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this HttpResponseMessage source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this HttpContent source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this DirectoryInfo source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this JsonDocument source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    public static bool VerifyElementContainsOnlyAlphabets(this object source)
        {
        return VerifyElementContainsOnlyAlphabetsPrivate(source);
    }

    private static bool VerifyElementContainsOnlyAlphabetsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return value.Length > 0 && Regex.IsMatch(value, "^[A-Za-z]+$", RegexOptions.CultureInvariant);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementContainsOnlyAlphabets was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementContainsOnlyAlphabets is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementContainsOnlyAlphabets.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementContainsOnlyAlphabets.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementContainsOnlyAlphabets.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementContainsOnlyAlphabets completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementContainsOnlyAlphabets.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementContainsOnlyAlphabets could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementContainsOnlyAlphabets could not complete the requested XML operation.", exception);
        }
    }
}