using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameAttributeIgnoreCaseExtensions
    {
    public static XDocument RenameAttributeIgnoreCase(this XDocument source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this XElement source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this XNode source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this XContainer source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this XmlDocument source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this XmlElement source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this XmlNode source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this string source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this StringBuilder source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this char[] source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this byte[] source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this Stream source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this MemoryStream source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this TextReader source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this FileInfo source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this Uri source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this HttpResponseMessage source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this HttpContent source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this DirectoryInfo source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this JsonDocument source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameAttributeIgnoreCase(this object source, string oldName, string newName)
        {
        return RenameAttributeIgnoreCasePrivate(source, oldName, newName);
    }

    private static XDocument RenameAttributeIgnoreCasePrivate(object? __xmlSource, string oldName, string newName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldName)); if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newName)); RenameAttributes(source.Root, oldName, newName, StringComparison.OrdinalIgnoreCase, firstOnly: false); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameAttributeIgnoreCase was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameAttributeIgnoreCase is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameAttributeIgnoreCase.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameAttributeIgnoreCase.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameAttributeIgnoreCase.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameAttributeIgnoreCase completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameAttributeIgnoreCase.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameAttributeIgnoreCase could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameAttributeIgnoreCase could not complete the requested XML operation.", exception);
        }
    }
}