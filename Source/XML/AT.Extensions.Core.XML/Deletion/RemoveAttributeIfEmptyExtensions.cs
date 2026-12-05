using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveAttributeIfEmptyExtensions
    {
    public static XDocument RemoveAttributeIfEmpty(this XDocument source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this XElement source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this XNode source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this XContainer source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this XmlDocument source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this XmlElement source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this XmlNode source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this string source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this StringBuilder source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this char[] source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this byte[] source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this Stream source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this MemoryStream source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this TextReader source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this FileInfo source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this Uri source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this HttpResponseMessage source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this HttpContent source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this DirectoryInfo source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this JsonDocument source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    public static XDocument RemoveAttributeIfEmpty(this object source)
        {
        return RemoveAttributeIfEmptyPrivate(source);
    }

    private static XDocument RemoveAttributeIfEmptyPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var attribute in source.Descendants().Attributes().Where(__LocalFunction0).ToList()) attribute.Remove();
            return source;

            Boolean __LocalFunction0(XAttribute a)
                {
            return string.IsNullOrWhiteSpace(a.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveAttributeIfEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAttributeIfEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAttributeIfEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAttributeIfEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAttributeIfEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAttributeIfEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAttributeIfEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAttributeIfEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAttributeIfEmpty could not complete the requested XML operation.", exception);
        }
    }
}