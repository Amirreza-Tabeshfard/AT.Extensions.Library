using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameElementWithAttributesExtensions
    {
    public static XDocument RenameElementWithAttributes(this XDocument source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this XElement source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this XNode source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this XContainer source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this XmlDocument source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this XmlElement source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this XmlNode source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this string source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this StringBuilder source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this char[] source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this byte[] source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this Stream source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this MemoryStream source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this TextReader source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this FileInfo source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this Uri source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this HttpResponseMessage source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this HttpContent source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this DirectoryInfo source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this JsonDocument source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    public static XDocument RenameElementWithAttributes(this object source, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        return RenameElementWithAttributesPrivate(source, oldName, newName, attributes);
    }

    private static XDocument RenameElementWithAttributesPrivate(object? __xmlSource, string oldName, string newName, IEnumerable<XAttribute> attributes)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldName)); if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newName)); ArgumentNullException.ThrowIfNull(attributes); var copies = attributes.Select(__LocalFunction0).ToList(); foreach (var element in XmlExtensionRuntime.AllElements(source).Where(__LocalFunction1).ToList()) element.Name = element.Name.Namespace + newName; foreach (var attribute in copies) element.SetAttributeValue(attribute.Name, attribute.Value); return source;

            XAttribute __LocalFunction0(XAttribute a)
                {
            return new XAttribute(a);
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Name.LocalName == oldName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameElementWithAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameElementWithAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameElementWithAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameElementWithAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameElementWithAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameElementWithAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameElementWithAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameElementWithAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameElementWithAttributes could not complete the requested XML operation.", exception);
        }
    }
}