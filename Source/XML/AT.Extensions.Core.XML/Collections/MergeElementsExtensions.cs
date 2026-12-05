using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class MergeElementsExtensions
    {
    public static IEnumerable<XElement> MergeElements(this XDocument source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this XElement source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this XNode source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this XContainer source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this XmlDocument source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this XmlElement source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this XmlNode source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this string source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this StringBuilder source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this char[] source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this byte[] source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this Stream source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this MemoryStream source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this TextReader source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this FileInfo source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this Uri source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this HttpResponseMessage source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this HttpContent source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this DirectoryInfo source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this JsonDocument source)
        {
        return MergeElementsPrivate(source);
    }

    public static IEnumerable<XElement> MergeElements(this object source)
        {
        return MergeElementsPrivate(source);
    }

    private static IEnumerable<XElement> MergeElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for MergeElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to MergeElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for MergeElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for MergeElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during MergeElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before MergeElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by MergeElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation MergeElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("MergeElements could not complete the requested XML operation.", exception);
        }
    }
}