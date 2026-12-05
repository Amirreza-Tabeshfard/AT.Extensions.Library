using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementWithSpecificChildExtensions
    {
    public static XDocument RemoveElementWithSpecificChild(this XDocument source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this XElement source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this XNode source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this XContainer source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this XmlDocument source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this XmlElement source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this XmlNode source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this string source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this StringBuilder source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this char[] source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this byte[] source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this Stream source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this MemoryStream source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this TextReader source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this FileInfo source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this Uri source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this HttpResponseMessage source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this HttpContent source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this DirectoryInfo source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this JsonDocument source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    public static XDocument RemoveElementWithSpecificChild(this object source, string childElementName)
        {
        return RemoveElementWithSpecificChildPrivate(source, childElementName);
    }

    private static XDocument RemoveElementWithSpecificChildPrivate(object? __xmlSource, string childElementName)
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
                return child.Name.LocalName == childElementName;
                }
            return e.Elements().Any(__LocalFunction1);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementWithSpecificChild was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementWithSpecificChild is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementWithSpecificChild.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementWithSpecificChild.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementWithSpecificChild.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementWithSpecificChild completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementWithSpecificChild.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementWithSpecificChild could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementWithSpecificChild could not complete the requested XML operation.", exception);
        }
    }
}