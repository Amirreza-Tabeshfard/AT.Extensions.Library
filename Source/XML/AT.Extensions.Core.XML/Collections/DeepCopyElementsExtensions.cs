using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class DeepCopyElementsExtensions
    {
    public static IEnumerable<XElement> DeepCopyElements(this XDocument source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this XElement source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this XNode source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this XContainer source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this XmlDocument source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this XmlElement source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this XmlNode source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this string source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this StringBuilder source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this char[] source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this byte[] source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this Stream source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this MemoryStream source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this TextReader source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this FileInfo source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this Uri source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this HttpResponseMessage source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this HttpContent source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this DirectoryInfo source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this JsonDocument source)
        {
        return DeepCopyElementsPrivate(source);
    }

    public static IEnumerable<XElement> DeepCopyElements(this object source)
        {
        return DeepCopyElementsPrivate(source);
    }

    private static IEnumerable<XElement> DeepCopyElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DeepCopyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DeepCopyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DeepCopyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DeepCopyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DeepCopyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DeepCopyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DeepCopyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DeepCopyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DeepCopyElements could not complete the requested XML operation.", exception);
        }
    }
}