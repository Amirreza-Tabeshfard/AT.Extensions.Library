using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsFlattenHierarchyExtensions
    {
    public static IEnumerable<XElement> ElementsFlattenHierarchy(this XDocument source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this XElement source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this XNode source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this XContainer source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this XmlDocument source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this XmlElement source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this XmlNode source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this string source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this StringBuilder source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this char[] source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this byte[] source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this Stream source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this MemoryStream source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this TextReader source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this FileInfo source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this Uri source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this HttpResponseMessage source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this HttpContent source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this DirectoryInfo source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this JsonDocument source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsFlattenHierarchy(this object source)
        {
        return ElementsFlattenHierarchyPrivate(source);
    }

    private static IEnumerable<XElement> ElementsFlattenHierarchyPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsFlattenHierarchy was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsFlattenHierarchy is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsFlattenHierarchy.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsFlattenHierarchy.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsFlattenHierarchy.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsFlattenHierarchy completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsFlattenHierarchy.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsFlattenHierarchy could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsFlattenHierarchy could not complete the requested XML operation.", exception);
        }
    }
}