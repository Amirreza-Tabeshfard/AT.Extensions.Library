using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class RemoveElementsByConditionExtensions
    {
    public static IEnumerable<XElement> RemoveElementsByCondition(this XDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this XElement source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this XNode source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this XContainer source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this XmlElement source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this XmlNode source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this string source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this char[] source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this byte[] source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this Stream source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this TextReader source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this FileInfo source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this Uri source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this HttpContent source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    public static IEnumerable<XElement> RemoveElementsByCondition(this object source, Func<XElement, bool> predicate)
        {
        return RemoveElementsByConditionPrivate(source, predicate);
    }

    private static IEnumerable<XElement> RemoveElementsByConditionPrivate(object? __xmlSource, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(predicate);
            var removed = XmlExtensionRuntime.AllElements(source).Where(predicate).ToList();
            foreach (var element in removed) element.Remove();
            return removed;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsByCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByCondition could not complete the requested XML operation.", exception);
        }
    }
}