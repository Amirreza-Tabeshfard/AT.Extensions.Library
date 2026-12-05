using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decrypt;

public static class DecryptXmlWithKeyDerivationExtensions
    {
    public static XDocument DecryptXmlWithKeyDerivation(this object source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this XDocument source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this XElement source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this XNode source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this XContainer source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this XmlDocument source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this XmlElement source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this XmlNode source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this string source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this StringBuilder source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this char[] source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this byte[] source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this Stream source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this MemoryStream source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this TextReader source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this FileInfo source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this DirectoryInfo source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this Uri source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this HttpResponseMessage source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this HttpContent source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this JsonDocument source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    public static XDocument DecryptXmlWithKeyDerivation(this IEnumerable<XElement> source, string key)
        {
        return DecryptXmlWithKeyDerivationPrivate(source, key);
    }

    private static XDocument DecryptXmlWithKeyDerivationPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var plain = XmlExtensionRuntime.DecryptAes(XmlExtensionRuntime.EncryptedBytes(source), key);
            return XmlExtensionRuntime.ToDocument(plain);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecryptXmlWithKeyDerivation was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecryptXmlWithKeyDerivation is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecryptXmlWithKeyDerivation.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecryptXmlWithKeyDerivation.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecryptXmlWithKeyDerivation.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecryptXmlWithKeyDerivation completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecryptXmlWithKeyDerivation.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecryptXmlWithKeyDerivation could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecryptXmlWithKeyDerivation could not complete the requested XML operation.", exception);
        }
    }
}