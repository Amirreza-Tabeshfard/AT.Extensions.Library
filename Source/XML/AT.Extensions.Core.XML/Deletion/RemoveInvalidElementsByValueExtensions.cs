using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveInvalidElementsByValueExtensions
    {
    public static XDocument RemoveInvalidElementsByValue(this XDocument source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this XElement source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this XNode source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this XContainer source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this XmlDocument source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this XmlElement source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this XmlNode source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this string source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this StringBuilder source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this char[] source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this byte[] source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this Stream source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this MemoryStream source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this TextReader source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this FileInfo source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this Uri source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this HttpResponseMessage source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this HttpContent source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this DirectoryInfo source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this JsonDocument source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    public static XDocument RemoveInvalidElementsByValue(this object source)
        {
        return RemoveInvalidElementsByValuePrivate(source);
    }

    private static XDocument RemoveInvalidElementsByValuePrivate(object? __xmlSource)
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
            return !e.HasElements && string.IsNullOrWhiteSpace(e.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveInvalidElementsByValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveInvalidElementsByValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveInvalidElementsByValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveInvalidElementsByValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveInvalidElementsByValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveInvalidElementsByValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveInvalidElementsByValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveInvalidElementsByValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveInvalidElementsByValue could not complete the requested XML operation.", exception);
        }
    }
}