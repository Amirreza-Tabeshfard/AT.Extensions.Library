using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByLengthExtensions
    {
    public static XDocument RemoveElementByLength(this XDocument source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this XElement source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this XNode source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this XContainer source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this XmlDocument source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this XmlElement source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this XmlNode source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this string source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this StringBuilder source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this char[] source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this byte[] source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this Stream source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this MemoryStream source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this TextReader source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this FileInfo source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this Uri source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this HttpResponseMessage source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this HttpContent source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this DirectoryInfo source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this JsonDocument source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    public static XDocument RemoveElementByLength(this object source, int maximumLength)
        {
        return RemoveElementByLengthPrivate(source, maximumLength);
    }

    private static XDocument RemoveElementByLengthPrivate(object? __xmlSource, int maximumLength)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return e.Value.Length > maximumLength;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByLength was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByLength is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByLength.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByLength.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByLength.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByLength completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByLength.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByLength could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByLength could not complete the requested XML operation.", exception);
        }
    }
}