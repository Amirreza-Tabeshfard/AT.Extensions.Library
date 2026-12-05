using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementWithComplexConditionExtensions
    {
    public static XDocument RemoveElementWithComplexCondition(this XDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this XElement source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this XNode source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this XContainer source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this XmlDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this XmlElement source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this XmlNode source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this string source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this StringBuilder source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this char[] source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this byte[] source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this Stream source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this MemoryStream source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this TextReader source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this FileInfo source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this Uri source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this HttpResponseMessage source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this HttpContent source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this DirectoryInfo source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this JsonDocument source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    public static XDocument RemoveElementWithComplexCondition(this object source, Func<XElement, bool> predicate)
        {
        return RemoveElementWithComplexConditionPrivate(source, predicate);
    }

    private static XDocument RemoveElementWithComplexConditionPrivate(object? __xmlSource, Func<XElement, bool> predicate)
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
            throw new InvalidOperationException("A required argument for RemoveElementWithComplexCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementWithComplexCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementWithComplexCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementWithComplexCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementWithComplexCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementWithComplexCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementWithComplexCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementWithComplexCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementWithComplexCondition could not complete the requested XML operation.", exception);
        }
    }
}