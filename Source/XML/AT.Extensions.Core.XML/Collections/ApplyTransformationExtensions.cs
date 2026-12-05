using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ApplyTransformationExtensions
    {
    public static IEnumerable<XElement> ApplyTransformation(this XDocument source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this XElement source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this XNode source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this XContainer source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this XmlDocument source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this XmlElement source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this XmlNode source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this string source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this StringBuilder source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this char[] source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this byte[] source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this Stream source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this MemoryStream source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this TextReader source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this FileInfo source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this Uri source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this HttpResponseMessage source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this HttpContent source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this DirectoryInfo source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this JsonDocument source)
        {
        return ApplyTransformationPrivate(source);
    }

    public static IEnumerable<XElement> ApplyTransformation(this object source)
        {
        return ApplyTransformationPrivate(source);
    }

    private static IEnumerable<XElement> ApplyTransformationPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ApplyTransformation was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ApplyTransformation is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ApplyTransformation.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ApplyTransformation.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ApplyTransformation.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ApplyTransformation completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ApplyTransformation.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ApplyTransformation could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ApplyTransformation could not complete the requested XML operation.", exception);
        }
    }
}