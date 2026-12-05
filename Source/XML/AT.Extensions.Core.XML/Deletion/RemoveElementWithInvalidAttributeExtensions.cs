using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementWithInvalidAttributeExtensions
    {
    public static XDocument RemoveElementWithInvalidAttribute(this XDocument source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this XElement source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this XNode source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this XContainer source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this XmlDocument source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this XmlElement source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this XmlNode source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this string source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this StringBuilder source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this char[] source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this byte[] source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this Stream source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this MemoryStream source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this TextReader source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this FileInfo source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this Uri source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this HttpResponseMessage source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this HttpContent source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this DirectoryInfo source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this JsonDocument source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    public static XDocument RemoveElementWithInvalidAttribute(this object source, Func<XElement, bool> isInvalid)
        {
        return RemoveElementWithInvalidAttributePrivate(source, isInvalid);
    }

    private static XDocument RemoveElementWithInvalidAttributePrivate(object? __xmlSource, Func<XElement, bool> isInvalid)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(isInvalid).ToList()) element.Remove();
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementWithInvalidAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementWithInvalidAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementWithInvalidAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementWithInvalidAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementWithInvalidAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementWithInvalidAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementWithInvalidAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementWithInvalidAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementWithInvalidAttribute could not complete the requested XML operation.", exception);
        }
    }
}