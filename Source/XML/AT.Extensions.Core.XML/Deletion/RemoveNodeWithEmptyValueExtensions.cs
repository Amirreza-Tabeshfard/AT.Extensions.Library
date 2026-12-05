using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveNodeWithEmptyValueExtensions
    {
    public static XDocument RemoveNodeWithEmptyValue(this XDocument source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this XElement source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this XNode source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this XContainer source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this XmlDocument source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this XmlElement source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this XmlNode source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this string source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this StringBuilder source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this char[] source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this byte[] source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this Stream source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this MemoryStream source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this TextReader source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this FileInfo source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this Uri source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this HttpResponseMessage source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this HttpContent source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this DirectoryInfo source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this JsonDocument source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    public static XDocument RemoveNodeWithEmptyValue(this object source)
        {
        return RemoveNodeWithEmptyValuePrivate(source);
    }

    private static XDocument RemoveNodeWithEmptyValuePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveNodeWithEmptyValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveNodeWithEmptyValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveNodeWithEmptyValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveNodeWithEmptyValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveNodeWithEmptyValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveNodeWithEmptyValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveNodeWithEmptyValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveNodeWithEmptyValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveNodeWithEmptyValue could not complete the requested XML operation.", exception);
        }
    }
}