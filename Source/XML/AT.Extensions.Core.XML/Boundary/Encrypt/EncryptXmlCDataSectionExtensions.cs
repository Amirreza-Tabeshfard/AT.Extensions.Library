using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlCDataSectionExtensions
    {
    public static XDocument EncryptXmlCDataSection(this object source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this XDocument source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this XElement source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this XNode source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this XContainer source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this XmlDocument source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this XmlElement source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this XmlNode source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this string source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this StringBuilder source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this char[] source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this byte[] source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this Stream source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this MemoryStream source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this TextReader source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this FileInfo source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this DirectoryInfo source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this Uri source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this HttpResponseMessage source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this HttpContent source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this JsonDocument source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    public static XDocument EncryptXmlCDataSection(this IEnumerable<XElement> source, string key)
        {
        return EncryptXmlCDataSectionPrivate(source, key);
    }

    private static XDocument EncryptXmlCDataSectionPrivate(object? __xmlSource, string key)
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
            throw new InvalidOperationException("A required argument for EncryptXmlCDataSection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlCDataSection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlCDataSection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlCDataSection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlCDataSection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlCDataSection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlCDataSection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlCDataSection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlCDataSection could not complete the requested XML operation.", exception);
        }
    }
}