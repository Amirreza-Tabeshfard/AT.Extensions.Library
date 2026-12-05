using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlWithTwoFactorExtensions
    {
    public static byte[] EncryptXmlWithTwoFactor(this object source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this XDocument source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this XElement source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this XNode source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this XContainer source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this XmlDocument source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this XmlElement source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this XmlNode source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this string source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this StringBuilder source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this char[] source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this byte[] source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this Stream source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this MemoryStream source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this TextReader source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this FileInfo source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this DirectoryInfo source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this Uri source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this HttpResponseMessage source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this HttpContent source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this JsonDocument source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    public static byte[] EncryptXmlWithTwoFactor(this IEnumerable<XElement> source, string key, string secondFactor)
        {
        return EncryptXmlWithTwoFactorPrivate(source, key, secondFactor);
    }

    private static byte[] EncryptXmlWithTwoFactorPrivate(object? __xmlSource, string key, string secondFactor)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(secondFactor)) throw new ArgumentException("A second factor is required.", nameof(secondFactor));
            return XmlExtensionRuntime.EncryptAes(Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source)), key + ":" + secondFactor);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlWithTwoFactor was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlWithTwoFactor is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlWithTwoFactor.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlWithTwoFactor.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlWithTwoFactor.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlWithTwoFactor completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlWithTwoFactor.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlWithTwoFactor could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlWithTwoFactor could not complete the requested XML operation.", exception);
        }
    }
}