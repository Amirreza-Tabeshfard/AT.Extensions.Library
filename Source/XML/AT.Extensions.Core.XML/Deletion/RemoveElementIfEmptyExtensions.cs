using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementIfEmptyExtensions
    {
    public static XDocument RemoveElementIfEmpty(this XDocument source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this XElement source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this XNode source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this XContainer source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this XmlDocument source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this XmlElement source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this XmlNode source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this string source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this StringBuilder source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this char[] source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this byte[] source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this Stream source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this MemoryStream source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this TextReader source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this FileInfo source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this Uri source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this HttpResponseMessage source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this HttpContent source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this DirectoryInfo source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this JsonDocument source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    public static XDocument RemoveElementIfEmpty(this object source)
        {
        return RemoveElementIfEmptyPrivate(source);
    }

    private static XDocument RemoveElementIfEmptyPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveElementIfEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementIfEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementIfEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementIfEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementIfEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementIfEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementIfEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementIfEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementIfEmpty could not complete the requested XML operation.", exception);
        }
    }
}