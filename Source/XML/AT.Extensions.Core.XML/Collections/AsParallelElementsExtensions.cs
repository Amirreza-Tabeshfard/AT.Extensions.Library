using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AsParallelElementsExtensions
    {
    public static ParallelQuery<XElement> AsParallelElements(this XDocument source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this XElement source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this XNode source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this XContainer source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this XmlDocument source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this XmlElement source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this XmlNode source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this string source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this StringBuilder source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this char[] source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this byte[] source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this Stream source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this MemoryStream source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this TextReader source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this FileInfo source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this Uri source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this HttpResponseMessage source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this HttpContent source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this DirectoryInfo source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this JsonDocument source)
        {
        return AsParallelElementsPrivate(source);
    }

    public static ParallelQuery<XElement> AsParallelElements(this object source)
        {
        return AsParallelElementsPrivate(source);
    }

    private static ParallelQuery<XElement> AsParallelElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).AsParallel();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AsParallelElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AsParallelElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AsParallelElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AsParallelElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AsParallelElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AsParallelElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AsParallelElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AsParallelElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AsParallelElements could not complete the requested XML operation.", exception);
        }
    }
}