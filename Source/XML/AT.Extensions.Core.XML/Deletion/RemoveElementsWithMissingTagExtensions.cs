using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsWithMissingTagExtensions
    {
    public static XDocument RemoveElementsWithMissingTag(this XDocument source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this XElement source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this XNode source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this XContainer source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this XmlDocument source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this XmlElement source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this XmlNode source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this string source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this StringBuilder source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this char[] source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this byte[] source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this Stream source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this MemoryStream source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this TextReader source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this FileInfo source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this Uri source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this HttpResponseMessage source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this HttpContent source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this DirectoryInfo source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this JsonDocument source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    public static XDocument RemoveElementsWithMissingTag(this object source, string elementName, string requiredChildName)
        {
        return RemoveElementsWithMissingTagPrivate(source, elementName, requiredChildName);
    }

    private static XDocument RemoveElementsWithMissingTagPrivate(object? __xmlSource, string elementName, string requiredChildName)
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
                Boolean __LocalFunction1(XElement child)
                    {
                return child.Name.LocalName == requiredChildName;
                }
            return e.Name.LocalName == elementName && !e.Elements().Any(__LocalFunction1);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsWithMissingTag was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsWithMissingTag is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsWithMissingTag.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsWithMissingTag.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsWithMissingTag.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsWithMissingTag completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsWithMissingTag.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsWithMissingTag could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsWithMissingTag could not complete the requested XML operation.", exception);
        }
    }
}