using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementByTagAndConditionExtensions
    {
    public static XDocument RemoveElementByTagAndCondition(this XDocument source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this XElement source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this XNode source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this XContainer source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this XmlDocument source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this XmlElement source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this XmlNode source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this string source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this StringBuilder source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this char[] source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this byte[] source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this Stream source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this MemoryStream source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this TextReader source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this FileInfo source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this Uri source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this HttpResponseMessage source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this HttpContent source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this DirectoryInfo source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this JsonDocument source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    public static XDocument RemoveElementByTagAndCondition(this object source, string elementName, Func<XElement, bool> predicate)
        {
        return RemoveElementByTagAndConditionPrivate(source, elementName, predicate);
    }

    private static XDocument RemoveElementByTagAndConditionPrivate(object? __xmlSource, string elementName, Func<XElement, bool> predicate)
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
            return e.Name.LocalName == elementName && predicate(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementByTagAndCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementByTagAndCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementByTagAndCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementByTagAndCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementByTagAndCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementByTagAndCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementByTagAndCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementByTagAndCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementByTagAndCondition could not complete the requested XML operation.", exception);
        }
    }
}