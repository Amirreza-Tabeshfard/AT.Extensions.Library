using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByInvalidIdExtensions
    {
    public static XDocument RemoveElementByInvalidId(this XDocument source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this XElement source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this XNode source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this XContainer source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this XmlDocument source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this XmlElement source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this XmlNode source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this string source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this StringBuilder source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this char[] source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this byte[] source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this Stream source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this MemoryStream source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this TextReader source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this FileInfo source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this Uri source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this HttpResponseMessage source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this HttpContent source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this DirectoryInfo source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this JsonDocument source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    public static XDocument RemoveElementByInvalidId(this object source, Func<string, bool> isValidId)
        {
        return RemoveElementByInvalidIdPrivate(source, isValidId);
    }

    private static XDocument RemoveElementByInvalidIdPrivate(object? __xmlSource, Func<string, bool> isValidId)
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
            throw new InvalidOperationException("A required argument for RemoveElementByInvalidId was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByInvalidId is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByInvalidId.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByInvalidId.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByInvalidId.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByInvalidId completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByInvalidId.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByInvalidId could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByInvalidId could not complete the requested XML operation.", exception);
        }
    }
}