using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Decompress;

public static class DecompressXmlWithCustomAlgorithmExtensions
    {
    public static XDocument DecompressXmlWithCustomAlgorithm(this byte[] source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this MemoryStream source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this Stream source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this FileInfo source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this string source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this StringBuilder source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this XDocument source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this XElement source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this XmlDocument source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this XmlNode source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    public static XDocument DecompressXmlWithCustomAlgorithm(this object source, Func<byte[], byte[]> decompressor)
        {
        return DecompressXmlWithCustomAlgorithmPrivate(source, decompressor);
    }

    private static XDocument DecompressXmlWithCustomAlgorithmPrivate(object? __xmlSource, Func<byte[], byte[]> decompressor)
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
            throw new InvalidOperationException("A required argument for DecompressXmlWithCustomAlgorithm was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DecompressXmlWithCustomAlgorithm is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DecompressXmlWithCustomAlgorithm.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DecompressXmlWithCustomAlgorithm.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DecompressXmlWithCustomAlgorithm.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DecompressXmlWithCustomAlgorithm completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DecompressXmlWithCustomAlgorithm.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DecompressXmlWithCustomAlgorithm could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DecompressXmlWithCustomAlgorithm could not complete the requested XML operation.", exception);
        }
    }
}