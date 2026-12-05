using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveInvalidAttributesExtensions
    {
    public static XDocument RemoveInvalidAttributes(this XDocument source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this XElement source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this XNode source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this XContainer source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this XmlDocument source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this XmlElement source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this XmlNode source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this string source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this StringBuilder source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this char[] source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this byte[] source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this Stream source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this MemoryStream source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this TextReader source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this FileInfo source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this Uri source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this HttpResponseMessage source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this HttpContent source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this DirectoryInfo source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this JsonDocument source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    public static XDocument RemoveInvalidAttributes(this object source, Func<XAttribute, bool> isInvalid)
        {
        return RemoveInvalidAttributesPrivate(source, isInvalid);
    }

    private static XDocument RemoveInvalidAttributesPrivate(object? __xmlSource, Func<XAttribute, bool> isInvalid)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var attribute in source.Descendants().Attributes().Where(isInvalid).ToList()) attribute.Remove();
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveInvalidAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveInvalidAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveInvalidAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveInvalidAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveInvalidAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveInvalidAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveInvalidAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveInvalidAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveInvalidAttributes could not complete the requested XML operation.", exception);
        }
    }
}