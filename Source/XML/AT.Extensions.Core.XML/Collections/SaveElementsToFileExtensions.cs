using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SaveElementsToFileExtensions
    {
    public static bool SaveElementsToFile(this XDocument source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this XElement source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this XNode source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this XContainer source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this XmlDocument source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this XmlElement source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this XmlNode source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this string source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this StringBuilder source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this char[] source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this byte[] source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this Stream source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this MemoryStream source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this TextReader source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this FileInfo source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this Uri source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this HttpResponseMessage source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this HttpContent source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this DirectoryInfo source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this JsonDocument source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    public static bool SaveElementsToFile(this object source, string filePath)
        {
        return SaveElementsToFilePrivate(source, filePath);
    }

    private static bool SaveElementsToFilePrivate(object? __xmlSource, string filePath)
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
            throw new InvalidOperationException("A required argument for SaveElementsToFile was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SaveElementsToFile is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SaveElementsToFile.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SaveElementsToFile.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SaveElementsToFile.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SaveElementsToFile completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SaveElementsToFile.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SaveElementsToFile could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SaveElementsToFile could not complete the requested XML operation.", exception);
        }
    }
}