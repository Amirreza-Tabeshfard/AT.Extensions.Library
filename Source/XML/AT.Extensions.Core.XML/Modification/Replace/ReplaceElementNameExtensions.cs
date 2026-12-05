using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceElementNameExtensions
    {
    public static XDocument ReplaceElementName(this XDocument source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this XElement source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this XNode source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this XContainer source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this XmlDocument source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this XmlElement source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this XmlNode source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this string source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this StringBuilder source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this char[] source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this byte[] source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this Stream source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this MemoryStream source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this TextReader source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this FileInfo source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this Uri source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this HttpResponseMessage source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this HttpContent source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this DirectoryInfo source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this JsonDocument source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    public static XDocument ReplaceElementName(this object source, string oldName, string newName)
        {
        return ReplaceElementNamePrivate(source, oldName, newName);
    }

    private static XDocument ReplaceElementNamePrivate(object? __xmlSource, string oldName, string newName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("An old element name is required.", nameof(oldName));
            if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("A new element name is required.", nameof(newName));
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Name = element.Name.Namespace + newName;
            return source;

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
            throw new InvalidOperationException("A required argument for ReplaceElementName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceElementName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceElementName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceElementName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceElementName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceElementName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceElementName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceElementName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceElementName could not complete the requested XML operation.", exception);
        }
    }
}