using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameElementKeepAttributesExtensions
    {
    public static XDocument RenameElementKeepAttributes(this XDocument source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this XElement source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this XNode source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this XContainer source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this XmlDocument source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this XmlElement source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this XmlNode source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this string source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this StringBuilder source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this char[] source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this byte[] source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this Stream source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this MemoryStream source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this TextReader source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this FileInfo source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this Uri source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this HttpResponseMessage source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this HttpContent source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this DirectoryInfo source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this JsonDocument source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    public static XDocument RenameElementKeepAttributes(this object source, string oldName, string newName)
        {
        return RenameElementKeepAttributesPrivate(source, oldName, newName);
    }

    private static XDocument RenameElementKeepAttributesPrivate(object? __xmlSource, string oldName, string newName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            if (string.IsNullOrWhiteSpace(oldName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(oldName)); if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(newName)); RenameElements(source, oldName, newName, StringComparison.Ordinal); return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameElementKeepAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameElementKeepAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameElementKeepAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameElementKeepAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameElementKeepAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameElementKeepAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameElementKeepAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameElementKeepAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameElementKeepAttributes could not complete the requested XML operation.", exception);
        }
    }
}