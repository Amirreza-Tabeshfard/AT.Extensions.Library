using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByValueExtensions
    {
    public static XDocument RemoveElementByValue(this XDocument source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this XElement source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this XNode source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this XContainer source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this XmlDocument source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this XmlElement source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this XmlNode source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this string source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this StringBuilder source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this char[] source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this byte[] source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this Stream source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this MemoryStream source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this TextReader source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this FileInfo source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this Uri source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this HttpResponseMessage source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this HttpContent source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this DirectoryInfo source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this JsonDocument source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    public static XDocument RemoveElementByValue(this object source, string value)
        {
        return RemoveElementByValuePrivate(source, value);
    }

    private static XDocument RemoveElementByValuePrivate(object? __xmlSource, string value)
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
            return string.Equals(e.Value, value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByValue could not complete the requested XML operation.", exception);
        }
    }
}