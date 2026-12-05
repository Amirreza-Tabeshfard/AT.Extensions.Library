using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Modification.Rename;

public static class RenameTextNodeExtensions
    {
    public static XDocument RenameTextNode(this XDocument source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this XElement source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this XNode source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this XContainer source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this XmlDocument source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this XmlElement source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this XmlNode source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this string source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this StringBuilder source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this char[] source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this byte[] source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this Stream source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this MemoryStream source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this TextReader source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this FileInfo source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this Uri source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this HttpResponseMessage source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this HttpContent source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this DirectoryInfo source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this JsonDocument source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    public static XDocument RenameTextNode(this object source, string oldText, string newText)
        {
        return RenameTextNodePrivate(source, oldText, newText);
    }

    private static XDocument RenameTextNodePrivate(object? __xmlSource, string oldText, string newText)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(oldText); ArgumentNullException.ThrowIfNull(newText); foreach (var text in source.DescendantNodes().OfType<XText>().Where(__LocalFunction0).ToList()) text.Value = newText; return source;

            Boolean __LocalFunction0(XText t)
                {
            return t.Value == oldText;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RenameTextNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RenameTextNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RenameTextNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RenameTextNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RenameTextNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RenameTextNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RenameTextNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RenameTextNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RenameTextNode could not complete the requested XML operation.", exception);
        }
    }
}