using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByPartialValueExtensions
    {
    public static XDocument RemoveElementByPartialValue(this XDocument source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this XElement source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this XNode source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this XContainer source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this XmlDocument source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this XmlElement source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this XmlNode source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this string source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this StringBuilder source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this char[] source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this byte[] source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this Stream source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this MemoryStream source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this TextReader source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this FileInfo source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this Uri source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this HttpResponseMessage source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this HttpContent source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this DirectoryInfo source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this JsonDocument source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    public static XDocument RemoveElementByPartialValue(this object source, string value)
        {
        return RemoveElementByPartialValuePrivate(source, value);
    }

    private static XDocument RemoveElementByPartialValuePrivate(object? __xmlSource, string value)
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
            return e.Value.Contains(value, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByPartialValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByPartialValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByPartialValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByPartialValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByPartialValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByPartialValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByPartialValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByPartialValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByPartialValue could not complete the requested XML operation.", exception);
        }
    }
}