using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementIfExistsExtensions
    {
    public static XDocument RemoveElementIfExists(this XDocument source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this XElement source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this XNode source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this XContainer source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this XmlDocument source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this XmlElement source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this XmlNode source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this string source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this StringBuilder source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this char[] source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this byte[] source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this Stream source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this MemoryStream source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this TextReader source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this FileInfo source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this Uri source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this HttpResponseMessage source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this HttpContent source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this DirectoryInfo source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this JsonDocument source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    public static XDocument RemoveElementIfExists(this object source)
        {
        return RemoveElementIfExistsPrivate(source);
    }

    private static XDocument RemoveElementIfExistsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveElementIfExists was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementIfExists is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementIfExists.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementIfExists.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementIfExists.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementIfExists completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementIfExists.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementIfExists could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementIfExists could not complete the requested XML operation.", exception);
        }
    }
}