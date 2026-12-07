using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;
using Snappier;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlUsingSnappyExtensions
{
    public static XDocument DecompressXmlUsingSnappy(this byte[] source)
    {
        return DecompressXmlUsingSnappyPrivate(source, DecompressSnappyBytes);
    }

    public static XDocument DecompressXmlUsingSnappy(this MemoryStream source)
    {
        return DecompressXmlUsingSnappyPrivate(source, DecompressSnappyBytes);
    }

    public static XDocument DecompressXmlUsingSnappy(this Stream source)
    {
        return DecompressXmlUsingSnappyPrivate(source, DecompressSnappyBytes);
    }

    public static XDocument DecompressXmlUsingSnappy(this FileInfo source)
    {
        return DecompressXmlUsingSnappyPrivate(source, DecompressSnappyBytes);
    }

    public static XDocument DecompressXmlUsingSnappy(this byte[] source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this MemoryStream source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this Stream source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this FileInfo source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this string source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this StringBuilder source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this XDocument source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this XElement source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this XmlDocument source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this XmlNode source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlUsingSnappy(this object source, Func<byte[], byte[]> decompressor)
    {
        return DecompressXmlUsingSnappyPrivate(source, decompressor);
    }

    private static byte[] DecompressSnappyBytes(byte[] source)
    {
        using var inputStream = new MemoryStream(source, writable: false);
        using var decompressionStream = new SnappyStream(inputStream, CompressionMode.Decompress);
        using var outputStream = new MemoryStream();
        decompressionStream.CopyTo(outputStream);
        return outputStream.ToArray();
    }

    private static XDocument DecompressXmlUsingSnappyPrivate(object? __xmlSource, Func<byte[], byte[]> decompressor)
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
            ArgumentNullException.ThrowIfNull(decompressor);
            return XmlExtensionRuntime.ToDocument(decompressor(source));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
        {
            throw new InvalidOperationException("A required argument for DecompressXmlUsingSnappy was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
        {
            throw new InvalidOperationException("An argument supplied to DecompressXmlUsingSnappy is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
        {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlUsingSnappy.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlUsingSnappy.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlUsingSnappy.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
        {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlUsingSnappy completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlUsingSnappy.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
        {
            throw new InvalidOperationException("The XML operation DecompressXmlUsingSnappy could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
        {
            throw new InvalidOperationException("DecompressXmlUsingSnappy could not complete the requested XML operation.", exception);
        }
    }
}