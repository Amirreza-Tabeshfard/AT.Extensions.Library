using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementValueInListExtensions
    {
    public static bool VerifyElementValueInList(this XDocument source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this XElement source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this XNode source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this XContainer source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this XmlDocument source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this XmlElement source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this XmlNode source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this string source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this StringBuilder source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this char[] source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this byte[] source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this Stream source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this MemoryStream source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this TextReader source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this FileInfo source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this Uri source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this HttpResponseMessage source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this HttpContent source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this DirectoryInfo source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this JsonDocument source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    public static bool VerifyElementValueInList(this object source, IEnumerable<string> allowedValues)
        {
        return VerifyElementValueInListPrivate(source, allowedValues);
    }

    private static bool VerifyElementValueInListPrivate(object? __xmlSource, IEnumerable<string> allowedValues)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return allowedValues.Contains(value, StringComparer.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementValueInList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementValueInList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementValueInList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementValueInList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementValueInList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementValueInList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementValueInList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementValueInList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementValueInList could not complete the requested XML operation.", exception);
        }
    }
}