using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementWithInvalidChildExtensions
    {
    public static XDocument RemoveElementWithInvalidChild(this XDocument source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this XElement source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this XNode source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this XContainer source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this XmlDocument source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this XmlElement source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this XmlNode source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this string source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this StringBuilder source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this char[] source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this byte[] source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this Stream source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this MemoryStream source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this TextReader source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this FileInfo source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this Uri source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this HttpResponseMessage source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this HttpContent source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this DirectoryInfo source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this JsonDocument source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    public static XDocument RemoveElementWithInvalidChild(this object source, string requiredChildName)
        {
        return RemoveElementWithInvalidChildPrivate(source, requiredChildName);
    }

    private static XDocument RemoveElementWithInvalidChildPrivate(object? __xmlSource, string requiredChildName)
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
            return !e.Elements().Any(__LocalFunction1);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementWithInvalidChild was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementWithInvalidChild is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementWithInvalidChild.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementWithInvalidChild.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementWithInvalidChild.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementWithInvalidChild completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementWithInvalidChild.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementWithInvalidChild could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementWithInvalidChild could not complete the requested XML operation.", exception);
        }
    }
}