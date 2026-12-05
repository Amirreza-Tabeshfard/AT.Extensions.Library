using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyValidPasswordExtensions
    {
    public static bool VerifyValidPassword(this object source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this XDocument source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this XElement source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this XNode source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this XContainer source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this XmlDocument source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this XmlElement source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this XmlNode source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this string source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this StringBuilder source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this char[] source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this byte[] source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this Stream source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this MemoryStream source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this TextReader source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this FileInfo source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this DirectoryInfo source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this Uri source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this HttpResponseMessage source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this HttpContent source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this JsonDocument source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    public static bool VerifyValidPassword(this IEnumerable<XElement> source)
        {
        return VerifyValidPasswordPrivate(source);
    }

    private static bool VerifyValidPasswordPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return value.Length >= 8 && value.Any(char.IsUpper) && value.Any(char.IsLower) && value.Any(char.IsDigit) && value.Any(__LocalFunction0);

            Boolean __LocalFunction0(Char c)
                {
            return !char.IsLetterOrDigit(c);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyValidPassword was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyValidPassword is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyValidPassword.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyValidPassword.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyValidPassword.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyValidPassword completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyValidPassword.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyValidPassword could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyValidPassword could not complete the requested XML operation.", exception);
        }
    }
}