using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlFromSignedBytesExtensions
    {
    public static XDocument DecompressXmlFromSignedBytes(this byte[] source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this MemoryStream source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this Stream source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this FileInfo source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this string source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this StringBuilder source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this XDocument source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this XElement source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this XmlDocument source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this XmlNode source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    public static XDocument DecompressXmlFromSignedBytes(this object source, Func<byte[], bool> signatureVerifier)
        {
        return DecompressXmlFromSignedBytesPrivate(source, signatureVerifier);
    }

    private static XDocument DecompressXmlFromSignedBytesPrivate(object? __xmlSource, Func<byte[], bool> signatureVerifier)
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
            ArgumentNullException.ThrowIfNull(signatureVerifier);
            if (!signatureVerifier(source)) throw new CryptographicException("The XML signature verification failed.");
            return XmlExtensionRuntime.ToDocument(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DecompressXmlFromSignedBytes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlFromSignedBytes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlFromSignedBytes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlFromSignedBytes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlFromSignedBytes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlFromSignedBytes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlFromSignedBytes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlFromSignedBytes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlFromSignedBytes could not complete the requested XML operation.", exception);
        }
    }
}