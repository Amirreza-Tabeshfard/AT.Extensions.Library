using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameChildIgnoreCaseExtensions
    {
    public static XDocument RenameChildIgnoreCase(this XDocument source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this XElement source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this XNode source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this XContainer source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this XmlDocument source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this XmlElement source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this XmlNode source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this string source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this StringBuilder source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this char[] source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this byte[] source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this Stream source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this MemoryStream source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this TextReader source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this FileInfo source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this Uri source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this HttpResponseMessage source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this HttpContent source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this DirectoryInfo source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this JsonDocument source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    public static XDocument RenameChildIgnoreCase(this object source, string oldName, string newName)
        {
        return RenameChildIgnoreCasePrivate(source, oldName, newName);
    }

    private static XDocument RenameChildIgnoreCasePrivate(object? __xmlSource, string oldName, string newName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldName)); if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newName)); foreach (var element in source.Root?.Elements().Where(__LocalFunction0).ToList() ?? new List<XElement>()) element.Name = element.Name.Namespace + newName; return source;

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
            throw new InvalidOperationException("A required argument for RenameChildIgnoreCase was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameChildIgnoreCase is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameChildIgnoreCase.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameChildIgnoreCase.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameChildIgnoreCase.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameChildIgnoreCase completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameChildIgnoreCase.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameChildIgnoreCase could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameChildIgnoreCase could not complete the requested XML operation.", exception);
        }
    }
}