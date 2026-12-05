using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementIfEmptyContentExtensions
    {
    public static XDocument RemoveElementIfEmptyContent(this XDocument source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this XElement source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this XNode source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this XContainer source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this XmlDocument source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this XmlElement source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this XmlNode source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this string source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this StringBuilder source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this char[] source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this byte[] source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this Stream source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this MemoryStream source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this TextReader source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this FileInfo source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this Uri source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this HttpResponseMessage source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this HttpContent source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this DirectoryInfo source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this JsonDocument source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    public static XDocument RemoveElementIfEmptyContent(this object source)
        {
        return RemoveElementIfEmptyContentPrivate(source);
    }

    private static XDocument RemoveElementIfEmptyContentPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveElementIfEmptyContent was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementIfEmptyContent is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementIfEmptyContent.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementIfEmptyContent.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementIfEmptyContent.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementIfEmptyContent completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementIfEmptyContent.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementIfEmptyContent could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementIfEmptyContent could not complete the requested XML operation.", exception);
        }
    }
}