using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Encrypt;

public static class EncryptXmlWithoutNamespacesExtensions
    {
    public static XDocument EncryptXmlWithoutNamespaces(this object source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this XDocument source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this XElement source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this XNode source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this XContainer source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this XmlDocument source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this XmlElement source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this XmlNode source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this string source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this StringBuilder source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this char[] source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this byte[] source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this Stream source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this MemoryStream source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this TextReader source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this FileInfo source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this DirectoryInfo source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this Uri source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this HttpResponseMessage source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this HttpContent source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this JsonDocument source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    public static XDocument EncryptXmlWithoutNamespaces(this IEnumerable<XElement> source, string key)
        {
        return EncryptXmlWithoutNamespacesPrivate(source, key);
    }

    private static XDocument EncryptXmlWithoutNamespacesPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            foreach (var element in document.Descendants().ToList())
                    {
                element.Name = element.Name.LocalName;
                foreach (var attribute in element.Attributes().Where(__LocalFunction0).ToList())
                        {
                    var name = attribute.Name.LocalName;
                    var value = attribute.Value;
                    attribute.Remove();
                if (!attribute.IsNamespaceDeclaration) element.SetAttributeValue(name, value);
                }

                    Boolean __LocalFunction0(XAttribute a)
                    {
                return a.IsNamespaceDeclaration || a.Name.Namespace != XNamespace.None;
            }
            }
            var cipher = XmlExtensionRuntime.EncryptAes(Encoding.UTF8.GetBytes(document.ToString(SaveOptions.DisableFormatting)), key);
            return new XDocument(new XElement("EncryptedXml", Convert.ToBase64String(cipher)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EncryptXmlWithoutNamespaces was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EncryptXmlWithoutNamespaces is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EncryptXmlWithoutNamespaces.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EncryptXmlWithoutNamespaces.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EncryptXmlWithoutNamespaces.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EncryptXmlWithoutNamespaces completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EncryptXmlWithoutNamespaces.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EncryptXmlWithoutNamespaces could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EncryptXmlWithoutNamespaces could not complete the requested XML operation.", exception);
        }
    }
}