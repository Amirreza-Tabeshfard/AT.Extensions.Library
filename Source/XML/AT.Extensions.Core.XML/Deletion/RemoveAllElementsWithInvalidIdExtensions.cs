using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveAllElementsWithInvalidIdExtensions
    {
    public static XDocument RemoveAllElementsWithInvalidId(this XDocument source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this XElement source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this XNode source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this XContainer source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this XmlDocument source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this XmlElement source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this XmlNode source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this string source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this StringBuilder source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this char[] source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this byte[] source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this Stream source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this MemoryStream source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this TextReader source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this FileInfo source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this Uri source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this HttpResponseMessage source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this HttpContent source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this DirectoryInfo source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this JsonDocument source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveAllElementsWithInvalidId(this object source, Func<string, bool> isValidId)
        {
        return RemoveAllElementsWithInvalidIdPrivate(source, isValidId);
    }

    private static XDocument RemoveAllElementsWithInvalidIdPrivate(object? __xmlSource, Func<string, bool> isValidId)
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
             var id = e.Attribute("id")?.Value; return id is null || !isValidId(id);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveAllElementsWithInvalidId was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAllElementsWithInvalidId is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAllElementsWithInvalidId.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAllElementsWithInvalidId.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAllElementsWithInvalidId.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAllElementsWithInvalidId completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAllElementsWithInvalidId.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAllElementsWithInvalidId could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAllElementsWithInvalidId could not complete the requested XML operation.", exception);
        }
    }
}