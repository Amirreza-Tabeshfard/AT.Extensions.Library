using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromEncryptedStreamExtensions
    {
    public static XDocument DecompressXmlFromEncryptedStream(this byte[] source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this MemoryStream source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this Stream source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this FileInfo source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this string source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this StringBuilder source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this XDocument source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this XElement source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this XmlDocument source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this XmlNode source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    public static XDocument DecompressXmlFromEncryptedStream(this object source, string key)
        {
        return DecompressXmlFromEncryptedStreamPrivate(source, key);
    }

    private static XDocument DecompressXmlFromEncryptedStreamPrivate(object? __xmlSource, string key)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as byte[];
            if (source is null)
                {
                if (__xmlSource is Stream __stream)
                    {
                    using var __memory = new MemoryStream();
                    __stream.CopyTo(__memory);
                    source = __memory.ToArray();
                }
                else if (__xmlSource is FileInfo __file) source = File.ReadAllBytes(__file.FullName);
                else source = Encoding.UTF8.GetBytes(XmlExtensionRuntime.ToXmlString(__xmlSource));
            }
            ArgumentNullException.ThrowIfNull(source);
            var decrypted = XmlExtensionRuntime.DecryptAes(source, key);
            return XmlExtensionRuntime.ToDocument(XmlExtensionRuntime.DecompressAuto(decrypted));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlFromEncryptedStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromEncryptedStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromEncryptedStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromEncryptedStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromEncryptedStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromEncryptedStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromEncryptedStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromEncryptedStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromEncryptedStream could not complete the requested XML operation.", exception);
        }
    }
}