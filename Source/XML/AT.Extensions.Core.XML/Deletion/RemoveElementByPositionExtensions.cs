using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByPositionExtensions
    {
    public static XDocument RemoveElementByPosition(this XDocument source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this XElement source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this XNode source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this XContainer source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this XmlDocument source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this XmlElement source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this XmlNode source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this string source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this StringBuilder source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this char[] source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this byte[] source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this Stream source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this MemoryStream source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this TextReader source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this FileInfo source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this Uri source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this HttpResponseMessage source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this HttpContent source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this DirectoryInfo source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this JsonDocument source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    public static XDocument RemoveElementByPosition(this object source, int index)
        {
        return RemoveElementByPositionPrivate(source, index);
    }

    private static XDocument RemoveElementByPositionPrivate(object? __xmlSource, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (index < 0) return source;
            source.Descendants().ElementAtOrDefault(index)?.Remove();
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByPosition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByPosition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByPosition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByPosition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByPosition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByPosition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByPosition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByPosition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByPosition could not complete the requested XML operation.", exception);
        }
    }
}