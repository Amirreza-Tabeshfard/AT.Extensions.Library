using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsByPrefixExtensions
    {
    public static XDocument RemoveElementsByPrefix(this XDocument source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this XElement source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this XNode source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this XContainer source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this XmlDocument source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this XmlElement source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this XmlNode source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this string source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this StringBuilder source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this char[] source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this byte[] source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this Stream source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this MemoryStream source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this TextReader source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this FileInfo source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this Uri source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this HttpResponseMessage source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this HttpContent source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this DirectoryInfo source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this JsonDocument source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    public static XDocument RemoveElementsByPrefix(this object source, string prefix)
        {
        return RemoveElementsByPrefixPrivate(source, prefix);
    }

    private static XDocument RemoveElementsByPrefixPrivate(object? __xmlSource, string prefix)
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
            return e.Name.LocalName.StartsWith(prefix, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsByPrefix was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByPrefix is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByPrefix.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByPrefix.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByPrefix.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByPrefix completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByPrefix.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByPrefix could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByPrefix could not complete the requested XML operation.", exception);
        }
    }
}