using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveNodeByTagAndAttributeExtensions
    {
    public static XDocument RemoveNodeByTagAndAttribute(this XDocument source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this XElement source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this XNode source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this XContainer source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this XmlDocument source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this XmlElement source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this XmlNode source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this string source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this StringBuilder source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this char[] source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this byte[] source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this Stream source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this MemoryStream source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this TextReader source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this FileInfo source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this Uri source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this HttpResponseMessage source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this HttpContent source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this DirectoryInfo source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this JsonDocument source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    public static XDocument RemoveNodeByTagAndAttribute(this object source)
        {
        return RemoveNodeByTagAndAttributePrivate(source);
    }

    private static XDocument RemoveNodeByTagAndAttributePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveNodeByTagAndAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveNodeByTagAndAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveNodeByTagAndAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveNodeByTagAndAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveNodeByTagAndAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveNodeByTagAndAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveNodeByTagAndAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveNodeByTagAndAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveNodeByTagAndAttribute could not complete the requested XML operation.", exception);
        }
    }
}