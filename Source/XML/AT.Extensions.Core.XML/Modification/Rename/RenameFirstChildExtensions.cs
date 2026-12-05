using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameFirstChildExtensions
    {
    public static XDocument RenameFirstChild(this XDocument source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this XElement source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this XNode source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this XContainer source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this XmlDocument source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this XmlElement source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this XmlNode source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this string source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this StringBuilder source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this char[] source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this byte[] source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this Stream source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this MemoryStream source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this TextReader source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this FileInfo source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this Uri source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this HttpResponseMessage source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this HttpContent source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this DirectoryInfo source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this JsonDocument source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    public static XDocument RenameFirstChild(this object source, string oldName, string newName)
        {
        return RenameFirstChildPrivate(source, oldName, newName);
    }

    private static XDocument RenameFirstChildPrivate(object? __xmlSource, string oldName, string newName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldName)); if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newName)); var element = source.Root?.Elements().FirstOrDefault(__LocalFunction0); if (element is not null) element.Name = element.Name.Namespace + newName; return source;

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
            throw new InvalidOperationException("A required argument for RenameFirstChild was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameFirstChild is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameFirstChild.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameFirstChild.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameFirstChild.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameFirstChild completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameFirstChild.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameFirstChild could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameFirstChild could not complete the requested XML operation.", exception);
        }
    }
}