using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Modification.Replace;

public static class ReplaceAllTextContentInNodesExtensions
    {
    public static XDocument ReplaceAllTextContentInNodes(this XDocument source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this XElement source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this XNode source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this XContainer source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this XmlDocument source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this XmlElement source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this XmlNode source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this string source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this StringBuilder source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this char[] source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this byte[] source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this Stream source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this MemoryStream source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this TextReader source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this FileInfo source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this Uri source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this HttpResponseMessage source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this HttpContent source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this DirectoryInfo source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this JsonDocument source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    public static XDocument ReplaceAllTextContentInNodes(this object source, string oldValue, string newValue)
        {
        return ReplaceAllTextContentInNodesPrivate(source, oldValue, newValue);
    }

    private static XDocument ReplaceAllTextContentInNodesPrivate(object? __xmlSource, string oldValue, string newValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
                foreach (var element in source.Descendants().Where(__LocalFunction0).ToList())
            element.Value = element.Value.Replace(oldValue, newValue, StringComparison.Ordinal);
                foreach (var attribute in source.Descendants().Attributes().Where(__LocalFunction1).ToList())
            attribute.Value = attribute.Value.Replace(oldValue, newValue, StringComparison.Ordinal);
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && e.Value.Contains(oldValue, StringComparison.Ordinal);
            }
            Boolean __LocalFunction1(XAttribute a)
                {
            return a.Value.Contains(oldValue, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ReplaceAllTextContentInNodes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ReplaceAllTextContentInNodes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ReplaceAllTextContentInNodes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ReplaceAllTextContentInNodes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ReplaceAllTextContentInNodes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ReplaceAllTextContentInNodes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ReplaceAllTextContentInNodes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ReplaceAllTextContentInNodes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ReplaceAllTextContentInNodes could not complete the requested XML operation.", exception);
        }
    }
}