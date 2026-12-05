using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameDescendantIgnoreCaseExtensions
    {
    public static XDocument RenameDescendantIgnoreCase(this XDocument source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this XElement source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this XNode source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this XContainer source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this XmlDocument source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this XmlElement source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this XmlNode source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this string source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this StringBuilder source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this char[] source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this byte[] source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this Stream source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this MemoryStream source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this TextReader source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this FileInfo source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this Uri source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this HttpResponseMessage source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this HttpContent source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this DirectoryInfo source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this JsonDocument source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameDescendantIgnoreCase(this object source, string oldName, string newName)
        {
        return RenameDescendantIgnoreCasePrivate(source, oldName, newName);
    }

    private static XDocument RenameDescendantIgnoreCasePrivate(object? __xmlSource, string oldName, string newName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldName)); if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newName)); foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Name = element.Name.Namespace + newName; return source;

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Name.LocalName, oldName, StringComparison.OrdinalIgnoreCase);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameDescendantIgnoreCase was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameDescendantIgnoreCase is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameDescendantIgnoreCase.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameDescendantIgnoreCase.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameDescendantIgnoreCase.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameDescendantIgnoreCase completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameDescendantIgnoreCase.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameDescendantIgnoreCase could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameDescendantIgnoreCase could not complete the requested XML operation.", exception);
        }
    }
}