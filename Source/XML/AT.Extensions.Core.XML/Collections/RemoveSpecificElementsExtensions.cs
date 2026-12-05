using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class RemoveSpecificElementsExtensions
    {
    public static IEnumerable<XElement> RemoveSpecificElements(this XDocument source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this XElement source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this XNode source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this XContainer source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this XmlDocument source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this XmlElement source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this XmlNode source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this string source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this StringBuilder source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this char[] source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this byte[] source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this Stream source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this MemoryStream source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this TextReader source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this FileInfo source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this Uri source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this HttpResponseMessage source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this HttpContent source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this DirectoryInfo source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this JsonDocument source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    public static IEnumerable<XElement> RemoveSpecificElements(this object source, params string[] elementNames)
        {
        return RemoveSpecificElementsPrivate(source, elementNames);
    }

    private static IEnumerable<XElement> RemoveSpecificElementsPrivate(object? __xmlSource, params string[] elementNames)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(elementNames);
            var names = new HashSet<string>(elementNames.Where(__LocalFunction0), StringComparer.OrdinalIgnoreCase);
            var removed = XmlExtensionRuntime.AllElements(source).Where(__LocalFunction1).ToList();
            foreach (var element in removed) element.Remove();
            return removed;

            Boolean __LocalFunction0(String n)
                {
            return !string.IsNullOrWhiteSpace(n);
            }
            Boolean __LocalFunction1(XElement e)
                {
            return names.Contains(e.Name.LocalName);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveSpecificElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveSpecificElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveSpecificElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveSpecificElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveSpecificElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveSpecificElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveSpecificElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveSpecificElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveSpecificElements could not complete the requested XML operation.", exception);
        }
    }
}