using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByMultipleConditionsExtensions
    {
    public static XDocument RemoveElementByMultipleConditions(this XDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this XElement source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this XNode source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this XContainer source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this XmlElement source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this XmlNode source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this string source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this char[] source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this byte[] source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this Stream source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this TextReader source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this FileInfo source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this Uri source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this HttpContent source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    public static XDocument RemoveElementByMultipleConditions(this object source, Func<XElement, bool> predicate)
        {
        return RemoveElementByMultipleConditionsPrivate(source, predicate);
    }

    private static XDocument RemoveElementByMultipleConditionsPrivate(object? __xmlSource, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(predicate).ToList()) element.Remove();
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByMultipleConditions was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByMultipleConditions is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByMultipleConditions.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByMultipleConditions.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByMultipleConditions.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByMultipleConditions completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByMultipleConditions.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByMultipleConditions could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByMultipleConditions could not complete the requested XML operation.", exception);
        }
    }
}