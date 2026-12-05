using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveAllElementsWithSpecificValueExtensions
    {
    public static XDocument RemoveAllElementsWithSpecificValue(this XDocument source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this XElement source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this XNode source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this XContainer source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this XmlDocument source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this XmlElement source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this XmlNode source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this string source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this StringBuilder source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this char[] source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this byte[] source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this Stream source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this MemoryStream source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this TextReader source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this FileInfo source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this Uri source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this HttpResponseMessage source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this HttpContent source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this DirectoryInfo source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this JsonDocument source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    public static XDocument RemoveAllElementsWithSpecificValue(this object source, string value)
        {
        return RemoveAllElementsWithSpecificValuePrivate(source, value);
    }

    private static XDocument RemoveAllElementsWithSpecificValuePrivate(object? __xmlSource, string value)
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
            throw new InvalidOperationException("A required argument for RemoveAllElementsWithSpecificValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAllElementsWithSpecificValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAllElementsWithSpecificValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAllElementsWithSpecificValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAllElementsWithSpecificValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAllElementsWithSpecificValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAllElementsWithSpecificValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAllElementsWithSpecificValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAllElementsWithSpecificValue could not complete the requested XML operation.", exception);
        }
    }
}