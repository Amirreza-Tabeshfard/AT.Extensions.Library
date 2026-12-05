using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementWithEmptyValueExtensions
    {
    public static XDocument RemoveElementWithEmptyValue(this XDocument source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this XElement source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this XNode source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this XContainer source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this XmlDocument source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this XmlElement source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this XmlNode source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this string source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this StringBuilder source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this char[] source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this byte[] source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this Stream source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this MemoryStream source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this TextReader source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this FileInfo source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this Uri source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this HttpResponseMessage source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this HttpContent source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this DirectoryInfo source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this JsonDocument source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveElementWithEmptyValue(this object source)
        {
        return RemoveElementWithEmptyValuePrivate(source);
    }

    private static XDocument RemoveElementWithEmptyValuePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveElementWithEmptyValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementWithEmptyValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementWithEmptyValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementWithEmptyValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementWithEmptyValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementWithEmptyValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementWithEmptyValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementWithEmptyValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementWithEmptyValue could not complete the requested XML operation.", exception);
        }
    }
}