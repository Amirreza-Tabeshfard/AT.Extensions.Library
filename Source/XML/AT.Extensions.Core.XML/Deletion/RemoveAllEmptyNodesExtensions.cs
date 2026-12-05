using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveAllEmptyNodesExtensions
    {
    public static XDocument RemoveAllEmptyNodes(this XDocument source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this XElement source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this XNode source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this XContainer source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this XmlDocument source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this XmlElement source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this XmlNode source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this string source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this StringBuilder source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this char[] source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this byte[] source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this Stream source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this MemoryStream source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this TextReader source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this FileInfo source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this Uri source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this HttpResponseMessage source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this HttpContent source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this DirectoryInfo source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this JsonDocument source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    public static XDocument RemoveAllEmptyNodes(this object source)
        {
        return RemoveAllEmptyNodesPrivate(source);
    }

    private static XDocument RemoveAllEmptyNodesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveAllEmptyNodes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAllEmptyNodes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAllEmptyNodes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAllEmptyNodes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAllEmptyNodes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAllEmptyNodes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAllEmptyNodes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAllEmptyNodes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAllEmptyNodes could not complete the requested XML operation.", exception);
        }
    }
}