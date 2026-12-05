using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Merge;

public static class MergeNodesWithTransformationExtensions
    {
    public static XDocument MergeNodesWithTransformation(this XDocument source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this XElement source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this XNode source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this XContainer source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this XmlDocument source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this XmlElement source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this XmlNode source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this string source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this StringBuilder source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this char[] source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this byte[] source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this Stream source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this MemoryStream source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this TextReader source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this FileInfo source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this Uri source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this HttpResponseMessage source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this HttpContent source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this DirectoryInfo source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this JsonDocument source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    public static XDocument MergeNodesWithTransformation(this object source, params XDocument[] documents)
        {
        return MergeNodesWithTransformationPrivate(source, documents);
    }

    private static XDocument MergeNodesWithTransformationPrivate(object? __xmlSource, params XDocument[] documents)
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
            throw new InvalidOperationException("A required argument for MergeNodesWithTransformation was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeNodesWithTransformation is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeNodesWithTransformation.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeNodesWithTransformation.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeNodesWithTransformation.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeNodesWithTransformation completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeNodesWithTransformation.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeNodesWithTransformation could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeNodesWithTransformation could not complete the requested XML operation.", exception);
        }
    }
}