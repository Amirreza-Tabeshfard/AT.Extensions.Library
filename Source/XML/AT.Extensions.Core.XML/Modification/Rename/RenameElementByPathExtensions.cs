using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameElementByPathExtensions
    {
    public static XDocument RenameElementByPath(this XDocument source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this XElement source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this XNode source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this XContainer source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this XmlDocument source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this XmlElement source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this XmlNode source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this string source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this StringBuilder source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this char[] source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this byte[] source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this Stream source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this MemoryStream source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this TextReader source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this FileInfo source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this Uri source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this HttpResponseMessage source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this HttpContent source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this DirectoryInfo source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this JsonDocument source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    public static XDocument RenameElementByPath(this object source, string oldName, string newName, string? xpath = null)
        {
        return RenameElementByPathPrivate(source, oldName, newName, xpath);
    }

    private static XDocument RenameElementByPathPrivate(object? __xmlSource, string oldName, string newName, string? xpath)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldName)); if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newName)); var elements = string.IsNullOrWhiteSpace(xpath) ? source.Descendants() : source.XPathSelectElements(xpath); foreach (var element in elements.Where(__LocalFunction0).ToList()) element.Name = element.Name.Namespace + newName; return source;

            Boolean __LocalFunction0(XElement e)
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
            throw new InvalidOperationException("A required argument for RenameElementByPath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameElementByPath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameElementByPath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameElementByPath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameElementByPath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameElementByPath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameElementByPath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameElementByPath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameElementByPath could not complete the requested XML operation.", exception);
        }
    }
}