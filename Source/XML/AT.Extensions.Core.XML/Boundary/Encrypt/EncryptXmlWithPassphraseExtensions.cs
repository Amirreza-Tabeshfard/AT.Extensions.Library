using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlWithPassphraseExtensions
    {
    public static XDocument EncryptXmlWithPassphrase(this object source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this XDocument source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this XElement source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this XNode source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this XContainer source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this XmlDocument source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this XmlElement source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this XmlNode source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this string source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this StringBuilder source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this char[] source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this byte[] source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this Stream source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this MemoryStream source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this TextReader source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this FileInfo source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this DirectoryInfo source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this Uri source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this HttpResponseMessage source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this HttpContent source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this JsonDocument source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    public static XDocument EncryptXmlWithPassphrase(this IEnumerable<XElement> source, string key)
        {
        return EncryptXmlWithPassphrasePrivate(source, key);
    }

    private static XDocument EncryptXmlWithPassphrasePrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var plain = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(source));
            var cipher = XmlExtensionRuntime.EncryptAes(plain, key);
            return new XDocument(new XElement("EncryptedXml", Convert.ToBase64String(cipher)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlWithPassphrase was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlWithPassphrase is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlWithPassphrase.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlWithPassphrase.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlWithPassphrase.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlWithPassphrase completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlWithPassphrase.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlWithPassphrase could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlWithPassphrase could not complete the requested XML operation.", exception);
        }
    }
}