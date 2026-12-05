using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SaveElementsToStreamExtensions
    {
    public static bool SaveElementsToStream(this XDocument source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this XElement source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this XNode source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this XContainer source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this XmlDocument source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this XmlElement source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this XmlNode source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this string source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this StringBuilder source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this char[] source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this byte[] source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this Stream source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this MemoryStream source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this TextReader source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this FileInfo source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this Uri source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this HttpResponseMessage source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this HttpContent source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this DirectoryInfo source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this JsonDocument source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    public static bool SaveElementsToStream(this object source, Stream destination)
        {
        return SaveElementsToStreamPrivate(source, destination);
    }

    private static bool SaveElementsToStreamPrivate(object? __xmlSource, Stream destination)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(destination);
            var document = source is XDocument existingDocument ? existingDocument : source is XElement sourceElement ? new XDocument(new XElement(sourceElement)) : throw new InvalidOperationException("The XML container type is not supported for document output.");
            document.Save(destination);
                        return true;
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for SaveElementsToStream was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SaveElementsToStream is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SaveElementsToStream.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SaveElementsToStream.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SaveElementsToStream.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SaveElementsToStream completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SaveElementsToStream.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SaveElementsToStream could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SaveElementsToStream could not complete the requested XML operation.", exception);
        }
    }
}