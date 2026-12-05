using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsWithNoTextContentExtensions
    {
    public static XDocument RemoveElementsWithNoTextContent(this XDocument source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this XElement source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this XNode source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this XContainer source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this XmlDocument source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this XmlElement source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this XmlNode source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this string source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this StringBuilder source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this char[] source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this byte[] source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this Stream source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this MemoryStream source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this TextReader source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this FileInfo source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this Uri source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this HttpResponseMessage source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this HttpContent source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this DirectoryInfo source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this JsonDocument source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    public static XDocument RemoveElementsWithNoTextContent(this object source)
        {
        return RemoveElementsWithNoTextContentPrivate(source);
    }

    private static XDocument RemoveElementsWithNoTextContentPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveElementsWithNoTextContent was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsWithNoTextContent is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsWithNoTextContent.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsWithNoTextContent.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsWithNoTextContent.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsWithNoTextContent completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsWithNoTextContent.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsWithNoTextContent could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsWithNoTextContent could not complete the requested XML operation.", exception);
        }
    }
}