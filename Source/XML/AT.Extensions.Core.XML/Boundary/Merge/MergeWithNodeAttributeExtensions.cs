using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Merge;

public static class MergeWithNodeAttributeExtensions
    {
    public static XDocument MergeWithNodeAttribute(this XDocument source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this XElement source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this XNode source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this XContainer source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this XmlDocument source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this XmlElement source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this XmlNode source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this string source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this StringBuilder source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this char[] source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this byte[] source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this Stream source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this MemoryStream source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this TextReader source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this FileInfo source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this Uri source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this HttpResponseMessage source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this HttpContent source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this DirectoryInfo source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this JsonDocument source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    public static XDocument MergeWithNodeAttribute(this object source, params XDocument[] documents)
        {
        return MergeWithNodeAttributePrivate(source, documents);
    }

    private static XDocument MergeWithNodeAttributePrivate(object? __xmlSource, params XDocument[] documents)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(documents);
            return XmlExtensionRuntime.Merge(source, documents, distinct: false, predicate: null);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for MergeWithNodeAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeWithNodeAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeWithNodeAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeWithNodeAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeWithNodeAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeWithNodeAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeWithNodeAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeWithNodeAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeWithNodeAttribute could not complete the requested XML operation.", exception);
        }
    }
}