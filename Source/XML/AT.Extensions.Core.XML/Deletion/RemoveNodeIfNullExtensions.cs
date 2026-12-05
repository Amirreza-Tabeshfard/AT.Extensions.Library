using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveNodeIfNullExtensions
    {
    public static XDocument RemoveNodeIfNull(this XDocument source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this XElement source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this XNode source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this XContainer source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this XmlDocument source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this XmlElement source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this XmlNode source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this string source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this StringBuilder source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this char[] source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this byte[] source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this Stream source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this MemoryStream source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this TextReader source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this FileInfo source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this Uri source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this HttpResponseMessage source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this HttpContent source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this DirectoryInfo source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this JsonDocument source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    public static XDocument RemoveNodeIfNull(this object source)
        {
        return RemoveNodeIfNullPrivate(source);
    }

    private static XDocument RemoveNodeIfNullPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveNodeIfNull was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveNodeIfNull is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveNodeIfNull.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveNodeIfNull.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveNodeIfNull.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveNodeIfNull completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveNodeIfNull.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveNodeIfNull could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveNodeIfNull could not complete the requested XML operation.", exception);
        }
    }
}