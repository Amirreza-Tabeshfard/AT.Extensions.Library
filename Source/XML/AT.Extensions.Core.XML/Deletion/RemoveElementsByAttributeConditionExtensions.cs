using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsByAttributeConditionExtensions
    {
    public static XDocument RemoveElementsByAttributeCondition(this XDocument source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this XElement source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this XNode source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this XContainer source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this XmlDocument source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this XmlElement source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this XmlNode source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this string source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this StringBuilder source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this char[] source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this byte[] source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this Stream source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this MemoryStream source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this TextReader source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this FileInfo source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this Uri source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this HttpResponseMessage source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this HttpContent source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this DirectoryInfo source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this JsonDocument source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    public static XDocument RemoveElementsByAttributeCondition(this object source, string attributeName, Func<XAttribute, bool> predicate)
        {
        return RemoveElementsByAttributeConditionPrivate(source, attributeName, predicate);
    }

    private static XDocument RemoveElementsByAttributeConditionPrivate(object? __xmlSource, string attributeName, Func<XAttribute, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is { } a && predicate(a);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsByAttributeCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByAttributeCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByAttributeCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByAttributeCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByAttributeCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByAttributeCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByAttributeCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByAttributeCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByAttributeCondition could not complete the requested XML operation.", exception);
        }
    }
}