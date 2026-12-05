using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByValueAndIndexExtensions
    {
    public static XDocument RemoveElementByValueAndIndex(this XDocument source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this XElement source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this XNode source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this XContainer source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this XmlDocument source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this XmlElement source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this XmlNode source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this string source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this StringBuilder source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this char[] source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this byte[] source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this Stream source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this MemoryStream source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this TextReader source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this FileInfo source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this Uri source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this HttpResponseMessage source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this HttpContent source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this DirectoryInfo source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this JsonDocument source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    public static XDocument RemoveElementByValueAndIndex(this object source, string value, int index)
        {
        return RemoveElementByValueAndIndexPrivate(source, value, index);
    }

    private static XDocument RemoveElementByValueAndIndexPrivate(object? __xmlSource, string value, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (index < 0) return source;
            source.Descendants().Where(__LocalFunction0).ElementAtOrDefault(index)?.Remove();
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Contains(value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByValueAndIndex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByValueAndIndex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByValueAndIndex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByValueAndIndex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByValueAndIndex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByValueAndIndex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByValueAndIndex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByValueAndIndex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByValueAndIndex could not complete the requested XML operation.", exception);
        }
    }
}