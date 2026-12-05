using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class WriteElementsToFileExtensions
    {
    public static bool WriteElementsToFile(this XDocument source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this XElement source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this XNode source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this XContainer source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this XmlDocument source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this XmlElement source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this XmlNode source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this string source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this StringBuilder source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this char[] source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this byte[] source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this Stream source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this MemoryStream source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this TextReader source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this FileInfo source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this Uri source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this HttpResponseMessage source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this HttpContent source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this DirectoryInfo source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this JsonDocument source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    public static bool WriteElementsToFile(this object source, string filePath)
        {
        return WriteElementsToFilePrivate(source, filePath);
    }

    private static bool WriteElementsToFilePrivate(object? __xmlSource, string filePath)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("A file path is required.", nameof(filePath));
            var document = source is XDocument existingDocument ? existingDocument : source is XElement sourceElement ? new XDocument(new XElement(sourceElement)) : throw new InvalidOperationException("The XML container type is not supported for document output.");
            document.Save(filePath);
                        return true;
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for WriteElementsToFile was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to WriteElementsToFile is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for WriteElementsToFile.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for WriteElementsToFile.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during WriteElementsToFile.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before WriteElementsToFile completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by WriteElementsToFile.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation WriteElementsToFile could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("WriteElementsToFile could not complete the requested XML operation.", exception);
        }
    }
}